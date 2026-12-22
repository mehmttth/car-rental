using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using Npgsql;
using NpgsqlTypes;

namespace arackiralamaotomasyonu
{
    internal sealed partial class PostgresDatabase
    {
        private const long WriteLock = 721113061882614L;
        private readonly string baglantiMetni;
        /// <summary>
        /// Şemanın sahibi rolün bağlantısı (driveflow_owner). Yalnız kurulum ve şema güncellemelerinde kullanılır;
        /// uygulama günlük işlerini yalnız okuma/yazma yetkisi olan rolle (driveflow_app) yapar.
        /// Ayarlanmamışsa (eski kurulum veya dış sunucu) güncellemeler uygulama bağlantısıyla yapılır.
        /// </summary>
        private string sahipBaglantisi;

        internal PostgresDatabase(string baglantiMetni, string sahipBaglantisi = null)
        {
            this.baglantiMetni = baglantiMetni;
            this.sahipBaglantisi = string.IsNullOrWhiteSpace(sahipBaglantisi) ? null : sahipBaglantisi;
        }

        internal static string LocalSettingsFolder => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "DriveFlow");

        internal static PostgresDatabase OpenConfigured()
        {
            string disBaglanti = Environment.GetEnvironmentVariable("DRIVEFLOW_PG_CONNECTION");
            if (!string.IsNullOrWhiteSpace(disBaglanti))
                return new PostgresDatabase(disBaglanti, Environment.GetEnvironmentVariable("DRIVEFLOW_PG_OWNER_CONNECTION"));

            string ayarlar = Path.Combine(LocalSettingsFolder, "postgresql.dpapi");
            if (!File.Exists(ayarlar) && !YerelPostgresKurulumu.Calistir(LocalSettingsFolder))
                throw new InvalidOperationException("PostgreSQL bağlantısı ayarlanmamış. Belgeler\\VeritabaniSemasi.md dosyasındaki bağlantı adımlarını izleyin.");

            string baglantiBilgisi = Encoding.UTF8.GetString(ProtectedData.Unprotect(
                Convert.FromBase64String(File.ReadAllText(ayarlar).Trim()), null, DataProtectionScope.CurrentUser));
            var veritabani = new PostgresDatabase(baglantiBilgisi);
            string yerelSunucu = Path.Combine(LocalSettingsFolder, "postgresql-server.txt");
            if (File.Exists(yerelSunucu)) veritabani.StartLocalServerIfNeeded(File.ReadAllLines(yerelSunucu));

            // Şema sahibi ayrı bir role taşınır (sürüm 11 öncesi yerel kurulumlarda bir kez çalışır).
            string sahipDosyasi = Path.Combine(LocalSettingsFolder, "postgresql-owner.dpapi");
            if (!File.Exists(sahipDosyasi) && File.Exists(yerelSunucu))
                YerelPostgresKurulumu.SahipRolunuAyir(LocalSettingsFolder, baglantiBilgisi);
            if (File.Exists(sahipDosyasi))
                veritabani.sahipBaglantisi = Encoding.UTF8.GetString(ProtectedData.Unprotect(
                    Convert.FromBase64String(File.ReadAllText(sahipDosyasi).Trim()), null, DataProtectionScope.CurrentUser));
            return veritabani;
        }

        private void StartLocalServerIfNeeded(string[] yollar)
        {
            var ayarlar = new NpgsqlConnectionStringBuilder(baglantiMetni);
            if (ayarlar.Host != "127.0.0.1" || yollar.Length != 2) return;
            try
            {
                using (var baglanti = Open()) return;
            }
            catch (NpgsqlException hata) when (!(hata is PostgresException)) { }

            if (!File.Exists(yollar[0]) || !File.Exists(Path.Combine(yollar[1], "PG_VERSION")))
                throw new InvalidOperationException("DriveFlow için ayrılan yerel PostgreSQL dosyaları bulunamadı.");
            string gunluk = Path.Combine(Path.GetDirectoryName(yollar[1]), "postgresql.log");
            string argumanlar = "-D \"" + yollar[1] + "\" -l \"" + gunluk + "\" -o \"-h 127.0.0.1 -p " + ayarlar.Port + "\" -w -t 12 start";
            using (var surec = Process.Start(new ProcessStartInfo(yollar[0], argumanlar)
            {
                UseShellExecute = false, CreateNoWindow = true
            }))
            {
                if (surec == null || !surec.WaitForExit(15000))
                    throw new InvalidOperationException("Yerel PostgreSQL sunucusu başlatılamadı.");
            }
            // Bağlantıyı yeniden deneyerek eşzamanlı başka bir başlatmayı da destekleriz.
            using (var baglanti = Open()) { }
        }

