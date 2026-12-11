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
    /// Açılış ekranı: gece manzarası üzerinde logo, slogan, adım adım durum metni ve koyu cam panel içinde
    /// yeni nesil sportif (mavimsi) MBUX tarzı devir saati ile hız göstergesi; yükleme yüzdesine göre
    /// vites geçişli devir ve doğrusal hız ibreleri eş zamanlı yükselir.
    /// Veritabanı açılırken ana iş parçacığı beklediği için ekran kendi iş parçacığında çalışır; böylece animasyon akıcı kalır.
    /// </summary>
    internal sealed class AcilisEkrani : Form
    {
        private const int EnAzGosterimMs = 1800;
        private const int HazirBeklemeMs = 200;
        private const int MaksHiz = 260;
        private const int MaksDevir = 7000;
        private const int RolantiDevir = 800;
        private const double KapanisHizi = 0.62;
        private const double IbreTepki = 14.0;
        private const string Surum = "v1.0";

        private static readonly Color Vurgu = Color.FromArgb(56, 152, 255);
        private static readonly Color AcikVurgu = Color.FromArgb(77, 166, 255);
        private static readonly Color EtiketVurgu = Color.FromArgb(120, 195, 255);
        private static readonly Color BuzVurgu = Color.FromArgb(135, 206, 255);
        private static readonly double[,] Vitesler =
        {
            { 0, 40, 800, 5800 },
            { 40, 80, 3000, 5800 },
            { 80, 125, 3200, 5800 },
            { 125, 170, 3400, 5800 },
            { 170, 215, 3600, 5800 },
            { 215, 260, 3800, 6600 }
        };

        private readonly Image arkaPlan = Properties.Resources.Hero;
        private readonly Image logo = Properties.Resources.Logo;
        private readonly System.Windows.Forms.Timer zamanlayici = new System.Windows.Forms.Timer { Interval = 15 };
        private readonly Stopwatch sure = Stopwatch.StartNew();

        private readonly Font fontDevirSayi = new Font("Segoe UI Light", 11F, FontStyle.Regular, GraphicsUnit.Pixel);
        private readonly Font fontHizSayi = new Font("Segoe UI Light", 8F, FontStyle.Regular, GraphicsUnit.Pixel);
        private readonly Font fontHizOku = new Font("Segoe UI Light", 20F, FontStyle.Regular, GraphicsUnit.Pixel);
        private readonly Font fontVites = new Font("Segoe UI Semibold", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
        private readonly Font fontBirimHiz = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Pixel);
        private readonly Font fontBirimDevir = new Font("Segoe UI", 6F, FontStyle.Regular, GraphicsUnit.Pixel);
        private readonly Font fontYuzde = new Font("Segoe UI Light", 26F, FontStyle.Regular, GraphicsUnit.Pixel);
        private readonly Font fontYukleniyor = new Font("Segoe UI Semibold", 8.5F, FontStyle.Regular, GraphicsUnit.Pixel);
        private readonly StringFormat merkezBicim = new StringFormat
        {
            Alignment = StringAlignment.Center,
            LineAlignment = StringAlignment.Center
        };
        private readonly StringFormat tipografikBicim = new StringFormat(StringFormat.GenericTypographic)
        {
            LineAlignment = StringAlignment.Center
        };

        private string durum;
        private string not;
        private bool kapaniyor;
        private volatile bool kapandi;
        private bool kaynaklarBirakildi;
        private double ilerleme;
        private double gosterilenHiz;
        private double gosterilenDevir;
        private long oncekiMs;
        private long hazirBaslangicMs = -1;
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
            Shown += (gonderen, e) =>
            {
                sure.Restart();
                oncekiMs = 0;
                zamanlayici.Start();
            };
            FormClosed += (gonderen, e) =>
            {
                zamanlayici.Stop();
                kapandi = true;
                Interlocked.Exchange(ref kapandiktanSonra, null)?.Invoke();
            };
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && !kaynaklarBirakildi)
            {
                kaynaklarBirakildi = true;
                zamanlayici.Dispose();
                arkaPlan.Dispose();
                logo.Dispose();
                fontDevirSayi.Dispose();
                fontHizSayi.Dispose();
                fontHizOku.Dispose();
                fontVites.Dispose();
                fontBirimHiz.Dispose();
                fontBirimDevir.Dispose();
                fontYuzde.Dispose();
                fontYukleniyor.Dispose();
                merkezBicim.Dispose();
                tipografikBicim.Dispose();
            }
            base.Dispose(disposing);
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
                    ekran.Shown += (gonderen, e) =>
                    {
                        try { hazir.Set(); }
                        catch (ObjectDisposedException) { }
                    };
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

        /// <summary>Yükleme tamamlanınca %100'e ulaşıp yumuşakça kapanır; sonra verilen eylemi çalıştırır.</summary>
        internal void Kapat(Action sonra = null) => Guvenli(() =>
        {
            not = "";
            kapaniyor = true;
            if (sonra != null)
            {
                var onceki = kapandiktanSonra;
                kapandiktanSonra = () =>
                {
                    onceki?.Invoke();
                    sonra();
                };
            }
            Invalidate();
        });

        /// <summary>Göstergeler %100'e ulaşıp açılış ekranı tamamen kapanana kadar bekler.</summary>
        internal void KapatVeBekle(int zamanAsimiMs = 6000)
        {
            if (kapandi || IsDisposed || !IsHandleCreated) return;
            using (var bitti = new ManualResetEventSlim(false))
            {
                bool iletildi = false;
                try
                {
                    BeginInvoke((Action)(() =>
                    {
                        if (kapandi || IsDisposed)
                        {
                            try { bitti.Set(); }
                            catch (ObjectDisposedException) { }
                            return;
                        }
                        not = "";
                        kapaniyor = true;
                        var onceki = kapandiktanSonra;
                        kapandiktanSonra = () =>
                        {
                            onceki?.Invoke();
                            try { bitti.Set(); }
                            catch (ObjectDisposedException) { }
                        };
                        Invalidate();
                    }));
                    iletildi = true;
                }
                catch (InvalidOperationException) { }
                if (iletildi)
                {
                    var bekleme = Stopwatch.StartNew();
                    while (!kapandi && !bitti.Wait(50) && bekleme.ElapsedMilliseconds < zamanAsimiMs) { }
                }
            }
        }

        /// <summary>Hata durumunda beklemeden ve "Hazır" göstermeden açılış ekranını hemen kapatır.</summary>
        internal void HemenKapat()
        {
            if (kapandi || IsDisposed || !IsHandleCreated) return;
            using (var bitti = new ManualResetEventSlim(false))
            {
                bool iletildi = false;
                try
                {
                    BeginInvoke((Action)(() =>
                    {
                        if (kapandi || IsDisposed)
                        {
                            try { bitti.Set(); }
                            catch (ObjectDisposedException) { }
                            return;
                        }
                        zamanlayici.Stop();
                        var onceki = kapandiktanSonra;
                        kapandiktanSonra = () =>
                        {
                            onceki?.Invoke();
                            try { bitti.Set(); }
                            catch (ObjectDisposedException) { }
                        };
                        Close();
                    }));
                    iletildi = true;
                }
                catch (InvalidOperationException) { }
                if (iletildi)
                {
                    var bekleme = Stopwatch.StartNew();
                    while (!kapandi && !bitti.Wait(25) && bekleme.ElapsedMilliseconds < 1500) { }
                }
            }
        }

        private void Guvenli(Action eylem)
        {
            if (IsDisposed || !IsHandleCreated) return;
            try { BeginInvoke(eylem); }
            catch (InvalidOperationException) { }
        }

        private void Adim()
        {
            long simdi = sure.ElapsedMilliseconds;
            double dt = Math.Max(0.001, Math.Min(0.05, (simdi - oncekiMs) / 1000.0));
            oncekiMs = simdi;

            // Yükleme sürerken ilerleme %92'ye doğru yavaşlayarak dolar; kapanışta %100'e akıcı şekilde tamamlanır.
            double hedef = 0.92 * (1 - Math.Exp(-simdi / 1600.0));
            ilerleme = kapaniyor
                ? Math.Min(1.0, Math.Max(ilerleme, hedef) + KapanisHizi * dt)
                : Math.Max(ilerleme, hedef);

            double hedefHiz = ilerleme * MaksHiz;
            double faktor = 1.0 - Math.Exp(-dt * IbreTepki);
            gosterilenHiz += (hedefHiz - gosterilenHiz) * faktor;
            gosterilenDevir += (HedefDevir(gosterilenHiz) - gosterilenDevir) * faktor;

            bool ibrelerTamam = gosterilenHiz >= MaksHiz - 1.5 && gosterilenDevir >= 6450;
            if (kapaniyor && ilerleme >= 0.999 && simdi >= EnAzGosterimMs)
            {
                ilerleme = 1.0;
                if (hazirBaslangicMs < 0 && (ibrelerTamam || simdi >= EnAzGosterimMs + 900))
                {
                    hazirBaslangicMs = simdi;
                    durum = "Hazır";
                }
                if (hazirBaslangicMs >= 0 && simdi - hazirBaslangicMs >= HazirBeklemeMs)
                {
                    Opacity = Math.Max(0.0, Opacity - dt * 4.5);
                    if (Opacity <= 0.0)
                    {
                        zamanlayici.Stop();
                        Close();
                        return;
                    }
                }
            }
            else if (Opacity < 1.0)
            {
                Opacity = Math.Min(1.0, Opacity + dt * 4.5);
            }

            Invalidate(GostergeAlani());
        }

        private Rectangle GostergeAlani() => new Rectangle(0, 160, ClientSize.Width, ClientSize.Height - 160);

        private static int Vites(double hiz)
        {
            int adet = Vitesler.GetLength(0);
            for (int i = 0; i < adet; i++)
            {
                if (hiz <= Vitesler[i, 1] || i == adet - 1)
                    return i + 1;
            }
            return 1;
        }

        private static double HedefDevir(double hiz)
        {
            if (hiz <= 0.01) return RolantiDevir;
            int adet = Vitesler.GetLength(0);
            for (int i = 0; i < adet; i++)
            {
                double hMin = Vitesler[i, 0];
                double hMax = Vitesler[i, 1];
                if (hiz <= hMax || i == adet - 1)
                {
                    double oran = Math.Max(0.0, Math.Min(1.0, (hiz - hMin) / (hMax - hMin)));
                    double alt = Vitesler[i, 2];
                    double ust = Vitesler[i, 3];
                    return alt + (ust - alt) * oran;
                }
            }
            return RolantiDevir;
        }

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
            int w = ClientSize.Width, h = ClientSize.Height;
            if (w <= 0 || h <= 0) return;

            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            // 1. Arka plan: giriş fotoğrafının gün batımı ve deniz bölümü + soldan ve alttan lacivert geçişler
            var kesit = new RectangleF(300, 360, 724, 434);
            g.DrawImage(arkaPlan, new RectangleF(0, 0, w, h), kesit, GraphicsUnit.Pixel);
            using (var gecis = new LinearGradientBrush(new Rectangle(0, 0, w, h), Color.FromArgb(246, 10, 37, 64), Color.FromArgb(110, 10, 37, 64), 0f))
                g.FillRectangle(gecis, 0, 0, w, h);
            using (var alt = new LinearGradientBrush(new Rectangle(0, h - 130, w, 130), Color.FromArgb(0, 10, 37, 64), Color.FromArgb(240, 8, 28, 50), 90f))
                g.FillRectangle(alt, 0, h - 130, w, 131);

            // 2. Logo, sürüm, slogan ve alt başlık
            g.DrawImage(logo, new Rectangle(40, 34, 116, 56));
            using (var surum = new Font("Segoe UI", 8.5F))
                TextRenderer.DrawText(g, Surum, surum, new Rectangle(0, 30, w - 36, 20), Color.FromArgb(169, 190, 220),
                    TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            using (var baslik = new Font("Segoe UI", 21F, FontStyle.Bold))
                TextRenderer.DrawText(g, "Yolculuk burada başlar.", baslik, new Point(36, 96), Color.White, TextFormatFlags.NoPrefix);
            using (var alt = new Font("Segoe UI", 10.5F))
                TextRenderer.DrawText(g, "Araç kiralama otomasyonu", alt, new Point(40, 136), Color.FromArgb(211, 224, 242), TextFormatFlags.NoPrefix);

            // 3. MBUX geniş cam gösterge paneli ve kadranlar
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            CizPanel(g, 20f, 168f, 560f, 150f, 14f, gosterilenDevir);

            const float kadranY = 243f;
            const float kadranR = 68f;
            CizDevirSaati(g, 160f, kadranY, kadranR, gosterilenDevir, gosterilenHiz);
            CizHizGostergesi(g, 440f, kadranY, kadranR, gosterilenHiz);
            CizOrtaBilgi(g, 300f, kadranY, ilerleme);

            // 4. Durum metni ve varsa kurulum notu
            using (var durumYazi = new Font("Segoe UI", 10.5F, FontStyle.Bold))
                TextRenderer.DrawText(g, durum, durumYazi, new Rectangle(0, 322, w, 20), Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPrefix);
            if (!string.IsNullOrEmpty(not))
                using (var notYazi = new Font("Segoe UI", 9F))
                    TextRenderer.DrawText(g, not, notYazi, new Rectangle(0, 340, w, 18), Color.FromArgb(195, 211, 234),
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPrefix);
        }

        private static void CizPanel(Graphics g, float x, float y, float w, float h, float yaricap, double devir)
        {
            float amp = Math.Max(0f, Math.Min(1f, (float)((devir - 6000.0) / 700.0)));
            var kutu = new RectangleF(x, y, w, h);
            using (var yol = Tema.YuvarlakYol(kutu, yaricap))
            {
                using (var dolgu = new LinearGradientBrush(new PointF(x, y), new PointF(x, y + h),
                    Color.FromArgb(199, 6, 8, 12), Color.FromArgb(230, 2, 3, 5)))
                {
                    g.FillPath(dolgu, yol);
                }

                // 6000+ devirde panel üst ve alt kenarlarında mavi ambiyans ışığı
                if (amp > 0.01f)
                {
                    using (var eskiKirpma = g.Clip)
                    {
                        g.SetClip(yol, CombineMode.Intersect);

                        using (var ustIsik = new LinearGradientBrush(new PointF(x, y), new PointF(x, y + 36f), Color.Transparent, Color.Transparent))
                        {
                            ustIsik.InterpolationColors = new ColorBlend
                            {
                                Colors = new[]
                                {
                                    Color.FromArgb(Math.Min(255, (int)Math.Round(0.48f * amp * 255f)), 56, 152, 255),
                                    Color.FromArgb(Math.Min(255, (int)Math.Round(0.17f * amp * 255f)), 96, 175, 255),
                                    Color.FromArgb(0, 56, 152, 255)
                                },
                                Positions = new[] { 0f, 0.45f, 1f }
                            };
                            g.FillRectangle(ustIsik, x, y, w, 36f);
                        }

                        using (var altIsik = new LinearGradientBrush(new PointF(x, y + h), new PointF(x, y + h - 36f), Color.Transparent, Color.Transparent))
                        {
                            altIsik.InterpolationColors = new ColorBlend
                            {
                                Colors = new[]
                                {
                                    Color.FromArgb(Math.Min(255, (int)Math.Round(0.50f * amp * 255f)), 56, 152, 255),
                                    Color.FromArgb(Math.Min(255, (int)Math.Round(0.18f * amp * 255f)), 96, 175, 255),
                                    Color.FromArgb(0, 56, 152, 255)
                                },
                                Positions = new[] { 0f, 0.45f, 1f }
                            };
                            g.FillRectangle(altIsik, x, y + h - 36f, w, 36f);
                        }

                        g.Clip = eskiKirpma;
                    }

                    float[] haleAlfalari = { 0.14f, 0.28f, 0.76f };
                    float[] haleKalinliklari = { 5.5f, 2.8f, 1.3f };
                    for (int i = 0; i < haleAlfalari.Length; i++)
                    {
                        int alfa = Math.Max(1, Math.Min(255, (int)Math.Round(haleAlfalari[i] * amp * 255f)));
                        using (var hale = new Pen(Color.FromArgb(alfa, 96, 175, 255), haleKalinliklari[i]))
                        {
                            g.DrawLine(hale, x + yaricap, y, x + w - yaricap, y);
                            g.DrawLine(hale, x + yaricap, y + h, x + w - yaricap, y + h);
                        }
                    }
                }

                Color kenarRengi = amp > 0.01f
                    ? Color.FromArgb(Math.Min(255, (int)Math.Round((0.10f + 0.45f * amp) * 255f)), 120, 195, 255)
                    : Color.FromArgb(20, 255, 255, 255);
                using (var kenar = new Pen(kenarRengi, 1f))
                    g.DrawPath(kenar, yol);
            }

            Color ustParlamaRengi = amp > 0.01f
                ? Color.FromArgb(Math.Min(255, (int)Math.Round((0.12f + 0.62f * amp) * 255f)), 185, 226, 255)
                : Color.FromArgb(26, 255, 255, 255);
            using (var ustParlama = new Pen(ustParlamaRengi, 1f))
                g.DrawLine(ustParlama, x + yaricap, y + 1f, x + w - yaricap, y + 1f);
        }

        private void CizOrtaBilgi(Graphics g, float cx, float cy, double prog)
        {
            double kilitliProg = Math.Max(0.0, Math.Min(1.0, prog));
            int yuzde = (int)Math.Round(kilitliProg * 100);
            g.DrawString("%" + yuzde, fontYuzde, Brushes.White, new PointF(cx, cy - 4f), merkezBicim);

            const string etiket = "YÜKLENİYOR";
            float[] genislikler = new float[etiket.Length];
            float toplamGen = 0f;
            for (int i = 0; i < etiket.Length; i++)
            {
                genislikler[i] = g.MeasureString(etiket[i].ToString(), fontYukleniyor, PointF.Empty, tipografikBicim).Width;
                toplamGen += genislikler[i];
            }
            toplamGen += 2f * (etiket.Length - 1);
            float harfX = cx - toplamGen / 2f;
            using (var etiketFirca = new SolidBrush(Color.FromArgb(240, EtiketVurgu)))
            {
                for (int i = 0; i < etiket.Length; i++)
                {
                    g.DrawString(etiket[i].ToString(), fontYukleniyor, etiketFirca, new PointF(harfX, cy + 16f), tipografikBicim);
                    harfX += genislikler[i] + 2f;
                }
            }

            const float cizgiW = 60f;
            float cizgiX = cx - cizgiW / 2f;
            float cizgiY = cy + 28f;
            using (var arkaKalem = new Pen(Color.FromArgb(36, 255, 255, 255), 2f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                g.DrawLine(arkaKalem, cizgiX, cizgiY, cizgiX + cizgiW, cizgiY);

            float doluW = (float)(cizgiW * kilitliProg);
            if (doluW > 0.5f)
            {
                using (var haleKalem = new Pen(Color.FromArgb(71, Vurgu), 4.6f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                    g.DrawLine(haleKalem, cizgiX, cizgiY, cizgiX + doluW, cizgiY);
                using (var doluKalem = new Pen(Color.FromArgb(250, 96, 175, 255), 2f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                    g.DrawLine(doluKalem, cizgiX, cizgiY, cizgiX + doluW, cizgiY);
            }
        }

        private static void CizKadranTabani(Graphics g, float cx, float cy, float r)
        {
            using (var daireYol = new GraphicsPath())
            {
                daireYol.AddEllipse(cx - r, cy - r, r * 2f, r * 2f);
                using (var zemin = new PathGradientBrush(daireYol))
                {
                    zemin.CenterPoint = new PointF(cx, cy);
                    zemin.InterpolationColors = new ColorBlend
                    {
                        Colors = new[] { Color.Black, Color.FromArgb(7, 8, 10), Color.FromArgb(16, 18, 22) },
                        Positions = new[] { 0f, 0.2f, 1f }
                    };
                    g.FillEllipse(zemin, cx - r, cy - r, r * 2f, r * 2f);
                }
            }

            using (var halkaFirca = new LinearGradientBrush(new PointF(cx - r, cy - r), new PointF(cx + r, cy + r), Color.White, Color.White))
            {
                halkaFirca.InterpolationColors = new ColorBlend
                {
                    Colors = new[]
                    {
                        Color.FromArgb(217, 220, 226, 235),
                        Color.FromArgb(128, 90, 96, 106),
                        Color.FromArgb(179, 200, 206, 215)
                    },
                    Positions = new[] { 0f, 0.5f, 1f }
                };
                using (var disHalka = new Pen(halkaFirca, 1.5f))
                    g.DrawEllipse(disHalka, cx - r, cy - r, r * 2f, r * 2f);
            }

            float icR = r - 5f;
            using (var icHalka = new Pen(Color.FromArgb(15, 255, 255, 255), 1f))
                g.DrawEllipse(icHalka, cx - icR, cy - icR, icR * 2f, icR * 2f);
        }

        private static void CizIsikIzi(Graphics g, float cx, float cy, float r, float basAci, float ibreAci)
        {
            float tarama = ibreAci - basAci;
            if (tarama <= 0.5f) return;

            float izR = r * 0.87f;
            float x = cx - izR, y = cy - izR, cap = izR * 2f;
            int n = Math.Max(2, (int)Math.Ceiling(tarama / 3.0));

            using (var kalem = new Pen(Vurgu, 9f))
            {
                for (int i = 0; i < n; i++)
                {
                    float d0 = basAci + (float)i / n * tarama;
                    float d1 = basAci + (float)(i + 1) / n * tarama;
                    float t = n == 1 ? 1f : (float)i / (n - 1);
                    int alfa = Math.Max(1, Math.Min(255, (int)Math.Round((0.04 + 0.50 * t * t) * 255)));
                    float parcaAcisi = (d1 - d0) + 0.25f;

                    kalem.Color = Color.FromArgb(alfa, Vurgu);
                    g.DrawArc(kalem, x, y, cap, cap, d0, parcaAcisi);
                }
            }

            float parlakAci = Math.Min(25f, tarama);
            using (var parlakKalem = new Pen(Color.FromArgb(245, BuzVurgu), 1.6f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                g.DrawArc(parlakKalem, x, y, cap, cap, ibreAci - parlakAci, parlakAci);
        }

        private static void CizIbre(Graphics g, float cx, float cy, float r, float aciDerece)
        {
            float basX = r * 0.30f;
            float bitX = r * 0.92f;

            using (var eskiDonusum = g.Transform)
            {
                g.TranslateTransform(cx, cy);
                g.RotateTransform(aciDerece);

                float[] kalinliklar = { 8.5f, 5.2f, 2.8f };
                int[] alfalar = { 36, 66, 112 };
                for (int i = 0; i < kalinliklar.Length; i++)
                {
                    using (var parlama = new Pen(Color.FromArgb(alfalar[i], 56, 152, 255), kalinliklar[i])
                    {
                        StartCap = LineCap.Round,
                        EndCap = LineCap.Round
                    })
                        g.DrawLine(parlama, basX, 0f, bitX, 0f);
                }

                using (var govde = new GraphicsPath())
                {
                    govde.AddPolygon(new[]
                    {
                        new PointF(basX, -1.5f),
                        new PointF(bitX, -0.5f),
                        new PointF(bitX, 0.5f),
                        new PointF(basX, 1.5f)
                    });
                    using (var ibreFirca = new LinearGradientBrush(new PointF(basX, 0f), new PointF(bitX, 0f), Color.Blue, Color.White))
                    {
                        ibreFirca.InterpolationColors = new ColorBlend
                        {
                            Colors = new[]
                            {
                                Color.FromArgb(15, 68, 168),
                                Color.FromArgb(59, 158, 255),
                                Color.FromArgb(230, 244, 255)
                            },
                            Positions = new[] { 0f, 0.88f, 1f }
                        };
                        g.FillPath(ibreFirca, govde);
                    }
                }

                g.Transform = eskiDonusum;
            }
        }

        private static void CizIcDiskVeCam(Graphics g, float cx, float cy, float r, Action icerikCiz)
        {
            float icR = r * 0.30f;
            using (var diskFirca = new SolidBrush(Color.FromArgb(5, 6, 8)))
            using (var diskKenar = new Pen(Color.FromArgb(26, 255, 255, 255), 1f))
            {
                g.FillEllipse(diskFirca, cx - icR, cy - icR, icR * 2f, icR * 2f);
                g.DrawEllipse(diskKenar, cx - icR, cy - icR, icR * 2f, icR * 2f);
            }

            icerikCiz();

            using (var eskiKirpma = g.Clip)
            using (var ustYarim = new GraphicsPath())
            {
                float camR = r - 1.5f;
                ustYarim.AddPie(cx - camR, cy - camR, camR * 2f, camR * 2f, 180f, 180f);
                g.SetClip(ustYarim, CombineMode.Intersect);

                var elipsKutu = new RectangleF(cx - r * 0.88f, cy - r * 0.34f - r * 0.54f, r * 1.76f, r * 1.08f);
                using (var camFirca = new LinearGradientBrush(new PointF(cx, cy - r), new PointF(cx, cy),
                    Color.FromArgb(15, 255, 255, 255), Color.FromArgb(0, 255, 255, 255)))
                    g.FillEllipse(camFirca, elipsKutu);

                g.Clip = eskiKirpma;
            }
        }

        private void CizDevirSaati(Graphics g, float cx, float cy, float r, double devir, double hiz)
        {
            CizKadranTabani(g, cx, cy, r);

            const float basAci = 135f;
            const float tarama = 270f;
            double kilitliDevir = Math.Max(0.0, Math.Min(MaksDevir, devir));
            float ibreAci = basAci + (float)(kilitliDevir / MaksDevir * tarama);

            CizIsikIzi(g, cx, cy, r, basAci, ibreAci);

            float yuksekR = r * 0.80f;
            float yuksekBas = basAci + 6f / 7f * tarama;
            float yuksekTarama = 1f / 7f * tarama;
            using (var yuksekYay = new Pen(Color.FromArgb(235, Vurgu), 3f))
                g.DrawArc(yuksekYay, cx - yuksekR, cy - yuksekR, yuksekR * 2f, yuksekR * 2f, yuksekBas, yuksekTarama);

            using (var anaCizgi = new Pen(Color.FromArgb(230, 235, 240, 248), 1.6f))
            using (var araCizgi = new Pen(Color.FromArgb(115, 235, 240, 248), 1f))
            using (var yuksekCizgiAna = new Pen(AcikVurgu, 1.6f))
            using (var yuksekCizgiAra = new Pen(AcikVurgu, 1f))
            using (var normalYazi = new SolidBrush(Color.FromArgb(242, 245, 250)))
            using (var yuksekYazi = new SolidBrush(EtiketVurgu))
            {
                for (int adim = 0; adim <= 14; adim++)
                {
                    double deger = adim * 0.5;
                    double rad = (basAci + deger / 7.0 * tarama) * Math.PI / 180.0;
                    float cos = (float)Math.Cos(rad);
                    float sin = (float)Math.Sin(rad);
                    bool ana = adim % 2 == 0;
                    bool yuksekBolge = deger >= 6.0;

                    float disR = r * 0.80f;
                    float icR = ana ? r * 0.70f : r * 0.75f;
                    var kalem = yuksekBolge ? (ana ? yuksekCizgiAna : yuksekCizgiAra) : (ana ? anaCizgi : araCizgi);
                    g.DrawLine(kalem, cx + cos * icR, cy + sin * icR, cx + cos * disR, cy + sin * disR);

                    if (ana)
                    {
                        float sayiR = r * 0.58f;
                        g.DrawString(((int)Math.Round(deger)).ToString(), fontDevirSayi, yuksekBolge ? yuksekYazi : normalYazi,
                            new PointF(cx + cos * sayiR, cy + sin * sayiR), merkezBicim);
                    }
                }
            }

            CizIbre(g, cx, cy, r, ibreAci);

            CizIcDiskVeCam(g, cx, cy, r, () =>
            {
                string vitesMetni = Vites(hiz).ToString();
                float genD = g.MeasureString("D", fontVites, PointF.Empty, tipografikBicim).Width;
                float genV = g.MeasureString(vitesMetni, fontVites, PointF.Empty, tipografikBicim).Width;
                float basX = cx - (genD + genV) / 2f;

                using (var vurguFirca = new SolidBrush(AcikVurgu))
                    g.DrawString("D", fontVites, vurguFirca, new PointF(basX, cy - 3f), tipografikBicim);
                g.DrawString(vitesMetni, fontVites, Brushes.White, new PointF(basX + genD, cy - 3f), tipografikBicim);

                using (var birimFirca = new SolidBrush(Color.FromArgb(160, 172, 190)))
                    g.DrawString("1/min x1000", fontBirimDevir, birimFirca, new PointF(cx, cy + 9.5f), merkezBicim);
            });
        }

        private void CizHizGostergesi(Graphics g, float cx, float cy, float r, double hiz)
        {
            CizKadranTabani(g, cx, cy, r);

            const float basAci = 135f;
            const float tarama = 270f;
            double kilitliHiz = Math.Max(0.0, Math.Min(MaksHiz, hiz));
            float ibreAci = basAci + (float)(kilitliHiz / MaksHiz * tarama);

            CizIsikIzi(g, cx, cy, r, basAci, ibreAci);

            using (var anaCizgi = new Pen(Color.FromArgb(230, 235, 240, 248), 1.6f))
            using (var araCizgi = new Pen(Color.FromArgb(115, 235, 240, 248), 1f))
            using (var normalYazi = new SolidBrush(Color.FromArgb(242, 245, 250)))
            {
                for (int deger = 0; deger <= MaksHiz; deger += 10)
                {
                    double rad = (basAci + (double)deger / MaksHiz * tarama) * Math.PI / 180.0;
                    float cos = (float)Math.Cos(rad);
                    float sin = (float)Math.Sin(rad);
                    bool ana = deger % 20 == 0;

                    float disR = r * 0.80f;
                    float icR = ana ? r * 0.71f : r * 0.755f;
                    g.DrawLine(ana ? anaCizgi : araCizgi, cx + cos * icR, cy + sin * icR, cx + cos * disR, cy + sin * disR);

                    if (ana)
                    {
                        float sayiR = r * 0.60f;
                        g.DrawString(deger.ToString(), fontHizSayi, normalYazi,
                            new PointF(cx + cos * sayiR, cy + sin * sayiR), merkezBicim);
                    }
                }
            }

            CizIbre(g, cx, cy, r, ibreAci);

            CizIcDiskVeCam(g, cx, cy, r, () =>
            {
                g.DrawString(((int)Math.Round(kilitliHiz)).ToString(), fontHizOku, Brushes.White, new PointF(cx, cy - 3f), merkezBicim);
                using (var birimFirca = new SolidBrush(Color.FromArgb(160, 172, 190)))
                    g.DrawString("km/h", fontBirimHiz, birimFirca, new PointF(cx, cy + 12f), merkezBicim);
            });
        }

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr pencere, int ozellik, ref int deger, int boyut);
    }
}
