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
            DateTime enErkenBitis = aktif ? Later(kiralama.End.AddDays(1), DateTime.Today.AddDays(1)) : alis.Value.Date.AddDays(1);
            iade.Value = Later(kiralama.End, enErkenBitis);
            iade.MinDate = enErkenBitis;
            alis.ValueChanged += (gonderen, e) => { iade.MinDate = alis.Value.Date.AddDays(1); UpdateTotal(); };
            iade.ValueChanged += (gonderen, e) => UpdateTotal();
            UpdateTotal();
        }

        private static DateTime Later(DateTime ilk, DateTime ikinci) => ilk > ikinci ? ilk : ikinci;
        private void UpdateTotal()
        {
            int gunler = (iade.Value.Date - alis.Value.Date).Days;
            tutar.Text = gunler + " gün · Yeni kiralama bedeli " + FormTools.Money(gunler * kiralama.DailyRate);
            kaydetButton.Enabled = gunler >= 1 && gunler <= 60;
        }

        private void kaydetButton_Click(object gonderen, EventArgs e) => FormTools.Run(this, () =>
        {
            depo.ChangeDates(islemYapan, kiralama.Id, alis.Value, iade.Value, gerekce.Text);
            sayfalar.Back();
        });
        private void geriButton_Click(object gonderen, EventArgs e) => sayfalar.Back();
    }
}
