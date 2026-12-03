using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Npgsql;

namespace arackiralamaotomasyonu
{
    /// <summary>
    /// Bağlantı ayarı yoksa bilgisayardaki PostgreSQL kurulumunu kullanarak uygulamaya özel
    /// yerel bir veritabanı kümesi oluşturur (127.0.0.1:55432, veritabanı driveflow).
    /// Database\kurulum.ps1 betiği de aynı işi yapar.
    /// </summary>
    internal static class YerelPostgresKurulumu
    {
        private const int Port = 55432;

        internal static bool Calistir(string klasor)
        {
            string bin = PostgresBulKlasoru();
            if (bin == null) return false;

            string veriKlasoru = Path.Combine(klasor, "pgdata");
            string pgCtl = Path.Combine(bin, "pg_ctl.exe");
            string gunluk = Path.Combine(klasor, "postgresql.log");
            string parolaDosyasi = Path.Combine(klasor, "ilk-parola.tmp");
            Directory.CreateDirectory(klasor);
            // Bağlantı dosyası yazılmadan kesilen bir kurulum (ör. uygulama kurulum sırasında kapatıldı) hiç veri içermez:
            // kalıntılar temizlenip kurulum baştan yapılır.
            if (Directory.Exists(veriKlasoru)) YarimKurulumuTemizle(pgCtl, veriKlasoru, parolaDosyasi);

            string yoneticiParola = RastgeleParola();
            string uygulamaParola = RastgeleParola();
            File.WriteAllText(parolaDosyasi, yoneticiParola);
            try
            {
                Calistir(Path.Combine(bin, "initdb.exe"), "-D \"" + veriKlasoru + "\" -U postgres -E UTF8 --no-locale " +
                    "--auth=scram-sha-256 --pwfile=\"" + parolaDosyasi + "\"", 120000, "initdb");
            }
            finally { File.Delete(parolaDosyasi); }

            Calistir(pgCtl, "-D \"" + veriKlasoru + "\" -l \"" + gunluk + "\" -o \"-h 127.0.0.1 -p " + Port + "\" -w -t 30 start",
                40000, "PostgreSQL başlatma");

            string yoneticiBaglantisi = "Host=127.0.0.1;Port=" + Port + ";Database=postgres;Username=postgres;Password=" + yoneticiParola;
            using (var baglanti = new NpgsqlConnection(yoneticiBaglantisi))
            {
                baglanti.Open();
                foreach (string sql in new[]
                {
                    "CREATE ROLE driveflow_app LOGIN PASSWORD '" + uygulamaParola + "'",
                    "CREATE DATABASE driveflow OWNER driveflow_app ENCODING 'UTF8'"
                })
                    using (var komut = new NpgsqlCommand(sql, baglanti)) komut.ExecuteNonQuery();
            }

            string uygulamaBaglantisi = "Host=127.0.0.1;Port=" + Port + ";Database=driveflow;Username=driveflow_app;Password=" + uygulamaParola;
            File.WriteAllText(Path.Combine(klasor, "postgresql-admin.dpapi"), Koru(yoneticiParola));
            File.WriteAllLines(Path.Combine(klasor, "postgresql-server.txt"), new[] { pgCtl, veriKlasoru });
            File.WriteAllText(Path.Combine(klasor, "postgresql.dpapi"), Koru(uygulamaBaglantisi));
            return true;
        }

        private static void YarimKurulumuTemizle(string pgCtl, string veriKlasoru, string parolaDosyasi)
        {
            if (File.Exists(Path.Combine(veriKlasoru, "postmaster.pid")))
            {
                try { Calistir(pgCtl, "-D \"" + veriKlasoru + "\" stop -m fast -w -t 20", 25000, "PostgreSQL durdurma"); }
                catch (InvalidOperationException) { /* sunucu zaten kapalı olabilir */ }
            }
            if (File.Exists(parolaDosyasi)) File.Delete(parolaDosyasi);
            Directory.Delete(veriKlasoru, true);
        }

        private static string PostgresBulKlasoru()
        {
            // 32 bit çalışan süreçte ProgramFiles "Program Files (x86)" döner; 64 bit klasör ProgramW6432'dedir.
            var kokler = new[]
            {
                Environment.GetEnvironmentVariable("ProgramW6432"),
                Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
                Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86)
            }.Where(k => !string.IsNullOrEmpty(k)).Select(k => Path.Combine(k, "PostgreSQL")).Where(Directory.Exists).Distinct();
            return kokler.SelectMany(Directory.GetDirectories)
                .Select(d => Path.Combine(d, "bin"))
                .Where(b => File.Exists(Path.Combine(b, "pg_ctl.exe")) && File.Exists(Path.Combine(b, "initdb.exe")))
                .OrderByDescending(b => int.TryParse(new string(Path.GetFileName(Path.GetDirectoryName(b)).Where(char.IsDigit).ToArray()), out int s) ? s : 0)
                .FirstOrDefault();
        }

        private static void Calistir(string dosya, string argumanlar, int beklemeMs, string ad)
        {
            // Çıktı yönlendirilmez: arka planda kalan postgres süreci boruyu açık tutup beklemeyi kilitlemesin.
            using (var surec = Process.Start(new ProcessStartInfo(dosya, argumanlar) { UseShellExecute = false, CreateNoWindow = true }))
            {
                if (surec == null || !surec.WaitForExit(beklemeMs) || surec.ExitCode != 0)
                    throw new InvalidOperationException(ad + " adımı başarısız oldu.");
            }
        }

        private static string RastgeleParola()
        {
            const string harfler = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnpqrstuvwxyz23456789";
            var baytlar = new byte[32];
            using (var uretec = RandomNumberGenerator.Create()) uretec.GetBytes(baytlar);
            return new string(baytlar.Select(b => harfler[b % harfler.Length]).ToArray());
        }

        private static string Koru(string metin)
        {
            return Convert.ToBase64String(ProtectedData.Protect(Encoding.UTF8.GetBytes(metin), null, DataProtectionScope.CurrentUser));
        }
    }
}
