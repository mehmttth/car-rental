using System;
using System.Windows.Forms;

namespace arackiralamaotomasyonu
{
    public partial class KiralamaTarihFormu : Form
    {
        private readonly RentalStore depo;
        private readonly Guid islemYapan;
        private readonly Rental kiralama;
        private readonly WorkspacePages sayfalar;

        public KiralamaTarihFormu() { InitializeComponent(); }

        internal KiralamaTarihFormu(RentalStore depo, Guid islemYapan, Rental kiralama, WorkspacePages sayfalar) : this()
        {
            this.depo = depo;
            this.islemYapan = islemYapan;
            this.kiralama = kiralama;
            this.sayfalar = sayfalar;
            bool aktif = kiralama.Status == RentalStatus.Active;
            baslik.Text = aktif ? "Kiralama süresini uzat" : "Kiralama tarihlerini değiştir";
            if (kiralama.Status == RentalStatus.Approved) aciklama.Text = "Yeni tarihler kayıt sonrası yönetici onayına döner.";
            alis.Value = aktif || kiralama.Start >= DateTime.Today ? kiralama.Start : DateTime.Today;
            alis.MinDate = aktif ? kiralama.Start : DateTime.Today;
            alis.Enabled = !aktif;
            if (kiralama.PackageMonths > 0)
            {
                SetupPackageDates(aktif);
                return;
            }
            DateTime enErkenBitis = aktif ? Later(kiralama.End.AddDays(1), DateTime.Today.AddDays(1)) : alis.Value.Date.AddDays(1);
            iade.Value = Later(kiralama.End, enErkenBitis);
            iade.MinDate = enErkenBitis;
            alis.ValueChanged += (gonderen, e) => { iade.MinDate = alis.Value.Date.AddDays(1); UpdateTotal(); };
            iade.ValueChanged += (gonderen, e) => UpdateTotal();
            UpdateTotal();
        }

        private void SetupPackageDates(bool aktif)
        {
            if (!aktif)
            {
                iade.Enabled = false;
                alis.ValueChanged += (gonderen, e) => UpdatePackageEnd();
                UpdatePackageEnd();
                return;
            }

            var bitisSecimi = new ComboBox
            {
                Bounds = iade.Bounds, DropDownStyle = ComboBoxStyle.DropDownList,
                TabIndex = iade.TabIndex, AccessibleName = "Yeni paket bitişi"
            };
            iade.Visible = false;
            iadeEtiket.Text = "Yeni paket bitişi";
            Controls.Add(bitisSecimi);
            for (int ay = kiralama.PackageMonths + 1; ay <= Rental.MaxPackageMonths; ay++)
            {
                var bitis = kiralama.Start.Date.AddMonths(ay);
                if (bitis > DateTime.Today) bitisSecimi.Items.Add(bitis);
            }
            bitisSecimi.Format += (gonderen, e) =>
            {
                var bitis = (DateTime)e.ListItem;
                e.Value = Rental.PackageTerm(kiralama.Start, bitis) + " ay · " + FormTools.Date(bitis);
            };
            bitisSecimi.FormattingEnabled = true;
            if (bitisSecimi.Items.Count == 0)
            {
                bitisSecimi.Enabled = kaydetButton.Enabled = false;
                tutar.Text = "Bu paket 6 takvim ayına kadar uzatılabilir.";
                return;
            }
            bitisSecimi.SelectedIndexChanged += (gonderen, e) =>
            {
                iade.Value = (DateTime)bitisSecimi.SelectedItem;
                UpdateTotal();
            };
            bitisSecimi.SelectedIndex = 0;
        }

        private void UpdatePackageEnd()
        {
            iade.Value = alis.Value.Date.AddMonths(kiralama.PackageMonths);
            UpdateTotal();
        }

        private static DateTime Later(DateTime ilk, DateTime ikinci) => ilk > ikinci ? ilk : ikinci;
        private void UpdateTotal()
        {
            int gunler = (iade.Value.Date - alis.Value.Date).Days;
            short ay = kiralama.PackageMonths > 0 ? Rental.PackageTerm(alis.Value, iade.Value) : (short)0;
            string sure = ay > 0 ? ay + " ay" : gunler + " gün";
            tutar.Text = sure + " · Yeni kiralama bedeli " + FormTools.Money(kiralama.PriceFor(alis.Value, iade.Value));
            kaydetButton.Enabled = kiralama.PackageMonths > 0 ? ay > 0 : gunler >= 1 && gunler <= 60;
        }

        private void kaydetButton_Click(object gonderen, EventArgs e) => FormTools.Run(this, () =>
        {
            depo.ChangeDates(islemYapan, kiralama.Id, alis.Value, iade.Value, gerekce.Text);
            sayfalar.Back();
        });
        private void geriButton_Click(object gonderen, EventArgs e) => sayfalar.Back();
    }
}