        private NpgsqlConnection Open(bool sahipOlarak = false)
        {
            var baglanti = new NpgsqlConnection(sahipOlarak && sahipBaglantisi != null ? sahipBaglantisi : baglantiMetni);
            try { baglanti.Open(); return baglanti; }
            catch { baglanti.Dispose(); throw; }
        }

        internal void Initialize(Func<RentalData> ilkVeri, string xmlYolu)
        {
            using (var baglanti = Open(sahipOlarak: true))
            using (var islemBlogu = baglanti.BeginTransaction())
            {
                LockWrites(baglanti, islemBlogu);
                using (var kontrol = new NpgsqlCommand("SELECT to_regclass('driveflow.kurulum') IS NOT NULL", baglanti, islemBlogu))
                {
                    if (!(bool)kontrol.ExecuteScalar()) RunSchema(baglanti, islemBlogu, "DriveFlow.PostgreSql.Schema");
                }
                using (var kontrol = new NpgsqlCommand("SELECT 1 FROM driveflow.kurulum WHERE surum = 1", baglanti, islemBlogu))
                {
                    if (kontrol.ExecuteScalar() == null)
                    {
                        var veri = ilkVeri();
                        var yazici = new Writer(baglanti, islemBlogu);
                        foreach (var uye in veri.Members) yazici.InsertMember(uye, ilkSema: true);
                        foreach (var aracKaydi in veri.Vehicles) yazici.SaveVehicle(aracKaydi, true);
                        foreach (var kiralama in veri.Rentals) yazici.InsertRental(kiralama);
                        RecordVersion(baglanti, islemBlogu, 1, File.Exists(xmlYolu) ? "xml" : "ornek");
                    }
                }
                using (var kontrol = new NpgsqlCommand("SELECT 1 FROM driveflow.kurulum WHERE surum = 2", baglanti, islemBlogu))
                {
                    if (kontrol.ExecuteScalar() == null)
                    {
                        RunSchema(baglanti, islemBlogu, "DriveFlow.PostgreSql.Operations");
                        RecordVersion(baglanti, islemBlogu, 2, "uygulama");
                    }
                }
                using (var kontrol = new NpgsqlCommand("SELECT 1 FROM driveflow.kurulum WHERE surum = 3", baglanti, islemBlogu))
                {
                    if (kontrol.ExecuteScalar() == null)
                    {
                        RunSchema(baglanti, islemBlogu, "DriveFlow.PostgreSql.Profile");
                        RecordVersion(baglanti, islemBlogu, 3, "uygulama");
                    }
                }
                using (var kontrol = new NpgsqlCommand("SELECT 1 FROM driveflow.kurulum WHERE surum = 4", baglanti, islemBlogu))
                {
                    if (kontrol.ExecuteScalar() == null)
                    {
                        RunSchema(baglanti, islemBlogu, "DriveFlow.PostgreSql.Email");
                        RecordVersion(baglanti, islemBlogu, 4, "uygulama");
                    }
                }
                using (var kontrol = new NpgsqlCommand("SELECT 1 FROM driveflow.kurulum WHERE surum = 5", baglanti, islemBlogu))
                {
                    if (kontrol.ExecuteScalar() == null)
                    {
                        RunSchema(baglanti, islemBlogu, "DriveFlow.PostgreSql.BookingTerms");
                        RecordVersion(baglanti, islemBlogu, 5, "uygulama");
                    }
                }
                using (var kontrol = new NpgsqlCommand("SELECT 1 FROM driveflow.kurulum WHERE surum = 6", baglanti, islemBlogu))
                {
                    if (kontrol.ExecuteScalar() == null)
                    {
                        RunSchema(baglanti, islemBlogu, "DriveFlow.PostgreSql.MonthlyPackages");
                        RecordVersion(baglanti, islemBlogu, 6, "uygulama");
                    }
                }
                using (var kontrol = new NpgsqlCommand("SELECT 1 FROM driveflow.kurulum WHERE surum = 7", baglanti, islemBlogu))
                {
                    if (kontrol.ExecuteScalar() == null)
                    {
                        RunSchema(baglanti, islemBlogu, "DriveFlow.PostgreSql.OfficeManagement");
                        RecordVersion(baglanti, islemBlogu, 7, "uygulama");
                    }
                }
                using (var kontrol = new NpgsqlCommand("SELECT 1 FROM driveflow.kurulum WHERE surum = 8", baglanti, islemBlogu))
                {
                    if (kontrol.ExecuteScalar() == null)
                    {
                        RunSchema(baglanti, islemBlogu, "DriveFlow.PostgreSql.MemberMonthlyPackages");
                        RecordVersion(baglanti, islemBlogu, 8, "uygulama");
                    }
                }
                using (var kontrol = new NpgsqlCommand("SELECT 1 FROM driveflow.kurulum WHERE surum = 9", baglanti, islemBlogu))
                {
                    if (kontrol.ExecuteScalar() == null)
                    {
                        RunSchema(baglanti, islemBlogu, "DriveFlow.PostgreSql.OfficeRemoval");
                        RecordVersion(baglanti, islemBlogu, 9, "uygulama");
                    }
                }
                using (var kontrol = new NpgsqlCommand("SELECT 1 FROM driveflow.kurulum WHERE surum = 10", baglanti, islemBlogu))
                {
                    if (kontrol.ExecuteScalar() == null)
                    {
                        RunSchema(baglanti, islemBlogu, "DriveFlow.PostgreSql.VehiclePhotos");
                        RecordVersion(baglanti, islemBlogu, 10, "uygulama");
                    }
                }
                using (var kontrol = new NpgsqlCommand("SELECT 1 FROM driveflow.kurulum WHERE surum = 11", baglanti, islemBlogu))
                {
                    if (kontrol.ExecuteScalar() == null)
                    {
                        RunSchema(baglanti, islemBlogu, "DriveFlow.PostgreSql.Roles");
                        RecordVersion(baglanti, islemBlogu, 11, "uygulama");
                    }
                }
                GrantApplicationRole(baglanti, islemBlogu);
                islemBlogu.Commit();
            }
        }

