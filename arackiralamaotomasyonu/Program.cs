using System;
using System.Windows.Forms;
using Npgsql;

namespace arackiralamaotomasyonu
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            RentalStore depo;
            bool ilkKurulum = string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("DRIVEFLOW_PG_CONNECTION")) &&
                !System.IO.File.Exists(System.IO.Path.Combine(PostgresDatabase.LocalSettingsFolder, "postgresql.dpapi"));
            // Açılış ekranı kendi iş parçacığında çalışır; veritabanı açılırken animasyonu donmaz.
            var acilis = AcilisEkrani.Baslat(ilkKurulum);
            try
            {
                depo = RentalStore.OpenConfigured();
            }
            catch (Exception hata) when (hata is NpgsqlException || hata is InvalidOperationException || hata is ArgumentException ||
                hata is FormatException || hata is System.IO.IOException || hata is UnauthorizedAccessException ||
                hata is System.Security.Cryptography.CryptographicException || hata is System.ComponentModel.Win32Exception)
            {
                acilis?.Kapat();
                string detay = hata is PostgresException pgHata ? "PostgreSQL hata kodu: " + pgHata.SqlState :
                    hata is NpgsqlException ? "Sunucu adresini, kullanıcıyı ve sunucunun çalıştığını kontrol edin." : hata.Message;
                MessageBox.Show("DriveFlow PostgreSQL veritabanını açamadı.\n" + detay,
                    "DriveFlow | Veritabanı", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            acilis?.DurumYaz("Arayüz hazırlanıyor…");
            var anaPencere = new Form1(depo);
            // Açılış ekranı "Hazır" yazıp kaybolunca ana pencere öne alınır.
            anaPencere.Shown += (gonderen, e) =>
                acilis?.Kapat(() => anaPencere.BeginInvoke((Action)(() => anaPencere.Activate())));
            Application.Run(anaPencere);
        }
    }
}
