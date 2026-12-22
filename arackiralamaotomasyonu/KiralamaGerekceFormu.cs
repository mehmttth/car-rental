using System;
using System.Windows.Forms;

namespace arackiralamaotomasyonu
{
    public partial class KiralamaGerekceFormu : Form
    {
        private readonly RentalStore depo;
        private readonly Guid islemYapan, kimlik;
        private readonly RentalStatus durum;
        private readonly WorkspacePages sayfalar;
        internal event Action Onaylandi;

        public KiralamaGerekceFormu() { InitializeComponent(); }

        internal KiralamaGerekceFormu(RentalStore depo, Guid islemYapan, Rental kiralama, RentalStatus durum, WorkspacePages sayfalar) : this()
        {
            this.depo = depo;
            this.islemYapan = islemYapan;
            this.durum = durum;
            this.sayfalar = sayfalar;
            kimlik = kiralama.Id;
            baslik.Text = durum == RentalStatus.Approved ? "Kiralama talebini onayla" :
                durum == RentalStatus.Rejected ? "Talebi reddet" : "Kiralama kaydını iptal et";
            if (durum == RentalStatus.Approved)
            {
                gerekceEtiket.Text = "Onay gerekçesi";
                kaydetButton.Text = "Talebi onayla";
            }
            aciklama.Text = kiralama.Code + " · " + kiralama.VehicleName;
        }

        private void kaydetButton_Click(object gonderen, EventArgs e) => FormTools.Run(this, () =>
        {
            depo.ChangeRental(islemYapan, kimlik, durum, gerekce.Text);
            if (durum == RentalStatus.Approved) Onaylandi?.Invoke();
            sayfalar.Back();
        });
        private void geriButton_Click(object gonderen, EventArgs e) => sayfalar.Back();
    }
}
