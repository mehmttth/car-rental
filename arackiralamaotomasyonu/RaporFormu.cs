using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace arackiralamaotomasyonu
{
    public partial class RaporFormu : Form
    {
        private readonly RentalStore depo;
        private readonly Guid islemYapan;
        private readonly WorkspacePages sayfalar;
        private readonly Dictionary<Guid, string> uyeAdlari = new Dictionary<Guid, string>();
        private List<Rental> sonuclar = new List<Rental>();
        private Guid[] aracKimlikleri = Array.Empty<Guid>();

        public RaporFormu() { InitializeComponent(); }

        internal RaporFormu(RentalStore depo, Guid islemYapan, WorkspacePages sayfalar) : this()
        {
            this.depo = depo;
            this.islemYapan = islemYapan;
            this.sayfalar = sayfalar;
            baslangic.Value = DateTime.Today.AddDays(-30);
            bitis.Value = DateTime.Today.AddDays(30);
            csvButton.Enabled = false;
        }

        internal void RefreshPage()
        {
            FormTools.Run(this, () =>
            {
                if (bitis.Value.Date < baslangic.Value.Date) throw new InvalidOperationException("Raporun son tarihi başlangıçtan önce olamaz.");
                var veri = depo.View(islemYapan);
                var subeAdi = sube.SelectedIndex > 0 ? sube.Text : null;
                Guid? aracKaydi = arac.SelectedIndex > 0 ? aracKimlikleri[arac.SelectedIndex - 1] : (Guid?)null;
                sube.Items.Clear();
                sube.Items.Add("Tüm şubeler");
                sube.Items.AddRange(veri.Offices.Where(o => o.Active).Select(o => o.Name).Concat(veri.Rentals.Select(r => r.Branch))
                    .Distinct().OrderBy(ad => ad, StringComparer.Create(FormTools.Turkish, true)).ToArray());
                sube.SelectedIndex = Math.Max(0, sube.Items.IndexOf(subeAdi ?? "Tüm şubeler"));
                var secenekler = veri.Vehicles.OrderBy(v => v.Name).ThenBy(v => v.Plate).ToList();
                aracKimlikleri = secenekler.Select(v => v.Id).ToArray();
                arac.Items.Clear();
                arac.Items.Add("Tüm araçlar");
                arac.Items.AddRange(secenekler.Select(v => v.Name + " · " + v.Plate).ToArray());
                int aracSirasi = aracKaydi.HasValue ? Array.IndexOf(aracKimlikleri, aracKaydi.Value) : -1;
                arac.SelectedIndex = aracSirasi + 1;
                if (aracSirasi < 0) aracKaydi = null;
                uyeAdlari.Clear();
                foreach (var uye in veri.Members) uyeAdlari.Add(uye.Id, uye.Name);
                sonuclar = veri.Rentals.Where(r => r.Start >= baslangic.Value.Date && r.Start <= bitis.Value.Date &&
                    (subeAdi == null || r.Branch == subeAdi) && (!aracKaydi.HasValue || r.VehicleId == aracKaydi)).OrderByDescending(r => r.Start).ToList();
                rapor.Rows.Clear();
                foreach (var r in sonuclar)
                    FormTools.AddRow(rapor, r, r.Code, MemberName(r), r.VehicleName, r.Plate, r.Branch,
                        FormTools.Date(r.Start), FormTools.Date(r.End), FormTools.RentalLabel(r.Status),
                        FormTools.Money(Expected(r)), FormTools.Money(Net(r)));
                ozet.Text = sonuclar.Count + " kayıt   ·   Planlanan bedel " + FormTools.Money(sonuclar.Where(IsBillable).Sum(Expected)) +
                    "   ·   Net tahsilat " + FormTools.Money(sonuclar.Sum(Net));
                csvButton.Enabled = sonuclar.Count > 0;
            });
        }

        private static bool IsBillable(Rental r) => r.Status != RentalStatus.Cancelled && r.Status != RentalStatus.Rejected;
        private static decimal Expected(Rental r) => r.Total + RentalStore.EstimatedLateFee(r);
        private static decimal Net(Rental r) => r.Payment == PaymentStatus.Paid ? r.Collected : 0;
        private string MemberName(Rental r) => uyeAdlari.TryGetValue(r.MemberId, out var ad) ? ad : "—";

        private IEnumerable<string[]> CsvRows()
        {
            yield return new[] { "Kod", "Üye", "Araç", "Plaka", "Şube", "Alış", "İade", "Durum", "Bedel (TL)",
                "Gecikme (TL)", "Ödeme", "Net tahsilat (TL)", "Depozito (TL)", "Depozito durumu", "Paket (ay)", "Aylık tarife (TL)" };
            foreach (var r in sonuclar)
                yield return new[] { r.Code, MemberName(r), r.VehicleName, r.Plate, r.Branch,
                    r.Start.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), r.End.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                    FormTools.RentalLabel(r.Status), r.Total.ToString("0.00", FormTools.Turkish),
                    RentalStore.EstimatedLateFee(r).ToString("0.00", FormTools.Turkish), RentalStore.PaymentLabel(r.Payment),
                    Net(r).ToString("0.00", FormTools.Turkish), r.Deposit.ToString("0.00", FormTools.Turkish),
                    RentalStore.PaymentLabel(r.DepositState, true),
                    r.PackageMonths > 0 ? r.PackageMonths.ToString(CultureInfo.InvariantCulture) : "",
                    r.PackageMonths > 0 ? r.PackageMonthlyRate.ToString("0.00", FormTools.Turkish) : "" };
        }

        private void listeleButton_Click(object gonderen, EventArgs e)
        {
            csvButton.Enabled = false;
            RefreshPage();
        }
        private void csvButton_Click(object gonderen, EventArgs e) => FormTools.Run(this, () => RentalDocuments.SaveCsv(this, "DriveFlow-rapor.csv", CsvRows()));
        private void geriButton_Click(object gonderen, EventArgs e) => sayfalar.Back();
    }
}
