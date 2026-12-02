using System;
using System.Windows.Forms;

namespace arackiralamaotomasyonu
{
    public partial class ParolaSifirlamaFormu : Form
    {
        private readonly RentalStore depo;
        private readonly Action geri;

        public ParolaSifirlamaFormu() { InitializeComponent(); }

        internal ParolaSifirlamaFormu(RentalStore depo, string epostaAdresi, Action geri) : this()
        {
            this.depo = depo;
            this.geri = geri;
            eposta.Text = epostaAdresi;
        }

        private void kaydetButton_Click(object gonderen, EventArgs e) => FormTools.Run(this, () =>
        {
            if (yeni.Text != tekrar.Text) throw new InvalidOperationException("Yeni parolalar eşleşmiyor.");
            depo.ResetPassword(eposta.Text, kod.Text, yeni.Text);
            FormTools.Inform(this, "Parola sıfırlandı. Yeni parolanızla giriş yapabilirsiniz.");
            geri();
        });
        private void geriButton_Click(object gonderen, EventArgs e) => geri();
    }
}
