using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace arackiralamaotomasyonu
{
    /// <summary>
    /// Kenarlıksız ana pencerenin başlık çubuğu: ikon, başlık, küçült / büyüt / kapat düğmeleri.
    /// Sürükleyerek taşıma ve çift tıklayarak büyütme Windows'un kendi başlık çubuğu gibi çalışır.
    /// </summary>
    internal sealed class BaslikCubugu : Panel
    {
        internal const int Yukseklik = 36;
        private static readonly Color KapatUzerinde = Color.FromArgb(232, 17, 35);

        private readonly Form pencere;
        private readonly PictureBox simge;
        private readonly Label baslik;
        private readonly YuvarlakDugme kucult, buyut, kapat;

        internal BaslikCubugu(Form pencere)
        {
            this.pencere = pencere;
            Dock = DockStyle.Top;
            Height = Yukseklik;
            BackColor = Tema.Lacivert;
            AccessibleName = "Başlık çubuğu";

            simge = new PictureBox
            {
                Image = Properties.Resources.UygulamaIkonu.ToBitmap(), SizeMode = PictureBoxSizeMode.Zoom,
                Size = new Size(24, 24), Location = new Point(8, (Yukseklik - 24) / 2), BackColor = Color.Transparent
            };
            baslik = new Label
            {
                Text = pencere.Text, AutoSize = false, Location = new Point(38, 0), Size = new Size(300, Yukseklik),
                TextAlign = ContentAlignment.MiddleLeft, Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Tema.MenuMetni, BackColor = Color.Transparent, UseMnemonic = false
            };
            kucult = Dugme(IkonTuru.PencereKucult, "Simge durumuna küçült");
            buyut = Dugme(IkonTuru.PencereBuyut, "Ekranı kapla");
            kapat = Dugme(IkonTuru.PencereKapat, "Kapat");

            // Click yerine fare bırakma kullanılır: Button.Click, kenarlıksız ve ölçeklenen pencerede WindowFromPoint
            // denetimine takılıp tetiklenmeyebiliyor.
            Tikla(kucult, () => pencere.WindowState = FormWindowState.Minimized);
            Tikla(buyut, BuyutVeyaEskiBoyut);
            Tikla(kapat, pencere.Close);
            kapat.MouseEnter += (gonderen, e) => { kapat.BackColor = KapatUzerinde; kapat.ForeColor = Color.White; };
            kapat.MouseLeave += (gonderen, e) => { kapat.BackColor = Tema.Lacivert; kapat.ForeColor = Tema.MenuMetni; };

            Controls.AddRange(new Control[] { simge, baslik, kucult, buyut, kapat });
            Motion.AttachHover(kucult);
            Motion.AttachHover(buyut);

            foreach (Control suruklenen in new Control[] { this, simge, baslik })
            {
                suruklenen.MouseDown += Surukle;
                suruklenen.DoubleClick += (gonderen, e) => { if (pencere.MaximizeBox) BuyutVeyaEskiBoyut(); };
            }
            pencere.TextChanged += (gonderen, e) => baslik.Text = pencere.Text;
            Resize += (gonderen, e) => Yerlestir();
            Guncelle();
        }

        private static void Tikla(YuvarlakDugme dugme, Action eylem)
        {
            dugme.MouseUp += (gonderen, e) =>
            {
                if (e.Button == MouseButtons.Left && dugme.ClientRectangle.Contains(e.Location)) eylem();
            };
        }

        private YuvarlakDugme Dugme(IkonTuru ikon, string ad)
        {
            var dugme = new YuvarlakDugme
            {
                Ikon = ikon, SadeceIkon = true, Text = ad, AccessibleName = ad, Yaricap = 0, TabStop = false,
                BackColor = Tema.Lacivert, ForeColor = Tema.MenuMetni, Size = new Size(46, Yukseklik), Font = new Font("Segoe UI", 6.5F)
            };
            dugme.FlatAppearance.BorderSize = 0;
            new ToolTip().SetToolTip(dugme, ad);
            return dugme;
        }

        /// <summary>Büyüt düğmesini pencerenin MaximizeBox ayarına ve durumuna göre gösterir.</summary>
        internal void Guncelle()
        {
            buyut.Visible = pencere.MaximizeBox;
            bool buyuk = Buyuk;
            buyut.Ikon = buyuk ? IkonTuru.PencereEskiBoyut : IkonTuru.PencereBuyut;
            buyut.Text = buyut.AccessibleName = buyuk ? "Önceki boyut" : "Ekranı kapla";
            Yerlestir();
        }

        private void Yerlestir()
        {
            int sag = Width;
            foreach (var dugme in new[] { kapat, buyut, kucult })
            {
                // Visible, pencere henüz gösterilmeden false döner; görünürlük doğrudan ayardan okunur.
                if (dugme == buyut && !pencere.MaximizeBox) continue;
                sag -= dugme.Width;
                dugme.Location = new Point(sag, 0);
            }
            baslik.Width = Math.Max(10, sag - baslik.Left - 8);
        }

        private Rectangle? oncekiSinirlar;

        /// <summary>Pencere ekranı kaplıyor mu (kendi büyütmemiz; Windows'un Maximized durumu kullanılmaz).</summary>
        internal bool Buyuk => oncekiSinirlar.HasValue;

        // Kenarlıksız pencerede Windows'un büyütmesi çoklu monitörde yanlış konum verebildiği için
        // büyütme elle yapılır: pencere bulunduğu ekranın çalışma alanına (görev çubuğu hariç) yerleştirilir.
        private void BuyutVeyaEskiBoyut()
        {
            if (Buyuk) EskiBoyutaDon();
            else
            {
                oncekiSinirlar = pencere.Bounds;
                pencere.Bounds = Screen.FromControl(pencere).WorkingArea;
            }
            Guncelle();
        }

        internal void EskiBoyutaDon()
        {
            if (!oncekiSinirlar.HasValue) return;
            var sinirlar = oncekiSinirlar.Value;
            oncekiSinirlar = null;
            pencere.Bounds = sinirlar;
            Guncelle();
        }

        private void Surukle(object gonderen, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left || e.Clicks > 1) return;
            ReleaseCapture();
            SendMessage(pencere.Handle, 0xA1 /* WM_NCLBUTTONDOWN */, (IntPtr)2 /* HTCAPTION */, IntPtr.Zero);
        }

        [DllImport("user32.dll")] private static extern bool ReleaseCapture();
        [DllImport("user32.dll")] private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);
    }
}