        /// <summary>
        /// Uygulama rolüne yalnız okuma, ekleme ve güncelleme yetkisi verir (silme, tablo oluşturma veya değiştirme yok).
        /// Her açılışta tekrarlanır ki yeni sürümlerin tabloları da kapsansın. Tek rol kullanılıyorsa bir şey yapmaz.
        /// </summary>
        private void GrantApplicationRole(NpgsqlConnection baglanti, NpgsqlTransaction islemBlogu)
        {
            if (sahipBaglantisi == null) return;
            var uygulama = new NpgsqlConnectionStringBuilder(baglantiMetni);
            var sahip = new NpgsqlConnectionStringBuilder(sahipBaglantisi);
            if (string.Equals(uygulama.Username, sahip.Username, StringComparison.Ordinal)) return;
            string rol = "\"" + uygulama.Username.Replace("\"", "\"\"") + "\"";
            string vt = "\"" + baglanti.Database.Replace("\"", "\"\"") + "\"";
            foreach (string sql in new[]
            {
                "GRANT CONNECT ON DATABASE " + vt + " TO " + rol,
                "GRANT USAGE ON SCHEMA driveflow TO " + rol,
                "GRANT SELECT, INSERT, UPDATE ON ALL TABLES IN SCHEMA driveflow TO " + rol,
                "REVOKE INSERT, UPDATE ON driveflow.kurulum FROM " + rol,
                "REVOKE DELETE, TRUNCATE, REFERENCES, TRIGGER ON ALL TABLES IN SCHEMA driveflow FROM " + rol,
                "GRANT USAGE, SELECT ON ALL SEQUENCES IN SCHEMA driveflow TO " + rol
            })
                using (var komut = new NpgsqlCommand(sql, baglanti, islemBlogu)) komut.ExecuteNonQuery();
        }

