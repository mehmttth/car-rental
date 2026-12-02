using System;
using System.Windows.Forms;

namespace arackiralamaotomasyonu
{
    public partial class ParolaDegistirmeFormu : Form
    {
        private readonly RentalStore depo;
        private readonly Guid islemYapan;
        private readonly WorkspacePages sayfalar;

        public ParolaDegistirmeFormu() { InitializeComponent(); }

        internal ParolaDegistirmeFormu(RentalStore depo, Guid islemYapan, WorkspacePages sayfalar) : this()
        {
            this.depo = depo;
            this.islemYapan = islemYapan;
            this.sayfalar = sayfalar;
        }

        private void kaydetButton_Click(object gonderen, EventArgs e) => FormTools.Run(this, () =>
        {
            if (yeni.Text != tekrar.Text) throw new InvalidOperationException("Yeni parolalar eşleşmiyor.");
            depo.ChangePassword(islemYapan, eski.Text, yeni.Text);
            FormTools.Inform(this, "Parolanız değiştirildi.");
            sayfalar.Back();
        });
        private void geriButton_Click(object gonderen, EventArgs e) => sayfalar.Back();
    }
}
