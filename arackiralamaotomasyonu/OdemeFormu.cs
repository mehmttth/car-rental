using System;
using System.Windows.Forms;

namespace arackiralamaotomasyonu
{
    public partial class OdemeFormu : Form
    {
        private readonly RentalStore depo;
        private readonly Guid islemYapan, kimlik;
        private readonly WorkspacePages sayfalar;

        public OdemeFormu() { InitializeComponent(); }

        internal OdemeFormu(RentalStore depo, Guid islemYapan, Rental kiralama, WorkspacePages sayfalar) : this()
        {
            this.depo = depo;
            this.islemYapan = islemYapan;
            this.sayfalar = sayfalar;
            kimlik = kiralama.Id;
            odeme.Items.AddRange(new object[] { "Bekliyor", "Ödendi", "İade edildi" });
            depozito.Items.AddRange(new object[] { "Bekliyor", "Alındı", "İade edildi" });
            odeme.SelectedIndex = (int)kiralama.Payment;
            depozito.SelectedIndex = (int)kiralama.DepositState;
            var beklenenTutar = kiralama.Total + RentalStore.EstimatedLateFee(kiralama);
            odenen.Maximum = RentalStore.PaymentLimit(kiralama);
            odenen.Value = kiralama.Collected == 0 ? Math.Min(beklenenTutar, odenen.Maximum) : kiralama.Collected;
            depozitoTutar.Value = kiralama.Deposit;
            tutar.Text = kiralama.Code + " · Beklenen tutar " + FormTools.Money(beklenenTutar);
        }

        private void kaydetButton_Click(object gonderen, EventArgs e) => FormTools.Run(this, () =>
        {
            depo.SavePayment(islemYapan, kimlik, (PaymentStatus)odeme.SelectedIndex, odenen.Value,
                (PaymentStatus)depozito.SelectedIndex, depozitoTutar.Value, notlar.Text);
            sayfalar.Back();
        });
        private void geriButton_Click(object gonderen, EventArgs e) => sayfalar.Back();
    }
}
