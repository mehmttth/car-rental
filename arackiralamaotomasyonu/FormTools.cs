using System;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Threading.Tasks;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;
using Npgsql;

namespace arackiralamaotomasyonu
{
    internal static class FormTools
    {
        internal static readonly CultureInfo Turkish = CultureInfo.GetCultureInfo("tr-TR");
        internal static bool Matches(string sorgu, params string[] degerler)
        {
            sorgu = sorgu.Trim();
            if (sorgu.Length == 0) return true;
            foreach (string value in degerler)
                if (value != null && (Turkish.CompareInfo.IndexOf(value, sorgu, CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) >= 0 ||
                    value.IndexOf(sorgu, StringComparison.OrdinalIgnoreCase) >= 0)) return true;
            return false;
        }
        internal static string Money(decimal tutarDegeri) => "₺" + tutarDegeri.ToString("#,0.##", Turkish);
        internal static string Date(DateTime value) => value.ToString("dd MMM yyyy", Turkish);
        internal static string DateAndTime(DateTime? value) => value?.ToString("dd.MM.yyyy HH:mm", Turkish) ?? "—";

        internal static void Run(Form sahip, Action eylem)
        {
            try { eylem(); }
            catch (InvalidOperationException hata) when (hata.InnerException == null)
            {
                Inform(sahip, hata.Message);
            }
            catch (NpgsqlException)
            {
                MessageBox.Show(sahip, "PostgreSQL işlemi tamamlanamadı. Sunucunun çalıştığını kontrol edip yeniden deneyin.",
                    "DriveFlow", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception hata) when (hata is IOException || hata is UnauthorizedAccessException || hata is InvalidOperationException ||
                hata is System.Drawing.Printing.InvalidPrinterException || hata is System.ComponentModel.Win32Exception)
            {
                MessageBox.Show(sahip, "Veriler okunamadı veya kaydedilemedi.\n" + hata.Message, "DriveFlow",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Parola doğrulama gibi uzun süren işi arka planda çalıştırır; bu sırada pencere donmaz.
        /// Düğmede bekleme metni görünür, verilen denetimler kilitlenir. Sonuç ve hatalar arayüz iş parçacığında ele alınır.
        /// </summary>
        internal static async void RunInBackground<T>(Form sahip, Func<T> arkaPlanIsi, Action<T> bitince,
            Control dugme, string beklemeMetni, params Control[] kilitlenecekler)
        {
            var denetimler = new[] { dugme }.Concat(kilitlenecekler).ToArray();
            var eskiDurumlar = denetimler.Select(denetim => denetim.Enabled).ToArray();
            string eskiMetin = dugme.Text;
            foreach (var denetim in denetimler) denetim.Enabled = false;
            dugme.Text = beklemeMetni;
            sahip.UseWaitCursor = true;
            // Hata, arka plan işinin içinde yakalanıp taşınır. Task'a kaçarsa Visual Studio onu "işlenmemiş" sayar
            // ve mesaj kutusu açılmadan programı durdurur.
            ExceptionDispatchInfo yakalanan = null;
            T sonuc = await Task.Run(() =>
            {
                try { return arkaPlanIsi(); }
                catch (Exception hata)
                {
                    yakalanan = ExceptionDispatchInfo.Capture(hata);
                    return default(T);
                }
            });
            if (sahip.IsDisposed) return;
            sahip.UseWaitCursor = false;
            dugme.Text = eskiMetin;
            for (int i = 0; i < denetimler.Length; i++)
                if (!denetimler[i].IsDisposed) denetimler[i].Enabled = eskiDurumlar[i];
            Run(sahip, () =>
            {
                yakalanan?.Throw();
                bitince(sonuc);
            });
        }

        internal static void Inform(Form sahip, string mesaj)
        {
            MessageBox.Show(sahip, mesaj, "DriveFlow", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        internal static bool Confirm(Form sahip, string mesaj)
        {
            return MessageBox.Show(sahip, mesaj, "DriveFlow", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2) == DialogResult.Yes;
        }

        internal static T Selected<T>(DataGridView tablo) where T : class
        {
            return tablo.SelectedRows.Count == 0 ? null : tablo.SelectedRows[0].Tag as T;
        }

        internal static void AddRow(DataGridView tablo, object kayit, params object[] hucreler)
        {
            tablo.Rows[tablo.Rows.Add(hucreler)].Tag = kayit;
        }

        internal static string RentalLabel(RentalStatus durum)
        {
            switch (durum)
            {
                case RentalStatus.Pending: return "Onay bekliyor";
                case RentalStatus.Approved: return "Onaylandı";
                case RentalStatus.Active: return "Araç teslim edildi";
                case RentalStatus.Returned: return "İade alındı";
                case RentalStatus.Cancelled: return "İptal edildi";
                default: return "Reddedildi";
            }
        }

        internal static string FleetLabel(FleetStatus durum)
        {
            switch (durum)
            {
                case FleetStatus.Available: return "Kiralamaya açık";
                case FleetStatus.Maintenance: return "Bakımda";
                default: return "Arşivde";
            }
        }

        internal static string VehicleSpec(Vehicle aracKaydi)
        {
            return aracKaydi.Category + " · " + aracKaydi.Transmission + " · " + aracKaydi.Fuel + " · " + aracKaydi.Seats + " koltuk";
        }

        internal static Image VehicleImage(int sira)
        {
            if (sira < 0 || sira >= RentalStore.PhotoNames.Length) return null;
            return Properties.Resources.ResourceManager.GetObject("Thumb" + sira, Properties.Resources.Culture) as Image;
        }
    }
}