        private static void RecordVersion(NpgsqlConnection baglanti, NpgsqlTransaction islemBlogu, int surum, string kaynak)
        {
            using (var komut = new NpgsqlCommand("INSERT INTO driveflow.kurulum(surum, kaynak) VALUES (@surum, @kaynak)", baglanti, islemBlogu))
            {
                komut.Parameters.AddWithValue("surum", surum);
                komut.Parameters.AddWithValue("kaynak", kaynak);
                komut.ExecuteNonQuery();
            }
        }

        private static void RunSchema(NpgsqlConnection baglanti, NpgsqlTransaction islemBlogu, string kaynakAdi)
        {
            using (var akis = Assembly.GetExecutingAssembly().GetManifestResourceStream(kaynakAdi))
            using (var okuyucu = new StreamReader(akis, Encoding.UTF8))
            using (var komut = new NpgsqlCommand(okuyucu.ReadToEnd(), baglanti, islemBlogu))
                komut.ExecuteNonQuery();
        }

        internal T Read<T>(Func<RentalData, T> oku) => ReadRelated((veri, okuyucu) => oku(veri));

        internal T Write<T>(Func<RentalData, Writer, T> uygula)
        {
            using (var baglanti = Open())
            using (var islemBlogu = baglanti.BeginTransaction(IsolationLevel.ReadCommitted))
            {
                // Mevcut iş kuralları aynı işlem içinde güncel kayıtları görür.
                LockWrites(baglanti, islemBlogu);
                var sonuc = uygula(Load(baglanti, islemBlogu), new Writer(baglanti, islemBlogu));
                islemBlogu.Commit();
                return sonuc;
            }
        }

        private static void LockWrites(NpgsqlConnection baglanti, NpgsqlTransaction islemBlogu)
        {
            using (var komut = new NpgsqlCommand("SELECT pg_advisory_xact_lock(@key)", baglanti, islemBlogu))
            {
                komut.Parameters.AddWithValue("key", WriteLock);
                komut.ExecuteNonQuery();
            }
        }

        private static RentalData Load(NpgsqlConnection baglanti, NpgsqlTransaction islemBlogu)
        {
            var veri = new RentalData();
            const string uyeler = @"SELECT id, ad_soyad, eposta, telefon, dogum_tarihi, ehliyet_tarihi,
                parola_tuzu, parola_ozeti, rol, askida, hatali_giris, kilit_bitis, sifirlama_ozeti, sifirlama_bitis, ofis_id FROM driveflow.uyeler";
            using (var komut = new NpgsqlCommand(uyeler, baglanti, islemBlogu))
            using (var satir = komut.ExecuteReader())
                while (satir.Read()) veri.Members.Add(ReadMember(satir));

            using (var komut = new NpgsqlCommand("SELECT id, ad, adres, telefon, saatler, aktif FROM driveflow.ofisler ORDER BY id", baglanti, islemBlogu))
            using (var satir = komut.ExecuteReader())
                while (satir.Read()) veri.Offices.Add(new Office
                {
                    Id = satir.GetInt64(0), Name = satir.GetString(1), Address = satir.GetString(2),
                    Phone = satir.GetString(3), Hours = satir.GetString(4), Active = satir.GetBoolean(5)
                });

            const string araclar = @"SELECT id, ad, plaka, sinif, vites, yakit, sube, koltuk, gunluk_ucret, gorsel, durum,
                aylik_1_2, aylik_3_4, aylik_5_6
                FROM driveflow.araclar ORDER BY (gorsel < 0), gorsel, ad, id";
            using (var komut = new NpgsqlCommand(araclar, baglanti, islemBlogu))
            using (var satir = komut.ExecuteReader())
                while (satir.Read()) veri.Vehicles.Add(new Vehicle
                {
                    Id = satir.GetGuid(0), Name = satir.GetString(1), Plate = satir.GetString(2), Category = satir.GetString(3),
                    Transmission = satir.GetString(4), Fuel = satir.GetString(5), Branch = satir.GetString(6),
                    Seats = satir.GetInt16(7), DailyRate = satir.GetDecimal(8), Photo = satir.GetInt16(9), Status = (FleetStatus)satir.GetInt16(10),
                    MonthlyRate1To2 = satir.IsDBNull(11) ? (decimal?)null : satir.GetDecimal(11),
                    MonthlyRate3To4 = satir.IsDBNull(12) ? (decimal?)null : satir.GetDecimal(12),
                    MonthlyRate5To6 = satir.IsDBNull(13) ? (decimal?)null : satir.GetDecimal(13)
                });

            const string kiralamalar = @"SELECT id, uye_id, arac_id, arac_adi, plaka, sube, alis_tarihi, iade_tarihi,
                gunluk_ucret, durum, teslim_zamani, iade_zamani, gecikme_ucreti, odeme_durumu, tahsilat, depozito, depozito_durumu,
                hafta_sonu_indirim_yuzdesi, eski_toplam_bedel, eski_gecikme_tarifesi, paket_ay, paket_aylik_ucret
                FROM driveflow.kiralamalar";
            using (var komut = new NpgsqlCommand(kiralamalar, baglanti, islemBlogu))
            using (var satir = komut.ExecuteReader())
                while (satir.Read()) veri.Rentals.Add(new Rental
                {
                    Id = satir.GetGuid(0), MemberId = satir.GetGuid(1), VehicleId = satir.GetGuid(2),
                    VehicleName = satir.GetString(3), Plate = satir.GetString(4), Branch = satir.GetString(5),
                    Start = satir.GetDateTime(6), End = satir.GetDateTime(7), DailyRate = satir.GetDecimal(8), Status = (RentalStatus)satir.GetInt16(9),
                    PickedUpAt = ReadTime(satir, 10), ReturnedAt = ReadTime(satir, 11),
                    LateFee = satir.GetDecimal(12), Payment = (PaymentStatus)satir.GetInt16(13), Collected = satir.GetDecimal(14),
                    Deposit = satir.GetDecimal(15), DepositState = (PaymentStatus)satir.GetInt16(16),
                    WeekendDiscountPercent = satir.GetInt16(17),
                    HistoricalTotal = satir.IsDBNull(18) ? (decimal?)null : satir.GetDecimal(18),
                    HistoricalLateDailyRate = satir.IsDBNull(19) ? (decimal?)null : satir.GetDecimal(19),
                    PackageMonths = satir.GetInt16(20), PackageMonthlyRate = satir.GetDecimal(21)
                });
            return veri;
        }

