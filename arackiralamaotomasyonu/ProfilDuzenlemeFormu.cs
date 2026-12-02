using System;
using System.Windows.Forms;

namespace arackiralamaotomasyonu
{
    public partial class ProfilDuzenlemeFormu : Form
    {
        private readonly RentalStore depo;
        private readonly Guid islemYapan;
        private readonly WorkspacePages sayfalar;

        public ProfilDuzenlemeFormu() { InitializeComponent(); }

        internal ProfilDuzenlemeFormu(RentalStore depo, Guid islemYapan, string telefonNo, WorkspacePages sayfalar) : this()
        {
            this.depo = depo;
            this.islemYapan = islemYapan;
            this.sayfalar = sayfalar;
            telefon.Text = telefonNo;
        }

        private void kaydetButton_Click(object gonderen, EventArgs e) => FormTools.Run(this, () =>
        {
            depo.UpdateProfile(islemYapan, telefon.Text);
            sayfalar.Back();
        });
        private void geriButton_Click(object gonderen, EventArgs e) => sayfalar.Back();
    }
}
