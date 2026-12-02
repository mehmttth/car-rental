using System;
using System.Windows.Forms;

namespace arackiralamaotomasyonu
{
    public partial class KayitFormu : Form
    {
        private readonly RentalStore depo;
        private readonly Action<Member> kayitOlunca;
        private readonly Action geriDonunce;

        public KayitFormu()
        {
            InitializeComponent();
        }

        internal KayitFormu(RentalStore depo, Action<Member> kayitOlunca, Action geriDonunce) : this()
        {
            this.depo = depo;
            this.kayitOlunca = kayitOlunca;
            this.geriDonunce = geriDonunce;
            Tema.GirdiOdagi(adKutu, adText);
            Tema.GirdiOdagi(epostaKutu, epostaText);
            Tema.GirdiOdagi(telefonKutu, telefonText);
            Tema.GirdiOdagi(parolaKutu, parolaText);
            Tema.GirdiOdagi(tekrarKutu, tekrarText);
            dogumTarih.MaxDate = ehliyetTarih.MaxDate = DateTime.Today;
            dogumTarih.Value = DateTime.Today.AddYears(-25);
            ehliyetTarih.Value = DateTime.Today.AddYears(-5);
        }

        private void kayitButton_Click(object gonderen, EventArgs e)
        {
            FormTools.Run(this, () =>
            {
                if (parolaText.Text != tekrarText.Text) throw new InvalidOperationException("Parolalar eşleşmiyor.");
                var uye = depo.Register(adText.Text, epostaText.Text, telefonText.Text,
                    dogumTarih.Value, ehliyetTarih.Value, parolaText.Text);
                kayitOlunca(uye);
            });
        }

        private void geriButton_Click(object gonderen, EventArgs e) => geriDonunce();
    }
}