        private static Member ReadMember(NpgsqlDataReader satir)
        {
            return new Member
            {
                Id = satir.GetGuid(0), Name = satir.GetString(1), Email = satir.GetString(2), Phone = satir.GetString(3),
                BirthDate = satir.GetDateTime(4), LicenseDate = satir.GetDateTime(5), Salt = satir.GetString(6),
                PasswordHash = satir.GetString(7), Role = RoleFromText(satir.GetString(8)), Disabled = satir.GetBoolean(9),
                FailedLogins = satir.GetInt32(10), LockedUntil = ReadTime(satir, 11), ResetHash = satir.IsDBNull(12) ? null : satir.GetString(12),
                ResetUntil = ReadTime(satir, 13), OfficeId = satir.IsDBNull(14) ? (long?)null : satir.GetInt64(14)
            };
        }

        internal static string RoleText(MemberRole rol) => rol == MemberRole.Admin ? "yonetici" : rol == MemberRole.Staff ? "personel" : "musteri";

        private static MemberRole RoleFromText(string rol)
            => rol == "yonetici" ? MemberRole.Admin : rol == "personel" ? MemberRole.Staff : MemberRole.Customer;

        private static DateTime? ReadTime(NpgsqlDataReader satir, int sutun)
        {
            return satir.IsDBNull(sutun) ? (DateTime?)null : satir.GetDateTime(sutun).ToLocalTime();
        }

        internal sealed partial class Writer
        {
            private readonly NpgsqlConnection baglanti;
            private readonly NpgsqlTransaction islemBlogu;

            internal Writer(NpgsqlConnection baglanti, NpgsqlTransaction islemBlogu)
            {
                this.baglanti = baglanti;
                this.islemBlogu = islemBlogu;
            }

