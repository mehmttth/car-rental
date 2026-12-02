using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace arackiralamaotomasyonu
{
    /// <summary>
    /// Açılış ekranı: gece manzarası üzerinde logo, slogan, adım adım durum metni ve asfalt görünümlü ilerleme çubuğu;
    /// giriş ekranındaki araç (Assets/splash-arac.png) çubuğun dolan ucunda ilerler.
    /// Veritabanı açılırken ana iş parçacığı beklediği için ekran kendi iş parçacığında çalışır; böylece animasyon akıcı kalır.
    /// </summary>
    internal sealed class AcilisEkrani : Form
    {
        private const int EnAzGosterimMs = 1400;
        private const int AracGenisligi = 124;
        private const string Surum = "v1.0";

        private readonly Image arkaPlan = Properties.Resources.Hero;
        private readonly Image logo = Properties.Resources.Logo;
        private readonly Image arac = Properties.Resources.SplashArac;
        private readonly Bitmap asfaltDokusu = AsfaltDokusu();
        private readonly System.Windows.Forms.Timer zamanlayici = new System.Windows.Forms.Timer { Interval = 16 };
        private readonly Stopwatch sure = Stopwatch.StartNew();
        private string durum;
        private string not;
        private bool kapaniyor;
        private double ilerleme;
        private Action kapandiktanSonra;

        public AcilisEkrani() : this(false) { }

        internal AcilisEkrani(bool ilkKurulum)
        {
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterScreen;
            ShowInTaskbar = true;
            TopMost = true;
            Text = "DriveFlow";
            Icon = Properties.Resources.UygulamaIkonu;
            ClientSize = new Size(600, 360);
            BackColor = Tema.Lacivert;
            DoubleBuffered = true;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);
            Opacity = 0;
            durum = ilkKurulum ? "Veritabanı ilk kez hazırlanıyor…" : "Veritabanına bağlanılıyor…";
            not = ilkKurulum ? "Bu işlem yaklaşık 30 saniye sürer. Lütfen pencereyi kapatmayın." : "";
            zamanlayici.Tick += (gonderen, e) => Adim();
            Shown += (gonderen, e) => zamanlayici.Start();
            FormClosed += (gonderen, e) => { zamanlayici.Dispose(); arkaPlan.Dispose(); logo.Dispose(); arac.Dispose(); asfaltDokusu.Dispose(); };
        }

        /// <summary>Açılış ekranını kendi iş parçacığında başlatır ve gösterilene kadar bekler.</summary>
        internal static AcilisEkrani Baslat(bool ilkKurulum)
        {
            AcilisEkrani ekran = null;
            using (var hazir = new ManualResetEventSlim(false))
            {
                var is_ = new Thread(() =>
                {
                    ekran = new AcilisEkrani(ilkKurulum);
                    ekran.Shown += (gonderen, e) => hazir.Set();
                    Application.Run(ekran);
                }) { IsBackground = true, Name = "DriveFlow açılış ekranı" };
                is_.SetApartmentState(ApartmentState.STA);
                is_.Start();
                hazir.Wait(3000);
            }
            return ekran;
        }

        /// <summary>Durum metnini değiştirir (her iş parçacığından çağrılabilir).</summary>
        internal void DurumYaz(string yeniDurum, string yeniNot = "") => Guvenli(() => { durum = yeniDurum; not = yeniNot; Invalidate(); });

        /// <summary>"Hazır" yazıp en az gösterim süresi dolunca yumuşakça kapanır; sonra verilen eylemi çalıştırır.</summary>
        internal void Kapat(Action sonra = null) => Guvenli(() =>
        {
            durum = "Hazır";
            not = "";
            kapaniyor = true;
            kapandiktanSonra = sonra;
            Invalidate();
        });

        private void Guvenli(Action eylem)
        {
            if (IsDisposed || !IsHandleCreated) return;
            try { BeginInvoke(eylem); }
            catch (InvalidOperationException) { }
        }

        private void Adim()
        {
            // Yükleme sürerken çubuk %92'ye doğru yavaşlayarak dolar; "Hazır" gelince %100'e tamamlanır.
            double hedef = 0.92 * (1 - Math.Exp(-sure.ElapsedMilliseconds / 1600.0));
            ilerleme = kapaniyor ? ilerleme + (1 - ilerleme) * 0.16 : Math.Max(ilerleme, hedef);
            if (kapaniyor && ilerleme > 0.995 && sure.ElapsedMilliseconds >= EnAzGosterimMs)
            {
                ilerleme = 1;
                Opacity = Math.Max(0, Opacity - 0.09);
                if (Opacity <= 0)
                {
                    zamanlayici.Stop();
                    var sonra = kapandiktanSonra;
                    Close();
                    sonra?.Invoke();
                    return;
                }
            }
            else if (Opacity < 1) Opacity = Math.Min(1, Opacity + 0.08);
            Invalidate(YolAlani());
        }

        private Rectangle YolAlani() => new Rectangle(0, 200, ClientSize.Width, ClientSize.Height - 200);

        protected override CreateParams CreateParams
        {
            get
            {
                var parametreler = base.CreateParams;
                parametreler.ClassStyle |= 0x00020000; // CS_DROPSHADOW
                return parametreler;
            }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            try
            {
                int yuvarlak = 2;
                DwmSetWindowAttribute(Handle, 33, ref yuvarlak, sizeof(int));
            }
            catch (DllNotFoundException) { }
            catch (EntryPointNotFoundException) { }
        }

        protected override void OnPaintBackground(PaintEventArgs e) { }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            int w = ClientSize.Width, h = ClientSize.Height;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            // Arka plan: giriş fotoğrafının gün batımı ve deniz bölümü (araç ayrıca PNG olarak çizilir) + soldan lacivert geçiş
            var kesit = new RectangleF(300, 360, 724, 434);
            g.DrawImage(arkaPlan, new RectangleF(0, 0, w, h), kesit, GraphicsUnit.Pixel);
            using (var gecis = new LinearGradientBrush(new Rectangle(0, 0, w, h), Color.FromArgb(246, 10, 37, 64), Color.FromArgb(110, 10, 37, 64), 0f))
                g.FillRectangle(gecis, 0, 0, w, h);
            using (var alt = new LinearGradientBrush(new Rectangle(0, h - 130, w, 130), Color.FromArgb(0, 10, 37, 64), Color.FromArgb(240, 8, 28, 50), 90f))
                g.FillRectangle(alt, 0, h - 130, w, 131);

            // Logo, slogan, alt başlık, sürüm
            g.DrawImage(logo, new Rectangle(40, 34, 116, 56));
            using (var baslik = new Font("Segoe UI", 21F, FontStyle.Bold))
                TextRenderer.DrawText(g, "Yolculuk burada başlar.", baslik, new Point(36, 112), Color.White, TextFormatFlags.NoPrefix);
            using (var alt = new Font("Segoe UI", 10.5F))
                TextRenderer.DrawText(g, "Araç kiralama otomasyonu", alt, new Point(40, 156), Color.FromArgb(211, 224, 242), TextFormatFlags.NoPrefix);
            using (var surum = new Font("Segoe UI", 8.5F))
                TextRenderer.DrawText(g, Surum, surum, new Rectangle(0, 30, w - 36, 20), Color.FromArgb(169, 190, 220),
                    TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);

            // Durum metni ve yüzde
            using (var durumYazi = new Font("Segoe UI", 10.5F, FontStyle.Bold))
            {
                TextRenderer.DrawText(g, durum, durumYazi, new Point(40, 214), Color.White, TextFormatFlags.NoPrefix);
                TextRenderer.DrawText(g, "%" + (int)Math.Round(ilerleme * 100), durumYazi, new Rectangle(0, 214, w - 40, 22),
                    Color.FromArgb(169, 205, 255), TextFormatFlags.Right | TextFormatFlags.NoPrefix);
            }
            if (!string.IsNullOrEmpty(not))
                using (var notYazi = new Font("Segoe UI", 9F))
                    TextRenderer.DrawText(g, not, notYazi, new Point(40, 238), Color.FromArgb(195, 211, 234), TextFormatFlags.NoPrefix);

            // Asfalt ilerleme çubuğu: boş kısım soluk iz, dolan kısım asfalt dokusu + kenar ve orta şerit çizgileri
            int sol = 40, sag = w - 40, yolY = h - 48, yolH = 18;
            var yolKutu = new Rectangle(sol, yolY, sag - sol, yolH);
            using (var yol = Tema.YuvarlakYol(yolKutu, 5))
            using (var bos = new SolidBrush(Color.FromArgb(70, 4, 14, 28)))
            using (var kenar = new Pen(Color.FromArgb(70, 214, 226, 243)))
            {
                g.FillPath(bos, yol);
                g.DrawPath(kenar, yol);
            }
            float dolu = (float)((sag - sol) * ilerleme);
            if (dolu > 2)
            {
                var doluKutu = new RectangleF(sol, yolY, dolu, yolH);
                var eskiKirpma = g.Clip;
                using (var yol = Tema.YuvarlakYol(yolKutu, 5))
                {
                    g.SetClip(yol);
                    g.SetClip(doluKutu, CombineMode.Intersect);
                    using (var doku = new TextureBrush(asfaltDokusu, WrapMode.Tile))
                        g.FillRectangle(doku, doluKutu);
                    using (var kenarCizgi = new Pen(Color.FromArgb(200, 236, 240, 246), 1.4f))
                    {
                        g.DrawLine(kenarCizgi, sol, yolY + 2.5f, sol + dolu, yolY + 2.5f);
                        g.DrawLine(kenarCizgi, sol, yolY + yolH - 2.5f, sol + dolu, yolY + yolH - 2.5f);
                    }
                    using (var serit = new Pen(Color.FromArgb(235, 255, 214, 92), 2f) { DashPattern = new[] { 5f, 4f } })
                        g.DrawLine(serit, sol + 4, yolY + yolH / 2f, sol + dolu, yolY + yolH / 2f);
                }
                g.Clip = eskiKirpma;
            }

            // Araç: dolan ucun önünde, tekerlekleri asfaltın üstünde
            int aracH = AracGenisligi * arac.Height / arac.Width;
            float aracX = sol + (float)((sag - sol - AracGenisligi) * ilerleme);
            using (var golge = new SolidBrush(Color.FromArgb(90, 0, 0, 0)))
                g.FillEllipse(golge, aracX + 8, yolY + yolH / 2f - 3, AracGenisligi - 14, 8);
            g.DrawImage(arac, new RectangleF(aracX, yolY + yolH / 2f + 4 - aracH, AracGenisligi, aracH));
        }

        /// <summary>Gri tonlu, rastgele taneli küçük asfalt dokusu (döşenerek kullanılır).</summary>
        private static Bitmap AsfaltDokusu()
        {
            var doku = new Bitmap(96, 18);
            var rastgele = new Random(26);
            for (int x = 0; x < doku.Width; x++)
                for (int y = 0; y < doku.Height; y++)
                {
                    int ton = 46 + rastgele.Next(-10, 11);
                    if (rastgele.Next(14) == 0) ton += 34;      // açık taş tanesi
                    doku.SetPixel(x, y, Color.FromArgb(ton, ton + 1, ton + 4));
                }
            return doku;
        }

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr pencere, int ozellik, ref int deger, int boyut);
    }
}
