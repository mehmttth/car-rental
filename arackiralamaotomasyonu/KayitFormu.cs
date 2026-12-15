using System;
using System.Drawing;
using System.Windows.Forms;

namespace arackiralamaotomasyonu
{
    public partial class KayitFormu : Form
    {
        private readonly RentalStore depo;
        private readonly Action<Member> kayitOlunca;
        private readonly Action geriDonunce;
        private ParolaGucuPaneli parolaGucu;
        private CheckBox parolaGoster;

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

            kayitKarti.Location = new Point(600, 16);
            kayitKarti.Size = new Size(480, 668);
            parolaTextEtiket.Text = "Parola";

            parolaGucu = new ParolaGucuPaneli
            {
                Location = new Point(36, 468),
                Size = new Size(408, 60)
            };
            parolaGoster = new CheckBox
            {
                Text = "Parolayı göster",
                AutoSize = true,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 8.75F),
                ForeColor = Tema.Soluk,
                Location = new Point(36, 530),
                Cursor = Cursors.Hand,
                TabIndex = 15
            };
            kayitKarti.Controls.Add(parolaGucu);
            kayitKarti.Controls.Add(parolaGoster);

            kayitButton.Location = new Point(36, 556);
            kayitButton.Size = new Size(408, 46);
            geriButton.Location = new Point(36, 610);
            geriButton.Size = new Size(408, 42);

            parolaText.TextChanged += (gonderen, e) => parolaGucu.Guncelle(parolaText.Text, tekrarText.Text);
            tekrarText.TextChanged += (gonderen, e) => parolaGucu.Guncelle(parolaText.Text, tekrarText.Text);
            parolaGoster.CheckedChanged += (gonderen, e) =>
            {
                bool gizle = !parolaGoster.Checked;
                parolaText.UseSystemPasswordChar = gizle;
                tekrarText.UseSystemPasswordChar = gizle;
            };
        }

        private void kayitButton_Click(object gonderen, EventArgs e)
        {
            if (parolaText.Text != tekrarText.Text)
            {
                FormTools.Inform(this, "Parolalar eşleşmiyor.");
                return;
            }
            // Alanlar arayüz iş parçacığında okunur; parola özeti arka planda hesaplanır.
            string ad = adText.Text, eposta = epostaText.Text, telefon = telefonText.Text, parola = parolaText.Text;
            DateTime dogum = dogumTarih.Value, ehliyet = ehliyetTarih.Value;
            FormTools.RunInBackground(this, () => depo.Register(ad, eposta, telefon, dogum, ehliyet, parola), kayitOlunca,
                kayitButton, "Hesap oluşturuluyor…", geriButton);
        }

        private void geriButton_Click(object gonderen, EventArgs e) => geriDonunce();
    }
}
