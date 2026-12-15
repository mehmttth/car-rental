using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace arackiralamaotomasyonu
{
    /// <summary>
    /// Yeni bir veritabanı ilk kez açıldığında rastgele örnek üyeler, araçlar ve kiralamalar üretir.
    /// Böylece raporlar, filo ve kiralama ekranları ilk açılışta dolu görünür.
    /// Rastgele üyelerin parolası demo üye parolasıyla aynıdır (DriveFlowUye26!).
    /// </summary>
    internal sealed partial class RentalStore
    {
        // Örnek üyelerin e-postaları gerçekçi görünsün diye yaygın alan adları arasında rastgele dağıtılır (e-posta gönderilmez).
        private static readonly string[] EpostaAlanlari = { "gmail.com", "hotmail.com", "outlook.com" };

        private static readonly string[] FirstNames =
            { "Ayşe", "Mehmet", "Elif", "Can", "Zeynep", "Burak", "Ece", "Emre", "Selin", "Kerem", "Derya", "Oğuz" };
        private static readonly string[] LastNames =
            { "Yılmaz", "Demir", "Şahin", "Çelik", "Aydın", "Öztürk", "Arslan", "Doğan", "Koç", "Kurt" };

        // Model sırasına göre: sınıf, vites, yakıt, taban günlük ücret.
        private static readonly (int Category, string Transmission, string Fuel, decimal Rate)[] Models =
        {
            (0, "Manuel", "Benzin", 950), (1, "Manuel", "Dizel", 1150), (1, "Otomatik", "Hibrit", 1450),
            (2, "Manuel", "Dizel", 1600), (2, "Otomatik", "Benzin", 1850), (3, "Otomatik", "Benzin", 2750)
        };

        private static void AddRandomData(RentalData veri, int ekUyeSayisi = 8, int ekAracSayisi = 12)
        {
            var rastgele = new Random();
            var bugun = DateTime.Today;

            // Üyeler: parola özetleri pahalı olduğundan paralel üretilir.
            var kullanilan = new HashSet<string>(veri.Members.Select(m => m.Email), StringComparer.OrdinalIgnoreCase);
            var ozellikler = new List<(string Name, string Email, string Phone, DateTime Birth, DateTime License)>();
            while (ozellikler.Count < ekUyeSayisi)
            {
                string ilk = FirstNames[rastgele.Next(FirstNames.Length)], son = LastNames[rastgele.Next(LastNames.Length)];
                string epostaAdresi = Ascii(ilk) + "." + Ascii(son) + rastgele.Next(10, 99) + "@" + EpostaAlanlari[rastgele.Next(EpostaAlanlari.Length)];
                if (!kullanilan.Add(epostaAdresi)) continue;
                var dogum = bugun.AddYears(-rastgele.Next(23, 61)).AddDays(-rastgele.Next(365));
                var ehliyet = dogum.AddYears(18 + rastgele.Next(0, 4)).AddDays(rastgele.Next(200));
                if (ehliyet > bugun.AddYears(-2)) ehliyet = bugun.AddYears(-2).AddDays(-rastgele.Next(30, 400));
                string telefonNo = string.Format(CultureInfo.InvariantCulture, "05{0:00} {1:000} {2:0000}",
                    rastgele.Next(30, 60), rastgele.Next(1000), rastgele.Next(10000));
                ozellikler.Add((ilk + " " + son, epostaAdresi, telefonNo, dogum, ehliyet));
            }
            veri.Members.AddRange(ozellikler.AsParallel().AsOrdered()
                .Select(s => MakeMember(s.Name, s.Email, s.Phone, s.Birth, s.License, MemberPassword, MemberRole.Customer)));

            // Araçlar: mevcut altı aracın yanına rastgele plakalı ek araçlar.
            var plakalar = new HashSet<string>(veri.Vehicles.Select(v => v.Plate.Replace(" ", "")));
            for (int i = 0; i < ekAracSayisi; i++)
            {
                int fotograf = rastgele.Next(Models.Length);
                int subeAdi = rastgele.Next(Branches.Length);
                string plaka;
                do plaka = (subeAdi == 2 ? "06" : "34") + " " + Letters(rastgele) + " " + rastgele.Next(100, 999);
                while (!plakalar.Add(plaka.Replace(" ", "")));
                var modelBilgisi = Models[fotograf];
                veri.Vehicles.Add(new Vehicle
                {
                    Id = Guid.NewGuid(), Name = ModelNames[fotograf], Plate = plaka, Category = Categories[modelBilgisi.Category],
                    Transmission = modelBilgisi.Transmission, Fuel = modelBilgisi.Fuel, Branch = Branches[subeAdi],
                    Seats = 5, // Filodaki modellerin hepsi 5 koltuklu (Duster ve 3008 dahil).
                    DailyRate = modelBilgisi.Rate + rastgele.Next(0, 31) * 10, Photo = fotograf,
                    Status = rastgele.Next(8) == 0 ? FleetStatus.Maintenance : FleetStatus.Available
                });
            }

            // Kiralamalar: her araç için geçmiş iadeler, bazen aktif bir teslim ve ileri tarihli talepler.
            var musteriler = veri.Members.Where(m => m.IsCustomer).ToList();
            var demo = musteriler.FirstOrDefault(m => SameEmail(m.Email, DemoMember));
            Member PickCustomer() => demo != null && rastgele.Next(4) == 0 ? demo : musteriler[rastgele.Next(musteriler.Count)];

            foreach (var aracKaydi in veri.Vehicles)
            {
                var imlec = bugun.AddDays(-rastgele.Next(60, 120));
                while (true)
                {
                    int uzunluk = rastgele.Next(2, 8);
                    if (imlec.AddDays(uzunluk) >= bugun.AddDays(-3)) break;
                    int zar = rastgele.Next(10);
                    var durum = zar == 0 ? RentalStatus.Cancelled : zar == 1 ? RentalStatus.Rejected : RentalStatus.Returned;
                    var kiralama = MakeRental(aracKaydi, PickCustomer(), imlec, imlec.AddDays(uzunluk), durum);
                    if (durum == RentalStatus.Returned)
                    {
                        kiralama.PickedUpAt = imlec.AddHours(9 + rastgele.Next(4));
                        kiralama.ReturnedAt = kiralama.End.AddHours(10 + rastgele.Next(6));
                    }
                    veri.Rentals.Add(kiralama);
                    imlec = kiralama.End.AddDays(rastgele.Next(1, 10));
                }
                if (aracKaydi.Status != FleetStatus.Available) continue;

                // İleri tarihli talep, varsa aktif kiralamanın planlanan bitişinden önce başlayamaz;
                // aksi halde kiralama_tarih_cakismasi kısıtı ilk kurulumu düşürür.
                var enErkenBaslangic = bugun.AddDays(3);
                if (rastgele.Next(10) < 4)
                {
                    var baslangicTarihi = bugun.AddDays(-rastgele.Next(1, 5));
                    var aktif = MakeRental(aracKaydi, PickCustomer(), baslangicTarihi, baslangicTarihi.AddDays(rastgele.Next(2, 7)), RentalStatus.Active);
                    aktif.PickedUpAt = baslangicTarihi.AddHours(9 + rastgele.Next(4));
                    veri.Rentals.Add(aktif);
                    if (aktif.End > enErkenBaslangic) enErkenBaslangic = aktif.End;
                }
                if (rastgele.Next(2) == 0)
                {
                    var baslangicTarihi = enErkenBaslangic.AddDays(rastgele.Next(0, 13));
                    veri.Rentals.Add(MakeRental(aracKaydi, PickCustomer(), baslangicTarihi, baslangicTarihi.AddDays(rastgele.Next(2, 6)),
                        rastgele.Next(2) == 0 ? RentalStatus.Pending : RentalStatus.Approved));
                }
            }
        }

        private static Rental MakeRental(Vehicle aracKaydi, Member uye, DateTime baslangicTarihi, DateTime bitisTarihi, RentalStatus durum)
        {
            return new Rental
            {
                Id = Guid.NewGuid(), MemberId = uye.Id, VehicleId = aracKaydi.Id, VehicleName = aracKaydi.Name,
                Plate = aracKaydi.Plate, Branch = aracKaydi.Branch, Start = baslangicTarihi.Date, End = bitisTarihi.Date,
                DailyRate = aracKaydi.DailyRate, Status = durum
            };
        }

        private static string Letters(Random rastgele)
        {
            const string alfabe = "ABCDEFGHJKLMNPRSTUVYZ";
            return new string(Enumerable.Range(0, 2).Select(_ => alfabe[rastgele.Next(alfabe.Length)]).ToArray());
        }

        private static string Ascii(string value)
        {
            var esleme = new Dictionary<char, char>
            {
                ['ç'] = 'c', ['ğ'] = 'g', ['ı'] = 'i', ['ö'] = 'o', ['ş'] = 's', ['ü'] = 'u',
                ['Ç'] = 'c', ['Ğ'] = 'g', ['İ'] = 'i', ['Ö'] = 'o', ['Ş'] = 's', ['Ü'] = 'u'
            };
            return new string(value.Select(c => esleme.TryGetValue(c, out var r) ? r : char.ToLowerInvariant(c)).ToArray());
        }
    }
}
