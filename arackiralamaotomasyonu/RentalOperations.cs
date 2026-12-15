using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace arackiralamaotomasyonu
{
    internal enum PaymentStatus { Pending, Paid, Refunded }

    internal sealed class VehicleInspection
    {
        internal bool Returning { get; set; }
        internal int Odometer { get; set; }
        internal int Fuel { get; set; }
        internal string Damage { get; set; }
        internal string Note { get; set; }
        internal string Operator { get; set; }
        internal DateTime At { get; set; }
    }

    internal sealed class OperationEvent
    {
        internal DateTime At { get; set; }
        internal string Operator { get; set; }
        internal string Action { get; set; }
        internal string Note { get; set; }
    }

    internal sealed class RentalDetails
    {
        internal Rental Rental { get; set; }
        internal string Member { get; set; }
        internal List<VehicleInspection> Inspections { get; set; }
        internal List<OperationEvent> Events { get; set; }
    }

    internal struct ParolaDurumu
    {
        internal bool BosMu { get; set; }
        internal bool UzunlukTamam { get; set; }
        internal bool BuyukHarfVar { get; set; }
        internal bool KucukHarfVar { get; set; }
        internal bool RakamVar { get; set; }
        internal bool OzelKarakterVar { get; set; }
        internal bool BoslukYok { get; set; }
        internal int Puan { get; set; }
        internal bool Gecerli => !BosMu && UzunlukTamam && BuyukHarfVar && KucukHarfVar && RakamVar && OzelKarakterVar && BoslukYok;
    }

    internal sealed partial class RentalStore
    {
        internal static bool DemoEnabled => !string.Equals(
            Environment.GetEnvironmentVariable("DRIVEFLOW_DEMO"), "0", StringComparison.Ordinal);

        private void BootstrapAdministrator()
        {
            var epostaAdresi = Environment.GetEnvironmentVariable("DRIVEFLOW_ADMIN_EMAIL")?.Trim();
            var parola = Environment.GetEnvironmentVariable("DRIVEFLOW_ADMIN_PASSWORD");
            if (string.IsNullOrWhiteSpace(epostaAdresi) && string.IsNullOrEmpty(parola)) return;
            if (string.IsNullOrWhiteSpace(epostaAdresi) || string.IsNullOrEmpty(parola))
                throw new InvalidOperationException("Yönetici kurulumu için e-posta ve parola birlikte belirtilmeli.");
            ValidateEmail(epostaAdresi);
            ValidatePassword(parola);
            if (IsDemoEmail(epostaAdresi))
                throw new InvalidOperationException("Yönetici kurulumu için farklı bir e-posta kullanın.");
            veritabani.Write((veri, yazici) =>
            {
                if (veri.Members.Any(m => m.IsAdmin && !SameEmail(m.Email, DemoAdmin))) return false;
                if (veri.Members.Any(m => SameEmail(m.Email, epostaAdresi)))
                    throw new InvalidOperationException("Yönetici e-postası mevcut bir üyeye ait.");
                yazici.InsertMember(MakeMember("DriveFlow Yönetimi", epostaAdresi, "", new DateTime(1988, 1, 1), new DateTime(2008, 1, 1), parola, MemberRole.Admin));
                return true;
            });
        }

        internal static int LateDays(DateTime vade, DateTime mevcut) => Math.Max(0, (mevcut.Date - vade.Date).Days);
        internal static decimal EstimatedLateFee(Rental kiralama) => kiralama.Status == RentalStatus.Active
            ? kiralama.LateFee + LateDays(kiralama.End, DateTime.Today) * kiralama.LateDailyRate : kiralama.LateFee;

        internal static string PaymentLabel(PaymentStatus hal, bool depozitoTutari = false)
        {
            if (hal == PaymentStatus.Paid) return depozitoTutari ? "Alındı" : "Ödendi";
            return hal == PaymentStatus.Refunded ? "İade edildi" : "Bekliyor";
        }

        internal RentalDetails GetDetails(Guid islemYapan, Guid kimlik)
        {
            return veritabani.ReadRelated((veri, okuyucu) =>
            {
                var kiralama = RequireRental(veri, islemYapan, kimlik);
                return new RentalDetails
                {
                    Rental = kiralama, Member = veri.Members.Single(m => m.Id == kiralama.MemberId).Name,
                    Inspections = okuyucu.ReadInspections(kimlik), Events = okuyucu.ReadEvents(kimlik, false)
                };
            });
        }

        internal List<OperationEvent> GetMaintenance(Guid islemYapan, Guid aracKimligi)
        {
            return veritabani.ReadRelated((veri, okuyucu) =>
            {
                if (!CanManageVehicle(veri, RequireMember(veri, islemYapan), aracKimligi))
                    throw new InvalidOperationException("Bu aracın bakım geçmişine erişilemiyor.");
                return okuyucu.ReadEvents(aracKimligi, true);
            });
        }

        internal byte[] VehiclePhoto(Guid kimlik) => veritabani.GetPhoto(kimlik);

        internal void ChangeDates(Guid islemYapan, Guid kimlik, DateTime baslangicTarihi, DateTime bitisTarihi, string gerekceMetni)
        {
            baslangicTarihi = baslangicTarihi.Date;
            bitisTarihi = bitisTarihi.Date;
            gerekceMetni = TrimNote(gerekceMetni);
            if (gerekceMetni.Length == 0) throw new InvalidOperationException("Tarih değişikliği gerekçesini yazın.");
            veritabani.Write((veri, yazici) =>
            {
                var r = RequireRental(veri, islemYapan, kimlik);
                bool aktif = r.Status == RentalStatus.Active;
                if (!BlocksDates(r.Status)) throw new InvalidOperationException("Bu kiralamanın tarihleri değiştirilemez.");
                if (aktif && (baslangicTarihi != r.Start || bitisTarihi <= r.End || bitisTarihi <= DateTime.Today))
                    throw new InvalidOperationException("Teslim edilmiş araç için yalnızca iade tarihi ileri alınabilir.");
                if (r.HistoricalTotal.HasValue)
                    throw new InvalidOperationException("Sabit bedelli eski kiralamanın tarihleri değiştirilemez.");
                if (!aktif && baslangicTarihi < DateTime.Today)
                    throw new InvalidOperationException("Bugünden başlayan veya ileri tarihli bir alış günü seçin.");
                short yeniPaketAy = 0;
                if (r.PackageMonths > 0)
                {
                    yeniPaketAy = Rental.PackageTerm(baslangicTarihi, bitisTarihi);
                    if ((!aktif && yeniPaketAy != r.PackageMonths) || (aktif && yeniPaketAy <= r.PackageMonths))
                        throw new InvalidOperationException("Paket süresi teslimden önce sabittir. Teslimden sonra 6 aya kadar tam aylarla uzatılabilir.");
                }
                else if (bitisTarihi <= baslangicTarihi || (bitisTarihi - baslangicTarihi).Days > 60)
                    throw new InvalidOperationException("1–60 günlük bir kiralama aralığı seçin.");
                if (baslangicTarihi == r.Start && bitisTarihi == r.End) throw new InvalidOperationException("En az bir tarihi değiştirin.");
                var aracKaydi = veri.Vehicles.Single(v => v.Id == r.VehicleId);
                if (!IsFree(aracKaydi, veri.Rentals.Where(x => x.Id != r.Id), baslangicTarihi, bitisTarihi))
                    throw new InvalidOperationException("Araç yeni tarih aralığında müsait değil.");
                var eskiBaslangic = r.Start;
                var eskiBitis = r.End;
                if (aktif && DateTime.Today > eskiBitis && r.PackageMonths == 0)
                {
                    r.LateFee = EstimatedLateFee(r);
                    yazici.SaveBilling(r);
                }
                r.Start = baslangicTarihi;
                r.End = bitisTarihi;
                r.PackageMonths = yeniPaketAy;
                yazici.SaveDates(r);
                if (!aktif && r.Status == RentalStatus.Approved)
                {
                    r.Status = RentalStatus.Pending;
                    yazici.UpdateRental(r);
                }
                yazici.RentalEvent(kimlik, islemYapan, aktif ? "Süre uzatıldı" : "Tarihler değiştirildi",
                    TrimNote(FormTools.Date(eskiBaslangic) + " – " + FormTools.Date(eskiBitis) + " → " +
                        FormTools.Date(baslangicTarihi) + " – " + FormTools.Date(bitisTarihi) + " · " + gerekceMetni, kirp: true));
                return true;
            });
        }

        internal static decimal PaymentLimit(Rental kiralama)
            => Math.Min(9999999999.99m, Math.Max(10000000m, Math.Max(kiralama.Collected, kiralama.Total + EstimatedLateFee(kiralama))));

        internal void SavePayment(Guid islemYapan, Guid kimlik, PaymentStatus odemeBilgisi, decimal tahsilEdilen,
            PaymentStatus depozitoDurumu, decimal depozitoTutari, string aciklamaNotu)
        {
            if (!Enum.IsDefined(typeof(PaymentStatus), odemeBilgisi) || !Enum.IsDefined(typeof(PaymentStatus), depozitoDurumu)
                || tahsilEdilen < 0 || depozitoTutari < 0 || depozitoTutari > 10000000)
                throw new InvalidOperationException("Ödeme ve depozito bilgilerini kontrol edin.");
            if ((odemeBilgisi != PaymentStatus.Pending && tahsilEdilen == 0) || (depozitoDurumu != PaymentStatus.Pending && depozitoTutari == 0))
                throw new InvalidOperationException("Tahsilat veya iade için sıfırdan büyük bir tutar girin.");
            if (odemeBilgisi == PaymentStatus.Pending) tahsilEdilen = 0;
            veritabani.Write((veri, yazici) =>
            {
                var r = RequireRental(veri, islemYapan, kimlik);
                if (!CanManageRental(veri, RequireMember(veri, islemYapan), r))
                    throw new InvalidOperationException("Ödeme kaydını yalnız yönetici veya aracın ofisindeki personel girebilir.");
                if (tahsilEdilen > PaymentLimit(r)) throw new InvalidOperationException("Tahsilat tutarını kontrol edin.");
                if (odemeBilgisi == PaymentStatus.Refunded && r.Payment == PaymentStatus.Pending)
                    throw new InvalidOperationException("Önce bir tahsilat kaydı oluşturun.");
                if (depozitoDurumu == PaymentStatus.Refunded && r.DepositState == PaymentStatus.Pending)
                    throw new InvalidOperationException("Önce alınan depozitoyu kaydedin.");
                if ((odemeBilgisi == PaymentStatus.Refunded && tahsilEdilen != r.Collected) ||
                    (depozitoDurumu == PaymentStatus.Refunded && depozitoTutari != r.Deposit))
                    throw new InvalidOperationException("İade tutarı, kaydedilmiş tahsilatla aynı olmalı.");
                r.Payment = odemeBilgisi;
                r.Collected = tahsilEdilen;
                r.Deposit = depozitoTutari;
                r.DepositState = depozitoDurumu;
                yazici.SaveBilling(r);
                yazici.RentalEvent(kimlik, islemYapan, "Ödeme ve depozito kaydı",
                    TrimNote(PaymentLabel(odemeBilgisi) + " " + FormTools.Money(tahsilEdilen) + " · Depozito " +
                        PaymentLabel(depozitoDurumu, true) + " " + FormTools.Money(depozitoTutari) + " · " + TrimNote(aciklamaNotu), kirp: true));
                return true;
            });
        }

        /// <summary>Üyenin kendi profil resmi; yoksa null.</summary>
        internal byte[] ProfilFotografi(Guid islemYapan) => veritabani.GetMemberPhoto(islemYapan);

        /// <summary>Üyenin profil resmini kaydeder; null resmi kaldırır.</summary>
        internal void ProfilFotografiniKaydet(Guid islemYapan, byte[] baytlar)
        {
            veritabani.Write((veri, yazici) =>
            {
                RequireMember(veri, islemYapan);
                yazici.SaveMemberPhoto(islemYapan, baytlar);
                return true;
            });
        }

        internal void UpdateProfile(Guid islemYapan, string telefonNo)
        {
            telefonNo = telefonNo.Trim();
            ValidatePhone(telefonNo);
            veritabani.Write((veri, yazici) =>
            {
                RequireMember(veri, islemYapan);
                yazici.SavePhone(islemYapan, telefonNo);
                return true;
            });
        }

        internal void ChangePassword(Guid islemYapan, string mevcut, string yeniParola)
        {
            ValidatePassword(yeniParola);
            veritabani.Write((veri, yazici) =>
            {
                var uye = RequireMember(veri, islemYapan);
                if (!Verify(uye, mevcut)) throw new InvalidOperationException("Mevcut parola hatalı.");
                WritePassword(yazici, uye, yeniParola);
                return true;
            });
        }

        internal string IssueResetCode(Guid islemYapan, Guid kimlik)
        {
            return veritabani.Write((veri, yazici) =>
            {
                RequireMember(veri, islemYapan, yonetici: true);
                var hesap = veri.Members.SingleOrDefault(m => m.Id == kimlik && !m.IsAdmin && !m.Disabled && !IsDemoEmail(m.Email));
                if (hesap == null) throw new InvalidOperationException("Etkin bir üye veya personel hesabı seçin.");
                var baytlar = new byte[16];
                using (var rastgeleUretec = RandomNumberGenerator.Create()) rastgeleUretec.GetBytes(baytlar);
                string kodDegeri = BitConverter.ToString(baytlar).Replace("-", "");
                yazici.SetReset(kimlik, HashCode(kodDegeri), DateTime.UtcNow.AddMinutes(30));
                return kodDegeri;
            });
        }

        internal void ResetPassword(string epostaAdresi, string kodDegeri, string parola)
        {
            ValidatePassword(parola);
            veritabani.WithLogin(epostaAdresi, (uye, yazici) =>
            {
                var normallestirilmis = kodDegeri.Trim().Replace("-", "").ToUpperInvariant();
                if (uye == null || uye.Disabled || !uye.ResetUntil.HasValue || uye.ResetUntil <= DateTime.Now || uye.ResetHash == null ||
                    !SameHash(uye.ResetHash, HashCode(normallestirilmis)))
                    throw new InvalidOperationException("Sıfırlama kodu geçersiz veya süresi dolmuş.");
                WritePassword(yazici, uye, parola);
                return true;
            });
        }

        private static string HashCode(string kodDegeri)
        {
            using (var sha = SHA256.Create()) return Convert.ToBase64String(sha.ComputeHash(Encoding.UTF8.GetBytes(kodDegeri)));
        }

        private static bool SameHash(string beklenen, string gercek)
        {
            int fark = beklenen.Length ^ gercek.Length;
            for (int i = 0; i < Math.Min(beklenen.Length, gercek.Length); i++) fark |= beklenen[i] ^ gercek[i];
            return fark == 0;
        }

        private static void WritePassword(PostgresDatabase.Writer yazici, Member uye, string parola)
        {
            if (IsDemoEmail(uye.Email))
                throw new InvalidOperationException("Demo hesabı parolası değiştirilemez. Kendi üye hesabınızı kullanın.");
            var tuz = new byte[24];
            using (var rastgeleUretec = RandomNumberGenerator.Create()) rastgeleUretec.GetBytes(tuz);
            yazici.SavePassword(uye.Id, Convert.ToBase64String(tuz), Convert.ToBase64String(Derive(parola, tuz)));
        }

        private static Rental RequireRental(RentalData veri, Guid islemYapan, Guid kimlik)
        {
            var uye = RequireMember(veri, islemYapan);
            var kiralama = veri.Rentals.SingleOrDefault(r => r.Id == kimlik && (r.MemberId == islemYapan || CanManageRental(veri, uye, r)));
            return kiralama ?? throw new InvalidOperationException("Kiralama kaydına erişilemiyor.");
        }

        private static void ValidatePhone(string telefonNo)
        {
            if (!Regex.IsMatch(telefonNo, @"^\+?[0-9() .-]{10,22}$") || Regex.Replace(telefonNo, "[^0-9]", "").Length < 10)
                throw new InvalidOperationException("En az 10 rakam içeren geçerli bir telefon numarası yazın.");
        }

        internal static ParolaDurumu EvaluatePassword(string parola)
        {
            parola = parola ?? "";
            bool bosMu = parola.Length == 0;
            bool uzunlukTamam = parola.Length >= 8 && parola.Length <= 120;
            bool buyukHarfVar = parola.Any(char.IsUpper);
            bool kucukHarfVar = parola.Any(char.IsLower);
            bool rakamVar = parola.Any(char.IsDigit);
            bool ozelKarakterVar = parola.Any(c => !char.IsLetterOrDigit(c) && !char.IsWhiteSpace(c));
            bool boslukYok = !parola.Any(char.IsWhiteSpace);

            int puan = 0;
            if (!bosMu && boslukYok)
            {
                if (uzunlukTamam) puan++;
                if (buyukHarfVar && kucukHarfVar) puan++;
                if (rakamVar) puan++;
                if (ozelKarakterVar) puan++;
            }

            return new ParolaDurumu
            {
                BosMu = bosMu,
                UzunlukTamam = uzunlukTamam,
                BuyukHarfVar = buyukHarfVar,
                KucukHarfVar = kucukHarfVar,
                RakamVar = rakamVar,
                OzelKarakterVar = ozelKarakterVar,
                BoslukYok = boslukYok,
                Puan = puan
            };
        }

        private static void ValidatePassword(string parola)
        {
            var durum = EvaluatePassword(parola);
            if (!durum.BoslukYok)
                throw new InvalidOperationException("Parola boşluk içeremez.");
            if (!durum.UzunlukTamam)
                throw new InvalidOperationException("Parolanız 8–120 karakter olmalı.");

            var eksikler = new List<string>();
            if (!durum.BuyukHarfVar) eksikler.Add("bir büyük harf");
            if (!durum.KucukHarfVar) eksikler.Add("bir küçük harf");
            if (!durum.RakamVar) eksikler.Add("bir rakam");
            if (!durum.OzelKarakterVar) eksikler.Add("bir özel karakter (!@#$% vb.)");

            if (eksikler.Count > 0)
            {
                string liste = eksikler.Count == 1
                    ? eksikler[0]
                    : string.Join(", ", eksikler.Take(eksikler.Count - 1)) + " ve " + eksikler[eksikler.Count - 1];
                throw new InvalidOperationException("Parolanız en az " + liste + " içermeli.");
            }
        }

        private static string TrimNote(string value, bool kirp = false)
        {
            value = (value ?? "").Trim();
            if (value.Length <= 500) return value;
            if (kirp) return value.Substring(0, 500);
            throw new InvalidOperationException("Not veya gerekçe en fazla 500 karakter olabilir.");
        }

        private static VehicleInspection ValidateInspection(VehicleInspection kontrolKaydi)
        {
            if (kontrolKaydi == null || kontrolKaydi.Odometer < 0 || kontrolKaydi.Odometer > 2000000 ||
                kontrolKaydi.Fuel < 0 || kontrolKaydi.Fuel > 100)
                throw new InvalidOperationException("Kilometre ve yakıt seviyesini kontrol edin.");
            kontrolKaydi.Damage = TrimNote(kontrolKaydi.Damage);
            kontrolKaydi.Note = TrimNote(kontrolKaydi.Note);
            if (kontrolKaydi.Damage.Length == 0) throw new InvalidOperationException("Hasar durumunu yazın. Hasar yoksa “Yok” yazabilirsiniz.");
            return kontrolKaydi;
        }
    }
}
