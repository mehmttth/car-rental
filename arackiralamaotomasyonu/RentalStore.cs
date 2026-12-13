using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Xml.Serialization;

namespace arackiralamaotomasyonu
{
    public enum RentalStatus { Pending, Approved, Active, Returned, Cancelled, Rejected }
    public enum FleetStatus { Available, Maintenance, Archived }

    public class Member
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public DateTime BirthDate { get; set; }
        public DateTime LicenseDate { get; set; }
        public string Salt { get; set; }
        public string PasswordHash { get; set; }
        public bool IsAdmin { get; set; }
        public bool Disabled { get; set; }
        [XmlIgnore] internal int FailedLogins { get; set; }
        [XmlIgnore] internal DateTime? LockedUntil { get; set; }
        [XmlIgnore] internal string ResetHash { get; set; }
        [XmlIgnore] internal DateTime? ResetUntil { get; set; }
    }

    public class Vehicle
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Plate { get; set; }
        public string Category { get; set; }
        public string Transmission { get; set; }
        public string Fuel { get; set; }
        public string Branch { get; set; }
        public int Seats { get; set; }
        public decimal DailyRate { get; set; }
        [XmlIgnore] internal decimal? MonthlyRate1To2 { get; set; }
        [XmlIgnore] internal decimal? MonthlyRate3To4 { get; set; }
        [XmlIgnore] internal decimal? MonthlyRate5To6 { get; set; }

        internal decimal MonthlyRateFor(int months)
        {
            var customRate = months <= 2 ? MonthlyRate1To2 : months <= 4 ? MonthlyRate3To4 : MonthlyRate5To6;
            return customRate ?? SuggestedMonthlyRate(DailyRate, months);
        }

        internal static decimal SuggestedMonthlyRate(decimal dailyRate, int months)
        {
            decimal multiplier = months <= 2 ? 0.60m : months <= 4 ? 0.45m : 0.35m;
            return Math.Round(dailyRate * 30 * multiplier, 2, MidpointRounding.AwayFromZero);
        }

        public int Photo { get; set; }
        public FleetStatus Status { get; set; }
    }

    public class Rental
    {
        public Guid Id { get; set; }
        public Guid MemberId { get; set; }
        public Guid VehicleId { get; set; }
        public string VehicleName { get; set; }
        public string Plate { get; set; }
        public string Branch { get; set; }
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
        public decimal DailyRate { get; set; }
        public RentalStatus Status { get; set; }
        public DateTime? PickedUpAt { get; set; }
        public DateTime? ReturnedAt { get; set; }
        [XmlIgnore] internal decimal LateFee { get; set; }
        [XmlIgnore] internal PaymentStatus Payment { get; set; }
        [XmlIgnore] internal decimal Collected { get; set; }
        [XmlIgnore] internal decimal Deposit { get; set; }
        [XmlIgnore] internal PaymentStatus DepositState { get; set; }
        [XmlIgnore] internal short WeekendDiscountPercent { get; set; }
        [XmlIgnore] internal decimal? HistoricalTotal { get; set; }
        [XmlIgnore] internal decimal? HistoricalLateDailyRate { get; set; }
        internal const short MaxPackageMonths = 6;
        [XmlIgnore] internal short PackageMonths { get; set; }
        [XmlIgnore] internal decimal PackageMonthlyRate { get; set; }
        [XmlIgnore] public int Days => (End - Start).Days;
        [XmlIgnore] public decimal Total => HistoricalTotal ?? PriceFor(Start, End);
        [XmlIgnore] internal decimal LateDailyRate => HistoricalLateDailyRate ?? (PackageMonths > 0
            ? Math.Round(PackageMonthlyRate / 30m, 2, MidpointRounding.AwayFromZero) : DailyRate);

        internal decimal PriceFor(DateTime start, DateTime end)
            => PackageMonths > 0 ? PackageTerm(start, end) * PackageMonthlyRate
                : Math.Max(0, (end.Date - start.Date).Days) * DailyRate - DiscountFor(start, end, DailyRate, WeekendDiscountPercent);

        internal static short PackageTerm(DateTime start, DateTime end)
        {
            int months = (end.Year - start.Year) * 12 + end.Month - start.Month;
            return months >= 1 && months <= MaxPackageMonths && start.Date.AddMonths(months) == end.Date ? (short)months : (short)0;
        }

        internal static decimal DiscountFor(DateTime start, DateTime end, decimal dailyRate, short discountPercent)
        {
            int days = (end.Date - start.Date).Days;
            if (days <= 0 || discountPercent == 0) return 0;
            int weekendDays = days / 7 * 2;
            for (int day = 0; day < days % 7; day++)
            {
                var weekday = start.Date.AddDays(day).DayOfWeek;
                if (weekday == DayOfWeek.Saturday || weekday == DayOfWeek.Sunday) weekendDays++;
            }
            return Math.Round(weekendDays * dailyRate * discountPercent / 100m, 2, MidpointRounding.AwayFromZero);
        }

        [XmlIgnore] public string Code => "RR-" + Id.ToString("N").Substring(0, 8).ToUpperInvariant();
    }

    internal sealed class Office
    {
        internal long Id { get; set; }
        internal string Name { get; set; }
        internal string Address { get; set; }
        internal string Phone { get; set; }
        internal string Hours { get; set; }
        internal bool Active { get; set; }
        public override string ToString() => Name;
    }

    public class RentalData
    {
        public List<Member> Members { get; set; } = new List<Member>();
        public List<Vehicle> Vehicles { get; set; } = new List<Vehicle>();
        [XmlIgnore] internal List<Office> Offices { get; set; } = new List<Office>();
        public List<Rental> Rentals { get; set; } = new List<Rental>();
    }

    internal sealed partial class RentalStore
    {
        public const string DemoAdmin = "driveflow.admin@outlook.com";
        public const string DemoMember = "deniz.kaya@gmail.com";
        public const string AdminPassword = "DriveFlowAdmin26!";
        public const string MemberPassword = "DriveFlowUye26!";
        public static readonly string[] Categories = { "Ekonomi", "Sedan", "SUV", "Premium" };
        public static readonly string[] Branches = { "İstanbul · Kadıköy", "İstanbul · Havalimanı", "Ankara · Çankaya" };
        public static readonly string[] PhotoNames = { "Renault Clio", "Fiat Egea", "Toyota Corolla", "Dacia Duster", "Peugeot 3008", "BMW 320i" };
        private static readonly XmlSerializer Serializer = new XmlSerializer(typeof(RentalData));
        private readonly PostgresDatabase veritabani;

        internal RentalStore(PostgresDatabase veritabani, string eskiXml = null)
        {
            this.veritabani = veritabani;
            veritabani.Initialize(() =>
            {
                if (!File.Exists(eskiXml)) return Seed();
                using (var akis = File.OpenRead(eskiXml)) return (RentalData)Serializer.Deserialize(akis);
            }, eskiXml);
        }

        public static RentalStore OpenConfigured()
        {
            var depo = new RentalStore(PostgresDatabase.OpenConfigured(),
                Path.Combine(PostgresDatabase.LocalSettingsFolder, "veriler.xml"));
            depo.BootstrapAdministrator();
            return depo;
        }

        public Member Authenticate(string epostaAdresi, string parola)
        {
            if (!DemoEnabled && (SameEmail(DemoAdmin, epostaAdresi) || SameEmail(DemoMember, epostaAdresi)))
                throw new InvalidOperationException("Demo hesapları bu oturumda devre dışı.");
            var sonuc = veritabani.WithLogin(epostaAdresi, (uye, yazici) =>
            {
                if (uye == null || uye.Disabled) return (Member: (Member)null, Locked: false);
                // Veritabanından okunan zamanlar yerel saate çevrildiği için karşılaştırma da yerel saatle yapılır.
                var simdi = DateTime.Now;
                if (uye.LockedUntil > simdi) return (Member: (Member)null, Locked: true);
                if (Verify(uye, parola))
                {
                    if (uye.FailedLogins != 0) yazici.SetLoginState(uye.Id, 0, null);
                    return (Member: uye, Locked: false);
                }
                int hatalar = uye.LockedUntil.HasValue ? 1 : uye.FailedLogins + 1;
                bool kilitli = hatalar >= 5;
                yazici.SetLoginState(uye.Id, hatalar, kilitli ? simdi.AddMinutes(15) : (DateTime?)null);
                return (Member: (Member)null, Locked: kilitli);
            });
            if (sonuc.Locked) throw new InvalidOperationException("Çok fazla hatalı deneme. 15 dakika sonra tekrar deneyin.");
            return sonuc.Member ?? throw new InvalidOperationException("E-posta veya parola hatalı ya da hesabınız askıya alınmış.");
        }

        public Member Register(string ad, string epostaAdresi, string telefonNo, DateTime dogum, DateTime ehliyet, string parola)
        {
            ad = ad.Trim();
            epostaAdresi = epostaAdresi.Trim();
            telefonNo = telefonNo.Trim();
            if (ad.Length < 3) throw new InvalidOperationException("Adınızı ve soyadınızı yazın.");
            ValidateEmail(epostaAdresi);
            ValidatePhone(telefonNo);
            if (dogum.Date > DateTime.Today.AddYears(-21)) throw new InvalidOperationException("Üyelik için en az 21 yaşında olmalısınız.");
            if (ehliyet.Date < dogum.Date.AddYears(18) || ehliyet.Date > DateTime.Today.AddYears(-2))
                throw new InvalidOperationException("Ehliyetinizi en az iki yıl önce ve 18 yaşınızı doldurduktan sonra almış olmalısınız.");
            ValidatePassword(parola);

            var uye = MakeMember(ad, epostaAdresi, telefonNo, dogum.Date, ehliyet.Date, parola, false);
            return veritabani.Write((veri, yazici) =>
            {
                if (veri.Members.Any(m => SameEmail(m.Email, epostaAdresi)))
                    throw new InvalidOperationException("Bu e-posta adresi zaten kayıtlı.");
                yazici.InsertMember(uye);
                return uye;
            });
        }

        public RentalData View(Guid islemYapan)
        {
            return veritabani.Read(veri =>
            {
                var uye = RequireMember(veri, islemYapan);
                if (uye.IsAdmin) return veri;
                return new RentalData
                {
                    Members = new List<Member> { uye },
                    Offices = veri.Offices.Where(ofis => ofis.Active).ToList(),
                    Vehicles = veri.Vehicles.Where(v => v.Status != FleetStatus.Archived).ToList(),
                    Rentals = veri.Rentals.Where(r => r.MemberId == islemYapan || BlocksDates(r.Status)).ToList()
                };
            });
        }

        public static bool BlocksDates(RentalStatus durum)
        {
            return durum == RentalStatus.Pending || durum == RentalStatus.Approved || durum == RentalStatus.Active;
        }

        public static bool IsFree(Vehicle aracKaydi, IEnumerable<Rental> kiralamalar, DateTime baslangicTarihi, DateTime bitisTarihi)
        {
            return aracKaydi.Status == FleetStatus.Available && !kiralamalar.Any(r => r.VehicleId == aracKaydi.Id && BlocksDates(r.Status)
                && r.Start < bitisTarihi && (r.End > baslangicTarihi || (r.Status == RentalStatus.Active && r.End <= DateTime.Today)));
        }

        internal const short WeekendCampaignPercent = 10;

        internal Rental Reserve(Guid islemYapan, Guid aracKimligi, DateTime baslangicTarihi, DateTime bitisTarihi,
            decimal teklifUcreti, short paketAy = 0)
        {
            baslangicTarihi = baslangicTarihi.Date;
            bitisTarihi = bitisTarihi.Date;
            if (paketAy == 0)
            {
                if (baslangicTarihi < DateTime.Today || bitisTarihi <= baslangicTarihi || (bitisTarihi - baslangicTarihi).Days > 60)
                    throw new InvalidOperationException("Bugünden başlayan veya ileri tarihli, 1–60 günlük bir aralık seçin.");
            }
            else if (baslangicTarihi < DateTime.Today || Rental.PackageTerm(baslangicTarihi, bitisTarihi) != paketAy)
                throw new InvalidOperationException("Aylık paket için bugünden başlayan veya ileri tarihli, 1–6 aylık bir süre seçin.");
            return veritabani.Write((veri, yazici) =>
            {
                if (RequireMember(veri, islemYapan).IsAdmin) throw new InvalidOperationException("Kiralama için üye hesabı kullanın.");
                var aracKaydi = veri.Vehicles.FirstOrDefault(v => v.Id == aracKimligi);
                if (aracKaydi == null || !IsFree(aracKaydi, veri.Rentals, baslangicTarihi, bitisTarihi))
                    throw new InvalidOperationException("Araç seçilen tarihlerde müsait değil.");
                decimal tarife = paketAy > 0 ? aracKaydi.MonthlyRateFor(paketAy) : aracKaydi.DailyRate;
                if (tarife != teklifUcreti)
                    throw new InvalidOperationException("Ücret değişti. Güncellenen fiyatı kontrol edip yeniden deneyin.");
                var kiralama = new Rental
                {
                    Id = Guid.NewGuid(), MemberId = islemYapan, VehicleId = aracKaydi.Id, VehicleName = aracKaydi.Name,
                    Plate = aracKaydi.Plate, Branch = aracKaydi.Branch, Start = baslangicTarihi, End = bitisTarihi, DailyRate = aracKaydi.DailyRate,
                    Status = RentalStatus.Pending, WeekendDiscountPercent = paketAy == 0 ? WeekendCampaignPercent : (short)0,
                    PackageMonths = paketAy, PackageMonthlyRate = paketAy > 0 ? tarife : 0m
                };
                yazici.InsertRental(kiralama);
                if (paketAy == 0) yazici.SaveWeekendDiscount(kiralama);
                yazici.RentalEvent(kiralama.Id, islemYapan, "Talep oluşturuldu", paketAy > 0 ? paketAy + " aylık paket" : "");
                return kiralama;
            });
        }

        public void ChangeRental(Guid islemYapan, Guid kiralamaKimligi, RentalStatus sonraki, string gerekceMetni = "", VehicleInspection kontrolKaydi = null)
        {
            veritabani.Write((veri, yazici) =>
            {
                var uye = RequireMember(veri, islemYapan);
                var kiralama = veri.Rentals.FirstOrDefault(r => r.Id == kiralamaKimligi);
                if (kiralama == null || (!uye.IsAdmin && kiralama.MemberId != islemYapan))
                    throw new InvalidOperationException("Kiralama kaydına erişilemiyor.");
                bool bekleyen = kiralama.Status == RentalStatus.Pending;
                bool onaylanan = kiralama.Status == RentalStatus.Approved;
                bool aktif = kiralama.Status == RentalStatus.Active;
                gerekceMetni = TrimNote(gerekceMetni);
                if ((sonraki == RentalStatus.Cancelled || sonraki == RentalStatus.Rejected || sonraki == RentalStatus.Approved) && gerekceMetni.Length == 0)
                    throw new InvalidOperationException("İşlemin gerekçesini yazın.");
                if (sonraki == RentalStatus.Cancelled && (bekleyen || onaylanan)) { }
                else if (uye.IsAdmin && sonraki == RentalStatus.Rejected && bekleyen) { }
                else if (uye.IsAdmin && sonraki == RentalStatus.Approved && bekleyen && kiralama.End > DateTime.Today) { }
                else if (uye.IsAdmin && sonraki == RentalStatus.Active && onaylanan)
                {
                    if (DateTime.Today < kiralama.Start || DateTime.Today >= kiralama.End)
                        throw new InvalidOperationException("Teslim, planlanan alış ve iade tarihleri arasında yapılabilir.");
                    if (veri.Rentals.Any(r => r.VehicleId == kiralama.VehicleId && r.Status == RentalStatus.Active))
                        throw new InvalidOperationException("Araç önceki kiralamadan henüz dönmedi.");
                    yazici.InsertInspection(kiralama.Id, islemYapan, false, ValidateInspection(kontrolKaydi));
                    kiralama.PickedUpAt = DateTime.Now;
                }
                else if (uye.IsAdmin && sonraki == RentalStatus.Returned && aktif)
                {
                    ValidateInspection(kontrolKaydi);
                    var onceki = yazici.ReadInspections(kiralama.Id).FirstOrDefault(i => !i.Returning);
                    if (onceki != null && kontrolKaydi.Odometer < onceki.Odometer)
                        throw new InvalidOperationException("İade kilometresi teslim kilometresinden küçük olamaz.");
                    yazici.InsertInspection(kiralama.Id, islemYapan, true, kontrolKaydi);
                    kiralama.ReturnedAt = DateTime.Now;
                    kiralama.LateFee += LateDays(kiralama.End, kiralama.ReturnedAt.Value.Date) * kiralama.LateDailyRate;
                    yazici.SaveBilling(kiralama);
                }
                else throw new InvalidOperationException("Bu işlem kiralamanın mevcut durumunda yapılamaz.");
                kiralama.Status = sonraki;
                yazici.UpdateRental(kiralama);
                yazici.RentalEvent(kiralama.Id, islemYapan, FormTools.RentalLabel(sonraki), gerekceMetni);
                return true;
            });
        }

        internal List<Office> Offices(Guid islemYapan) => veritabani.Read((veri) =>
        {
            RequireMember(veri, islemYapan);
            return veri.Offices.Where(ofis => ofis.Active).ToList();
        });

        internal void SaveOffice(Guid islemYapan, Office ofis)
        {
            ofis.Name = (ofis.Name ?? "").Trim();
            ofis.Address = (ofis.Address ?? "").Trim();
            ofis.Phone = (ofis.Phone ?? "").Trim();
            ofis.Hours = (ofis.Hours ?? "").Trim();
            if (ofis.Name.Length < 2 || ofis.Name.Length > 100 || ofis.Name.Contains("\n") || ofis.Name.Contains("\r"))
                throw new InvalidOperationException("2–100 karakterlik bir ofis adı yazın.");
            if (ofis.Address.Length > 240 || ofis.Phone.Length > 40 || ofis.Hours.Length > 100)
                throw new InvalidOperationException("Adres, telefon veya çalışma saatleri alanı çok uzun.");

            veritabani.Write((veri, yazici) =>
            {
                RequireMember(veri, islemYapan, yonetici: true);
                if (veri.Offices.Any(o => o.Id != ofis.Id &&
                    string.Compare(o.Name, ofis.Name, true, FormTools.Turkish) == 0))
                    throw new InvalidOperationException("Bu ada sahip bir ofis zaten var.");
                var eskiOfis = veri.Offices.SingleOrDefault(o => o.Id == ofis.Id);
                if (ofis.Id != 0 && (eskiOfis == null || !eskiOfis.Active))
                    throw new InvalidOperationException("Aktif ofis bulunamadı.");
                yazici.SaveOffice(ofis, eskiOfis?.Name);
                return true;
            });
        }

        internal void RemoveOffice(Guid islemYapan, long ofisKimligi)
        {
            veritabani.Write((veri, yazici) =>
            {
                RequireMember(veri, islemYapan, yonetici: true);
                var ofis = veri.Offices.SingleOrDefault(o => o.Id == ofisKimligi && o.Active);
                if (ofis == null) return false;
                if (veri.Vehicles.Any(arac => arac.Branch == ofis.Name && arac.Status != FleetStatus.Archived))
                    throw new InvalidOperationException("Bu ofisin filodaki araçlarını önce başka bir ofise taşıyın.");
                if (veri.Rentals.Any(kiralama => kiralama.Branch == ofis.Name && BlocksDates(kiralama.Status)))
                    throw new InvalidOperationException("Ofisi kaldırmadan önce açık kiralamalarını kapatın.");
                yazici.DeactivateOffice(ofis.Id);
                return true;
            });
        }

        internal const decimal MaxMonthlyRate = 2000000m;

        public void SaveVehicle(Guid islemYapan, Vehicle aracKaydi, string bakimNotu = "", byte[] gorsel = null, bool gorseliDegistir = false)
        {
            aracKaydi.Name = aracKaydi.Name.Trim();
            aracKaydi.Plate = aracKaydi.Plate.Trim().ToUpperInvariant();
            if (aracKaydi.Name.Length < 2 || !Regex.IsMatch(aracKaydi.Plate, @"^[0-9]{2} ?[A-Z]{1,3} ?[0-9]{2,4}$"))
                throw new InvalidOperationException("Araç adı ve geçerli bir plaka girin (ör. 34 RT 120).");
            if (aracKaydi.DailyRate <= 0) throw new InvalidOperationException("Günlük ücret sıfırdan büyük olmalı.");
            if (new[] { aracKaydi.MonthlyRate1To2, aracKaydi.MonthlyRate3To4, aracKaydi.MonthlyRate5To6 }
                .Any(tutar => tutar.HasValue && (tutar.Value <= 0 || tutar.Value > MaxMonthlyRate)))
                throw new InvalidOperationException("Aylık araç tarifeleri sıfırdan büyük ve en fazla " + FormTools.Money(MaxMonthlyRate) + " olmalı.");
            if (gorsel?.Length > 2097152) throw new InvalidOperationException("Araç fotoğrafı en fazla 2 MB olabilir.");
            bakimNotu = TrimNote(bakimNotu);
            veritabani.Write((veri, yazici) =>
            {
                RequireMember(veri, islemYapan, yonetici: true);
                if (!veri.Offices.Any(o => o.Active && o.Name == aracKaydi.Branch))
                    throw new InvalidOperationException("Geçerli bir ofis seçin. Ofis adı değiştiyse araç düzenleme ekranını yeniden açın.");
                string plaka = aracKaydi.Plate.Replace(" ", "");
                if (veri.Vehicles.Any(v => v.Id != aracKaydi.Id && v.Plate.Replace(" ", "") == plaka))
                    throw new InvalidOperationException("Bu plakaya sahip bir araç zaten kayıtlı.");
                var mevcutKayit = veri.Vehicles.FirstOrDefault(v => v.Id == aracKaydi.Id);
                bool ekle = aracKaydi.Id == Guid.Empty;
                if (!ekle)
                {
                    if (mevcutKayit == null) throw new InvalidOperationException("Araç kaydı bulunamadı.");
                    bool rezervasyonuEtkiler = aracKaydi.Status != FleetStatus.Available || aracKaydi.Plate != mevcutKayit.Plate || aracKaydi.Branch != mevcutKayit.Branch;
                    if (rezervasyonuEtkiler && veri.Rentals.Any(r => r.VehicleId == aracKaydi.Id && BlocksDates(r.Status)
                        && (r.End > DateTime.Today || r.Status == RentalStatus.Active)))
                        throw new InvalidOperationException("Açık kiralama varken aracın plakası, şubesi veya uygunluk durumu değiştirilemez.");
                }
                bool halDegisikligi = mevcutKayit != null ? mevcutKayit.Status != aracKaydi.Status : aracKaydi.Status != FleetStatus.Available;
                if (halDegisikligi && bakimNotu.Length == 0)
                    throw new InvalidOperationException("Durum değişikliğinin gerekçesini yazın.");
                if (ekle) aracKaydi.Id = Guid.NewGuid();
                yazici.SaveVehicle(aracKaydi, ekle);
                yazici.SaveMonthlyRates(aracKaydi);
                if (gorseliDegistir) yazici.SavePhoto(aracKaydi.Id, gorsel);
                if (halDegisikligi || bakimNotu.Length > 0)
                    yazici.MaintenanceEvent(aracKaydi.Id, islemYapan, aracKaydi.Status, bakimNotu);
                return true;
            });
        }

        public void SetMemberDisabled(Guid islemYapan, Guid uyeKimligi, bool askida)
        {
            veritabani.Write((veri, yazici) =>
            {
                RequireMember(veri, islemYapan, yonetici: true);
                var uye = veri.Members.FirstOrDefault(m => m.Id == uyeKimligi && !m.IsAdmin);
                if (uye == null) throw new InvalidOperationException("Üye kaydı bulunamadı.");
                yazici.SetMemberDisabled(uye.Id, askida);
                return true;
            });
        }

        private static Member RequireMember(RentalData veri, Guid islemYapan, bool yonetici = false)
        {
            var uye = veri.Members.FirstOrDefault(m => m.Id == islemYapan && !m.Disabled);
            if (uye == null || (yonetici && !uye.IsAdmin)) throw new InvalidOperationException("Bu işlem için geçerli bir oturum gerekli.");
            return uye;
        }

        private static bool SameEmail(string kaydedilen, string girdi) => string.Equals(kaydedilen, girdi.Trim(), StringComparison.OrdinalIgnoreCase);

        private static void ValidateEmail(string epostaAdresi)
        {
            try
            {
                if (new MailAddress(epostaAdresi).Address != epostaAdresi) throw new FormatException();
            }
            catch (Exception hata) when (hata is FormatException || hata is ArgumentException)
            {
                throw new InvalidOperationException("Geçerli bir e-posta adresi yazın.");
            }
        }

        private static Member MakeMember(string ad, string epostaAdresi, string telefonNo, DateTime dogum, DateTime ehliyet, string parola, bool yonetici)
        {
            byte[] tuz = new byte[24];
            using (var rastgeleUretec = RandomNumberGenerator.Create()) rastgeleUretec.GetBytes(tuz);
            return new Member
            {
                Id = Guid.NewGuid(), Name = ad, Email = epostaAdresi, Phone = telefonNo, BirthDate = dogum, LicenseDate = ehliyet,
                Salt = Convert.ToBase64String(tuz), PasswordHash = Convert.ToBase64String(Derive(parola, tuz)), IsAdmin = yonetici
            };
        }

        private static byte[] Derive(string parola, byte[] tuz)
        {
            using (var pbkdf = new Rfc2898DeriveBytes(parola, tuz, 600000, HashAlgorithmName.SHA256)) return pbkdf.GetBytes(32);
        }

        private static bool Verify(Member uye, string parola)
        {
            byte[] beklenen = Convert.FromBase64String(uye.PasswordHash);
            byte[] gercek = Derive(parola, Convert.FromBase64String(uye.Salt));
            int fark = beklenen.Length ^ gercek.Length;
            for (int i = 0; i < Math.Min(beklenen.Length, gercek.Length); i++) fark |= beklenen[i] ^ gercek[i];
            return fark == 0;
        }

        private static RentalData Seed()
        {
            var veri = new RentalData();
            veri.Members.Add(MakeMember("DriveFlow Yönetimi", DemoAdmin, "", new DateTime(1988, 4, 12), new DateTime(2008, 5, 1), AdminPassword, true));
            veri.Members.Add(MakeMember("Deniz Kaya", DemoMember, "0555 010 2026", new DateTime(1996, 9, 18), new DateTime(2015, 3, 10), MemberPassword, false));
            veri.Vehicles.AddRange(new[]
            {
                SeedVehicle(0, "34 RT 120", 0, "Manuel", "Benzin", 0, 990),
                SeedVehicle(1, "34 RT 245", 1, "Manuel", "Dizel", 0, 1190),
                SeedVehicle(2, "34 RT 386", 1, "Otomatik", "Hibrit", 1, 1490),
                SeedVehicle(3, "06 RT 412", 2, "Manuel", "Benzin", 2, 1650),
                SeedVehicle(4, "34 RT 507", 2, "Otomatik", "Benzin", 1, 1890),
                SeedVehicle(5, "06 RT 639", 3, "Otomatik", "Benzin", 2, 2790)
            });
            AddRandomData(veri);
            return veri;
        }

        private static Vehicle SeedVehicle(int fotograf, string plaka, int sinif, string vites, string yakitTuru, int subeAdi, decimal ucret)
        {
            return new Vehicle { Id = Guid.NewGuid(), Name = PhotoNames[fotograf], Plate = plaka, Category = Categories[sinif],
                Transmission = vites, Fuel = yakitTuru, Branch = Branches[subeAdi], Seats = 5, DailyRate = ucret, Photo = fotograf };
        }
    }
}
