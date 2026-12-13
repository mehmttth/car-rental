using System.Drawing;
using System.Windows.Forms;

namespace arackiralamaotomasyonu
{
    internal sealed class OfislerFormu : Form
    {
        internal OfislerFormu(WorkspacePages sayfalar)
        {
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScroll = true;
            ClientSize = new Size(1120, 660);
            Padding = new Padding(27, 18, 27, 18);
            BackColor = Tema.Zemin;
            Font = new Font("Segoe UI", 10F);
            Text = "DriveFlow | Ofislerimiz";

            var baslik = new Label
            {
                Text = "Ofislerimiz", Dock = DockStyle.Top, Height = 44,
                Font = new Font("Segoe UI", 25F, FontStyle.Bold), ForeColor = Tema.Murekkep,
                TextAlign = ContentAlignment.MiddleLeft
            };
            var aciklama = new Label
            {
                Text = "Aracı teslim almak istediğiniz ofisi seçin.", Dock = DockStyle.Top, Height = 33,
                ForeColor = Tema.Soluk, TextAlign = ContentAlignment.MiddleLeft
            };
            var kartlar = new FlowLayoutPanel
            {
                Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Padding = new Padding(0, 14, 0, 0)
            };

            foreach (string sube in RentalStore.Branches)
            {
                var kart = new YuvarlakPanel
                {
                    Size = new Size(296, 124), Margin = new Padding(0, 0, 18, 18), BackColor = Color.White
                };
                kart.Controls.Add(new Label
                {
                    Text = sube, Location = new Point(16, 14), Size = new Size(264, 33),
                    ForeColor = Tema.Murekkep, Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                    TextAlign = ContentAlignment.MiddleLeft, UseMnemonic = false
                });
                var rezervasyon = new YuvarlakDugme
                {
                    Text = "Araçları gör", AccessibleName = sube + " araçlarını gör", Ikon = IkonTuru.Arac,
                    Location = new Point(16, 62), Size = new Size(264, 40), Cursor = Cursors.Hand,
                    BackColor = Tema.Mavi, ForeColor = Color.White, UseVisualStyleBackColor = false
                };
                rezervasyon.Click += (gonderen, e) =>
                    sayfalar.GoTo(WorkspacePage.Catalog, form => ((AracKataloguFormu)form).SelectOffice(sube));
                kart.Controls.Add(rezervasyon);
                kartlar.Controls.Add(kart);
            }

            Controls.Add(kartlar);
            Controls.Add(aciklama);
            Controls.Add(baslik);
        }
    }
}
