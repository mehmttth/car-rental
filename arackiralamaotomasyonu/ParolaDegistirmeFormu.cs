using System;
using System.Drawing;
using System.Windows.Forms;

namespace arackiralamaotomasyonu
{
    public partial class ParolaDegistirmeFormu : Form
    {
        private readonly RentalStore depo;
        private readonly Guid islemYapan;
        private readonly WorkspacePages sayfalar;
        private ParolaGucuPaneli parolaGucu;
        private CheckBox parolaGoster;

        public ParolaDegistirmeFormu() { InitializeComponent(); }

        internal ParolaDegistirmeFormu(RentalStore depo, Guid islemYapan, WorkspacePages sayfalar) : this()
        {
            this.depo = depo;
            this.islemYapan = islemYapan;
            this.sayfalar = sayfalar;

            aciklama.Text = "Yeni parolanız en az 8 karakter, büyük/küçük harf, rakam ve özel karakter içermeli.";

            parolaGucu = new ParolaGucuPaneli
            {
                Location = new Point(24, 248),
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
                Location = new Point(24, 314),
                Cursor = Cursors.Hand
            };
            Controls.Add(parolaGucu);
            Controls.Add(parolaGoster);

            eski.TabIndex = 0;
            yeni.TabIndex = 1;
            tekrar.TabIndex = 2;
            parolaGoster.TabIndex = 3;
            geriButton.TabIndex = 4;
            kaydetButton.TabIndex = 5;

            geriButton.Location = new Point(24, 350);
            kaydetButton.Location = new Point(414, 350);
            ClientSize = new Size(620, 412);
            AutoScrollMinSize = new Size(620, 412);

            yeni.TextChanged += (gonderen, e) => parolaGucu.Guncelle(yeni.Text, tekrar.Text);
            tekrar.TextChanged += (gonderen, e) => parolaGucu.Guncelle(yeni.Text, tekrar.Text);
            parolaGoster.CheckedChanged += (gonderen, e) =>
            {
                bool gizle = !parolaGoster.Checked;
                eski.UseSystemPasswordChar = gizle;
                yeni.UseSystemPasswordChar = gizle;
                tekrar.UseSystemPasswordChar = gizle;
            };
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
