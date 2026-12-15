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
            ClientSize = new Size(1120, 660);
            BackColor = Tema.Zemin;
            Font = new Font("Segoe UI", 10F);
            Text = "DriveFlow | Ofislerimiz";

            // Başlık alanı diğer sayfalarla aynı düzende: başlık, açıklama ve sağ üstte düğmeler.
            // Panel formun tasarım genişliğiyle başlar; böylece sağa sabitlenen düğmeler doğru yerde kalır.
            var ust = new Panel { Size = new Size(ClientSize.Width, 104), Dock = DockStyle.Top, BackColor = Tema.Zemin };
            ust.Controls.Add(new Label
            {
                Text = "Ofislerimiz", Location = new Point(26, 22), Size = new Size(640, 44),
                Font = new Font("Segoe UI", 25F, FontStyle.Bold), ForeColor = Tema.Murekkep,
                TextAlign = ContentAlignment.MiddleLeft, UseMnemonic = false
            });
            ust.Controls.Add(new Label
            {
                Text = uye.IsAdmin ? "Ofis ekleyin, iletişim bilgilerini güncelleyin ve kullanılmayan ofisleri kaldırın."
                    : uye.IsStaff ? "Ofislerin iletişim bilgileri. Değişiklikleri yönetici yapar."
                    : "Aracı teslim almak istediğiniz ofisi seçin.",
                Location = new Point(28, 69), Size = new Size(760, 24),
                Font = new Font("Segoe UI", 10F), ForeColor = Tema.Soluk,
                TextAlign = ContentAlignment.MiddleLeft, UseMnemonic = false
            });
            var geri = new YuvarlakDugme
            {
                Text = "Geri dön", Ikon = IkonTuru.Geri, Size = new Size(126, 36), Location = new Point(966, 27),
                Anchor = AnchorStyles.Top | AnchorStyles.Right, Cursor = Cursors.Hand,
                BackColor = Color.White, ForeColor = Tema.Murekkep, FlatStyle = FlatStyle.Flat
            };
            geri.FlatAppearance.BorderColor = Tema.Cizgi;
            geri.Click += (gonderen, e) => sayfalar.Back();
            ust.Controls.Add(geri);
            CancelButton = geri;
            if (uye.IsAdmin)
            {
                var ekle = new YuvarlakDugme
                {
                    Text = "Yeni ofis", Ikon = IkonTuru.Ekle, Size = new Size(136, 36), Location = new Point(818, 27),
                    Anchor = AnchorStyles.Top | AnchorStyles.Right, Cursor = Cursors.Hand,
                    ForeColor = Color.White, BackColor = Tema.Mavi
                };
                ekle.Click += (gonderen, e) => Duzenle(null);
                ust.Controls.Add(ekle);
            }

            kartlar = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill, AutoScroll = true, BackColor = Tema.Zemin,
                Padding = new Padding(26, 6, 12, 18)
            };
            Controls.Add(kartlar);
            Controls.Add(ust);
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
                Dock = DockStyle.Fill, Padding = new Padding(14, 14, 14, 14), Font = Font,
                FlowDirection = FlowDirection.TopDown, WrapContents = false
            };
            var kart = new YuvarlakPanel
            {
                Width = 310,
                Margin = new Padding(0, 0, 16, 16), BackColor = Color.White
            };
            icerik.Controls.Add(Metin(ofis.Name, true));
            icerik.Controls.Add(Bilgi("Adres", ofis.Address));
            icerik.Controls.Add(Bilgi("Telefon", ofis.Phone));
            icerik.Controls.Add(Bilgi("Çalışma saatleri", ofis.Hours));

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
                Size = new Size(276, 40), WrapContents = false, Margin = new Padding(0, 14, 0, 0)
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
            if (!uye.IsStaff) icerik.Controls.Add(dugmeler); // personel ofis kartlarını yalnız görüntüler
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

        /// <summary>Kartta "Başlık: değer" satırı; boş alanlar soluk "Eklenmedi" olarak görünür.</summary>
        private static Label Bilgi(string baslik, string deger)
        {
            bool bos = string.IsNullOrWhiteSpace(deger);
            var etiket = Metin(baslik + ": " + (bos ? "Eklenmedi" : deger));
            etiket.Margin = new Padding(3, 4, 3, 0);
            if (bos) etiket.ForeColor = Color.FromArgb(150, 163, 184);
            return etiket;
        }

        private static Label Metin(string metin, bool baslik = false)
        {
            var etiket = new Label
            {
                Text = metin, MaximumSize = new Size(272, 0), AutoSize = true, UseMnemonic = false,
                ForeColor = baslik ? Tema.Murekkep : Tema.Soluk
            };
            if (baslik)
            {
                etiket.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
                etiket.Margin = new Padding(3, 0, 3, 4);
            }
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
