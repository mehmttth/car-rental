using System;
using System.Drawing;
using System.Windows.Forms;

namespace arackiralamaotomasyonu
{
    public partial class ParolaSifirlamaFormu : Form
    {
        private readonly RentalStore depo;
        private readonly Action geri;
        private ParolaGucuPaneli parolaGucu;
        private CheckBox parolaGoster;

        public ParolaSifirlamaFormu() { InitializeComponent(); }

        internal ParolaSifirlamaFormu(RentalStore depo, string epostaAdresi, Action geri) : this()
        {
            this.depo = depo;
            this.geri = geri;
            eposta.Text = epostaAdresi;

            parolaGucu = new ParolaGucuPaneli
            {
                Location = new Point(24, 321),
                Size = new Size(572, 60),
                TabStop = false
            };
            parolaGoster = new CheckBox
            {
                Text = "Parolaları göster",
                AutoSize = true,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 9F),
                ForeColor = Tema.Soluk,
                Location = new Point(24, 387),
                Cursor = Cursors.Hand
            };
            Controls.Add(parolaGucu);
            Controls.Add(parolaGoster);

            eposta.TabIndex = 0;
            kod.TabIndex = 1;
            yeni.TabIndex = 2;
            tekrar.TabIndex = 3;
            parolaGoster.TabIndex = 4;
            geriButton.TabIndex = 5;
            kaydetButton.TabIndex = 6;

            geriButton.Location = new Point(24, 423);
            kaydetButton.Location = new Point(414, 423);
            ClientSize = new Size(620, 485);
            AutoScrollMinSize = new Size(620, 485);

            yeni.TextChanged += (gonderen, e) => parolaGucu.Guncelle(yeni.Text, tekrar.Text);
            tekrar.TextChanged += (gonderen, e) => parolaGucu.Guncelle(yeni.Text, tekrar.Text);
            parolaGoster.CheckedChanged += (gonderen, e) =>
            {
                bool gizle = !parolaGoster.Checked;
                yeni.UseSystemPasswordChar = gizle;
                tekrar.UseSystemPasswordChar = gizle;
            };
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
