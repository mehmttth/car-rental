using System.Drawing;
using System.Windows.Forms;

namespace arackiralamaotomasyonu
{
    internal sealed class OfislerFormu : Form
    {
        private readonly RentalStore depo;
        private readonly Member uye;
        private readonly WorkspacePages sayfalar;
        private readonly FlowLayoutPanel kartlar;

        internal OfislerFormu(RentalStore depo, Member uye, WorkspacePages sayfalar)
        {
            this.depo = depo;
            this.uye = uye;
            this.sayfalar = sayfalar;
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
            var islemler = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true };
            if (uye.IsAdmin)
            {
                var ekle = new YuvarlakDugme
                {
                    Text = "Yeni ofis", Ikon = IkonTuru.Ekle, Size = new Size(152, 39),
                    ForeColor = Color.White, BackColor = Tema.Mavi
                };
                ekle.Click += (gonderen, e) => Duzenle(null);
                islemler.Controls.Add(ekle);
            }
            else
                islemler.Controls.Add(new Label
                {
                    Text = "Aracı teslim almak istediğiniz ofisi seçin.", AutoSize = true, ForeColor = Tema.Soluk
                });

            kartlar = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill, AutoScroll = true,
                Padding = new Padding(0, 14, 0, 0)
            };
            Controls.Add(kartlar);
            Controls.Add(islemler);
            Controls.Add(baslik);
        }

        internal void RefreshPage() => FormTools.Run(this, () =>
        {
            var ofisler = depo.Offices(uye.Id);
            kartlar.SuspendLayout();
            try
            {
                while (kartlar.Controls.Count > 0) kartlar.Controls[0].Dispose();
                foreach (var ofis in ofisler) kartlar.Controls.Add(OfisKarti(ofis));
                if (ofisler.Count == 0) kartlar.Controls.Add(Metin("Aktif ofis bulunamadı."));
                Motion.AttachHover(kartlar);
            }
            finally { kartlar.ResumeLayout(); }
        });

        private Control OfisKarti(Office ofis)
        {
            var icerik = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill, Padding = new Padding(14, 9, 14, 12), Font = Font,
                FlowDirection = FlowDirection.TopDown, WrapContents = false
            };
            var kart = new YuvarlakPanel
            {
                Width = 310,
                Margin = new Padding(0, 0, 16, 16), BackColor = Color.White
            };
            icerik.Controls.Add(Metin(ofis.Name, true));
            if (ofis.Address.Length > 0) icerik.Controls.Add(Metin(ofis.Address));
            if (ofis.Phone.Length > 0) icerik.Controls.Add(Metin(ofis.Phone));
            if (ofis.Hours.Length > 0) icerik.Controls.Add(Metin(ofis.Hours));

            var eylem = new YuvarlakDugme
            {
                Text = uye.IsAdmin ? "Düzenle" : "Araçları gör",
                AccessibleName = ofis.Name + (uye.IsAdmin ? " ofisini düzenle" : " araçlarını gör"),
                Ikon = uye.IsAdmin ? IkonTuru.Duzenle : IkonTuru.Arac,
                Size = new Size(uye.IsAdmin ? 131 : 270, 40), Margin = new Padding(3, 0, 3, 0),
                Cursor = Cursors.Hand, BackColor = Tema.Mavi, ForeColor = Color.White
            };
            eylem.Click += (gonderen, e) =>
            {
                if (uye.IsAdmin) Duzenle(ofis);
                else sayfalar.GoTo(WorkspacePage.Catalog, form => ((AracKataloguFormu)form).SelectOffice(ofis.Id));
            };
            var dugmeler = new FlowLayoutPanel
            {
                Size = new Size(276, 40), WrapContents = false, Margin = new Padding(0, 9, 0, 3)
            };
            dugmeler.Controls.Add(eylem);
            if (uye.IsAdmin)
            {
                var kaldir = new YuvarlakDugme
                {
                    Text = "Kaldır", AccessibleName = ofis.Name + " ofisini kaldır", Ikon = IkonTuru.Sil,
                    Size = new Size(131, 40), Margin = new Padding(3, 0, 3, 0), Cursor = Cursors.Hand,
                    BackColor = Color.FromArgb(254, 242, 242), ForeColor = Color.FromArgb(153, 27, 27)
                };
                kaldir.Click += (gonderen, e) => Kaldir(ofis);
                dugmeler.Controls.Add(kaldir);
            }
            icerik.Controls.Add(dugmeler);
            int yukseklik = icerik.Padding.Vertical + 8;
            foreach (Control denetim in icerik.Controls)
            {
                int boy = denetim is Label ? denetim.GetPreferredSize(new Size(272, 0)).Height : denetim.Height;
                yukseklik += boy + denetim.Margin.Vertical;
            }
            kart.Size = new Size(310, yukseklik);
            kart.Controls.Add(icerik);
            return kart;
        }

        private static Label Metin(string metin, bool baslik = false)
        {
            var etiket = new Label
            {
                Text = metin, MaximumSize = new Size(272, 0), AutoSize = true, UseMnemonic = false,
                ForeColor = baslik ? Tema.Murekkep : Tema.Soluk
            };
            if (baslik) etiket.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            return etiket;
        }

        private void Kaldir(Office ofis)
        {
            if (!FormTools.Confirm(this, ofis.Name + " aktif ofis listesinden kaldırılsın mı?")) return;
            FormTools.Run(this, () =>
            {
                depo.RemoveOffice(uye.Id, ofis.Id);
                RefreshPage();
            });
        }

        private void Duzenle(Office ofis) => sayfalar.OpenDetail(new OfisDuzenlemeFormu(depo, uye.Id, sayfalar, ofis));
    }
}
