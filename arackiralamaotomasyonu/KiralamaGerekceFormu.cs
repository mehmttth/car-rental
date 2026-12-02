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

        public KiralamaGerekceFormu() { InitializeComponent(); }

        internal KiralamaGerekceFormu(RentalStore depo, Guid islemYapan, Rental kiralama, RentalStatus durum, WorkspacePages sayfalar) : this()
        {
            this.depo = depo;
            this.islemYapan = islemYapan;
            this.durum = durum;
            this.sayfalar = sayfalar;
            kimlik = kiralama.Id;
            baslik.Text = durum == RentalStatus.Approved ? "Talebi onayla"
                : durum == RentalStatus.Rejected ? "Talebi reddet" : "Kiralama kaydını iptal et";
            aciklama.Text = kiralama.Code + " · " + kiralama.VehicleName;
        }

        private void kaydetButton_Click(object gonderen, EventArgs e) => FormTools.Run(this, () =>
        {
            depo.ChangeRental(islemYapan, kimlik, durum, gerekce.Text);
            sayfalar.Back();
        });
        private void geriButton_Click(object gonderen, EventArgs e) => sayfalar.Back();
    }
}