            /// <param name="ilkSema">Sürüm 1 örnek verisi: o şemada rol yerine "yonetici" bayrağı vardır; sürüm 11 onu role çevirir.</param>
            internal void InsertMember(Member uye, bool ilkSema = false)
            {
                string sql = ilkSema
                    ? @"INSERT INTO driveflow.uyeler (id, ad_soyad, eposta, eposta_anahtari, telefon,
                        dogum_tarihi, ehliyet_tarihi, parola_tuzu, parola_ozeti, yonetici, askida)
                        VALUES (@id, @ad, @eposta, @anahtar, @telefon, @dogum, @ehliyet, @tuz, @ozet, @yonetici, @askida)"
                    : @"INSERT INTO driveflow.uyeler (id, ad_soyad, eposta, eposta_anahtari, telefon,
                        dogum_tarihi, ehliyet_tarihi, parola_tuzu, parola_ozeti, rol, ofis_id, askida)
                        VALUES (@id, @ad, @eposta, @anahtar, @telefon, @dogum, @ehliyet, @tuz, @ozet, @rol, @ofis, @askida)";
                using (var komut = new NpgsqlCommand(sql, baglanti, islemBlogu))
                {
                    komut.Parameters.AddWithValue("id", uye.Id);
                    komut.Parameters.AddWithValue("ad", uye.Name);
                    komut.Parameters.AddWithValue("eposta", uye.Email);
                    komut.Parameters.AddWithValue("anahtar", uye.Email.Trim().ToUpperInvariant());
                    komut.Parameters.AddWithValue("telefon", uye.Phone ?? "");
                    komut.Parameters.AddWithValue("dogum", NpgsqlDbType.Date, uye.BirthDate.Date);
                    komut.Parameters.AddWithValue("ehliyet", NpgsqlDbType.Date, uye.LicenseDate.Date);
                    komut.Parameters.AddWithValue("tuz", uye.Salt);
                    komut.Parameters.AddWithValue("ozet", uye.PasswordHash);
                    if (ilkSema) komut.Parameters.AddWithValue("yonetici", uye.IsAdmin);
                    else
                    {
                        komut.Parameters.AddWithValue("rol", RoleText(uye.Role));
                        komut.Parameters.AddWithValue("ofis", NpgsqlDbType.Bigint, (object)uye.OfficeId ?? DBNull.Value);
                    }
                    komut.Parameters.AddWithValue("askida", uye.Disabled);
                    Execute(komut);
                }
            }

            internal void SetMemberDisabled(Guid kimlik, bool askida)
            {
                using (var komut = new NpgsqlCommand("UPDATE driveflow.uyeler SET askida=@askida WHERE id=@id", baglanti, islemBlogu))
                {
                    komut.Parameters.AddWithValue("id", kimlik);
                    komut.Parameters.AddWithValue("askida", askida);
                    Execute(komut);
                }
            }

            internal void SaveVehicle(Vehicle aracKaydi, bool ekle)
            {
                string sql = ekle
                    ? @"INSERT INTO driveflow.araclar (id, ad, plaka, sinif, vites, yakit, sube, koltuk, gunluk_ucret, gorsel, durum)
                        VALUES (@id, @ad, @plaka, @sinif, @vites, @yakit, @sube, @koltuk, @ucret, @gorsel, @durum)"
                    : @"UPDATE driveflow.araclar SET ad=@ad, plaka=@plaka, sinif=@sinif, vites=@vites, yakit=@yakit,
                        sube=@sube, koltuk=@koltuk, gunluk_ucret=@ucret, gorsel=@gorsel, durum=@durum WHERE id=@id";
                using (var komut = new NpgsqlCommand(sql, baglanti, islemBlogu))
                {
                    komut.Parameters.AddWithValue("id", aracKaydi.Id);
                    komut.Parameters.AddWithValue("ad", aracKaydi.Name);
                    komut.Parameters.AddWithValue("plaka", aracKaydi.Plate);
                    komut.Parameters.AddWithValue("sinif", aracKaydi.Category);
                    komut.Parameters.AddWithValue("vites", aracKaydi.Transmission);
                    komut.Parameters.AddWithValue("yakit", aracKaydi.Fuel);
                    komut.Parameters.AddWithValue("sube", aracKaydi.Branch);
                    komut.Parameters.AddWithValue("koltuk", (short)aracKaydi.Seats);
                    komut.Parameters.AddWithValue("ucret", aracKaydi.DailyRate);
                    komut.Parameters.AddWithValue("gorsel", (short)aracKaydi.Photo);
                    komut.Parameters.AddWithValue("durum", (short)aracKaydi.Status);
                    Execute(komut);
                }
            }

            internal void InsertRental(Rental kiralama)
            {
                bool paket = kiralama.PackageMonths > 0;
                string paketAlanlari = paket ? ", paket_ay, paket_aylik_ucret" : "";
                string paketDegerleri = paket ? ", @months, @monthly" : "";
                string sql = @"INSERT INTO driveflow.kiralamalar (id, uye_id, arac_id, arac_adi, plaka, sube,
                    alis_tarihi, iade_tarihi, gunluk_ucret, durum, teslim_zamani, iade_zamani" + paketAlanlari + @")
                    VALUES (@id, @uye, @arac, @ad, @plaka, @sube, @alis, @iade, @ucret, @durum, @teslim, @iade_zaman" + paketDegerleri + ")";
                using (var komut = new NpgsqlCommand(sql, baglanti, islemBlogu))
                {
                    komut.Parameters.AddWithValue("uye", kiralama.MemberId);
                    komut.Parameters.AddWithValue("arac", kiralama.VehicleId);
                    komut.Parameters.AddWithValue("ad", kiralama.VehicleName);
                    komut.Parameters.AddWithValue("plaka", kiralama.Plate);
                    komut.Parameters.AddWithValue("sube", kiralama.Branch);
                    komut.Parameters.AddWithValue("alis", NpgsqlDbType.Date, kiralama.Start.Date);
                    komut.Parameters.AddWithValue("iade", NpgsqlDbType.Date, kiralama.End.Date);
                    komut.Parameters.AddWithValue("ucret", kiralama.DailyRate);
                    if (paket)
                    {
                        komut.Parameters.Add(Status("months", kiralama.PackageMonths));
                        komut.Parameters.Add(Number("monthly", kiralama.PackageMonthlyRate));
                    }
                    AddRentalState(komut, kiralama);
                    Execute(komut);
                }
            }

            internal void UpdateRental(Rental kiralama)
            {
                using (var komut = new NpgsqlCommand(@"UPDATE driveflow.kiralamalar SET durum=@durum,
                    teslim_zamani=@teslim, iade_zamani=@iade_zaman WHERE id=@id", baglanti, islemBlogu))
                {
                    AddRentalState(komut, kiralama);
                    Execute(komut);
                }
            }

            private static void AddRentalState(NpgsqlCommand komut, Rental kiralama)
            {
                komut.Parameters.AddWithValue("id", kiralama.Id);
                komut.Parameters.AddWithValue("durum", (short)kiralama.Status);
                komut.Parameters.AddWithValue("teslim", NpgsqlDbType.TimestampTz, (object)kiralama.PickedUpAt?.ToUniversalTime() ?? DBNull.Value);
                komut.Parameters.AddWithValue("iade_zaman", NpgsqlDbType.TimestampTz, (object)kiralama.ReturnedAt?.ToUniversalTime() ?? DBNull.Value);
            }

            private static void Execute(NpgsqlCommand komut)
            {
                try
                {
                    if (komut.ExecuteNonQuery() != 1)
                        throw new InvalidOperationException("Kayıt değişmiş olabilir. Ekranı yeniden açıp tekrar deneyin.");
                }
                catch (PostgresException hata) when (hata.ConstraintName == "kiralama_tarih_cakismasi")
                { throw new InvalidOperationException("Araç seçilen tarihlerde müsait değil."); }
                catch (PostgresException hata) when (hata.ConstraintName == "kiralamalar_aktif_arac_tekil")
                { throw new InvalidOperationException("Araç önceki kiralamadan henüz dönmedi."); }
                catch (PostgresException hata) when (hata.ConstraintName == "araclar_plaka_tekil")
                { throw new InvalidOperationException("Bu plakaya sahip bir araç zaten kayıtlı."); }
                catch (PostgresException hata) when (hata.ConstraintName == "uyeler_eposta_anahtari_key")
                { throw new InvalidOperationException("Bu e-posta adresi zaten kayıtlı."); }
                catch (PostgresException hata) when (hata.ConstraintName == "uyeler_ofis_personeli_tekil")
                { throw new InvalidOperationException("Bu ofisin zaten bir personel hesabı var."); }
            }
        }
    }
}
