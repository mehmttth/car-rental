using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace arackiralamaotomasyonu
{
    /// <summary>DriveFlow mavi-beyaz paleti. Tasarım tuvalindeki "Renk ve yazı rehberi" ile aynı değerler.</summary>
    internal static class Tema
    {
        internal static readonly Color Lacivert = Color.FromArgb(10, 37, 64);      // menü, başlık
        internal static readonly Color Mavi = Color.FromArgb(24, 89, 214);         // birincil
        internal static readonly Color KoyuMavi = Color.FromArgb(15, 68, 168);     // üzerine gelme, bağlantı
        internal static readonly Color AcikMavi = Color.FromArgb(141, 180, 242);   // grafik vurgusu
        internal static readonly Color BuzMavisi = Color.FromArgb(238, 244, 253);  // hafif zemin
        internal static readonly Color Zemin = Color.FromArgb(244, 247, 252);      // sayfa arka planı
        internal static readonly Color Cizgi = Color.FromArgb(220, 229, 242);      // kenarlık
        internal static readonly Color GirdiCizgisi = Color.FromArgb(196, 211, 234);
        internal static readonly Color Murekkep = Color.FromArgb(15, 27, 45);      // metin
        internal static readonly Color Soluk = Color.FromArgb(77, 93, 117);        // ikincil metin
        internal static readonly Color MenuMetni = Color.FromArgb(214, 226, 243);
        internal static readonly Color Kehribar = Color.FromArgb(245, 165, 36);    // uyarı
        internal static readonly Color KehribarZemin = Color.FromArgb(253, 235, 200);
        internal static readonly Color KehribarMetin = Color.FromArgb(122, 74, 0);
        internal static readonly Color MusaitZemin = Color.FromArgb(220, 233, 253);
        internal static readonly Color Odak = Color.FromArgb(156, 192, 245);

        internal static GraphicsPath YuvarlakYol(RectangleF alan, float yaricap)
        {
            var yol = new GraphicsPath();
            float cap = Math.Max(0, Math.Min(yaricap * 2, Math.Min(alan.Width, alan.Height)));
            if (cap < 1)
            {
                yol.AddRectangle(alan);
                return yol;
            }
            yol.AddArc(alan.X, alan.Y, cap, cap, 180, 90);
            yol.AddArc(alan.Right - cap, alan.Y, cap, cap, 270, 90);
            yol.AddArc(alan.Right - cap, alan.Bottom - cap, cap, cap, 0, 90);
            yol.AddArc(alan.X, alan.Bottom - cap, cap, cap, 90, 90);
            yol.CloseFigure();
            return yol;
        }

        /// <summary>Saydam olmayan ilk üst kontrolün arka plan rengini bulur (köşelerin dışını boyamak için).</summary>
        internal static Color DisZemin(Control kontrol)
        {
            for (var ust = kontrol?.Parent; ust != null; ust = ust.Parent)
                if (ust.BackColor.A == 255) return ust.BackColor;
            return Zemin;
        }

        internal static void CiftTamponla(Control kontrol)
        {
            typeof(Control).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                ?.SetValue(kontrol, true, null);
        }

        /// <summary>Çerçeveli metin kutusunda odak gelince kenarı maviye çevirir; çerçeveye tıklamak kutuya odaklar.</summary>
        internal static void GirdiOdagi(YuvarlakPanel kutu, Control girdi)
        {
            girdi.Enter += (gonderen, e) => kutu.KenarRengi = Mavi;
            girdi.Leave += (gonderen, e) => kutu.KenarRengi = GirdiCizgisi;
            kutu.Click += (gonderen, e) => girdi.Focus();
            kutu.Cursor = Cursors.IBeam;
        }

        /// <summary>Grafiği sade, beyaz zeminli ve ince kılavuz çizgili hale getirir; tek bir ChartArea ekler.</summary>
        internal static void GrafikHazirla(System.Windows.Forms.DataVisualization.Charting.Chart grafik)
        {
            grafik.ChartAreas.Clear();
            grafik.Series.Clear();
            grafik.Legends.Clear();
            grafik.BackColor = Color.White;
            grafik.AntiAliasing = System.Windows.Forms.DataVisualization.Charting.AntiAliasingStyles.All;
            grafik.TextAntiAliasingQuality = System.Windows.Forms.DataVisualization.Charting.TextAntiAliasingQuality.High;
            var alan = new System.Windows.Forms.DataVisualization.Charting.ChartArea("ana") { BackColor = Color.White };
            var yaziTipi = new Font("Segoe UI", 9F);
            foreach (var eksen in new[] { alan.AxisX, alan.AxisY })
            {
                eksen.LabelStyle.Font = yaziTipi;
                eksen.LabelStyle.ForeColor = Soluk;
                eksen.MajorTickMark.Enabled = false;
                eksen.LineColor = Cizgi;
            }
            alan.AxisX.MajorGrid.Enabled = false;
            alan.AxisX.Interval = 1;
            alan.AxisY.LineWidth = 0;
            alan.AxisY.MajorGrid.LineColor = Color.FromArgb(227, 235, 247);
            alan.AxisY.MajorGrid.LineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Dash;
            grafik.ChartAreas.Add(alan);
        }

        /// <summary>
        /// Klasik çerçeveli metin kutularını giriş ekranındaki gibi yuvarlak çerçeveli kutulara sarar.
        /// Kutunun konumu, boyutu, sekme sırası ve sabitleme (Anchor) ayarı korunur.
        /// </summary>
        internal static void GirdileriYuvarla(Control kok)
        {
            foreach (Control cocuk in kok.Controls.Cast<Control>().ToArray())
            {
                // Yalnızca tek başına bir YuvarlakPanel'e sarılmış kutu atlanır; kart içindeki diğer kutular da sarılır.
                if (cocuk is TextBox metin && metin.BorderStyle != BorderStyle.None &&
                    !(metin.Parent is YuvarlakPanel sarici && sarici.Controls.Count == 1))
                    MetinKutusunuSar(metin);
                else if (cocuk is NumericUpDown sayi && sayi.BorderStyle != BorderStyle.None)
                    SayiKutusunuSar(sayi);
                else if (cocuk is ComboBox || cocuk is DateTimePicker)
                    TemaSecimKutusu.Bagla(cocuk);
                else if (!(cocuk is YuvarlakPanel kutu && kutu.Controls.Count == 1 && kutu.Controls[0] is TextBox))
                    GirdileriYuvarla(cocuk);
            }
        }

        private static void MetinKutusunuSar(TextBox metin)
        {
            var ust = metin.Parent;
            int sira = ust.Controls.GetChildIndex(metin);
            var kutu = new YuvarlakPanel
            {
                Bounds = metin.Bounds, Anchor = metin.Anchor, Dock = metin.Dock, TabIndex = metin.TabIndex,
                BackColor = metin.BackColor, KenarRengi = GirdiCizgisi, Yaricap = 8, Name = metin.Name + "Kutu"
            };
            ust.Controls.Add(kutu);
            ust.Controls.SetChildIndex(kutu, sira);
            metin.Parent = kutu;
            metin.BorderStyle = BorderStyle.None;
            metin.Dock = DockStyle.None;
            if (metin.Multiline)
            {
                kutu.Padding = new Padding(8, 6, 4, 6);
                metin.Dock = DockStyle.Fill;
            }
            else
            {
                metin.Anchor = AnchorStyles.Left | AnchorStyles.Right;
                metin.Bounds = new Rectangle(10, Math.Max(1, (kutu.Height - metin.Height) / 2), Math.Max(10, kutu.Width - 20), metin.Height);
            }
            metin.TabIndex = 0;
            if (!metin.ReadOnly) GirdiOdagi(kutu, metin);
        }

        /// <summary>Sayı kutusunu metin kutularıyla aynı yuvarlak çerçeveye alır; artırma/azaltma okları korunur.</summary>
        private static void SayiKutusunuSar(NumericUpDown sayi)
        {
            var ust = sayi.Parent;
            int sira = ust.Controls.GetChildIndex(sayi);
            var kutu = new YuvarlakPanel
            {
                Bounds = new Rectangle(sayi.Left, sayi.Top, sayi.Width, Math.Max(sayi.Height, 30)),
                Anchor = sayi.Anchor, TabIndex = sayi.TabIndex, BackColor = Color.White,
                KenarRengi = GirdiCizgisi, Yaricap = 8, Name = sayi.Name + "Kutu"
            };
            ust.Controls.Add(kutu);
            ust.Controls.SetChildIndex(kutu, sira);
            sayi.Parent = kutu;
            sayi.BorderStyle = BorderStyle.None;
            sayi.BackColor = Color.White;
            sayi.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            sayi.Bounds = new Rectangle(8, Math.Max(1, (kutu.Height - sayi.Height) / 2), Math.Max(10, kutu.Width - 12), sayi.Height);
            sayi.TabIndex = 0;
            if (sayi.Enabled) GirdiOdagi(kutu, sayi);
            // Fare basılıyken yapılan seçim, imleç hareketiyle değişebilir.
            // İlk tıklamanın bitmesini bekle, sonraki tıklamalarda imleci serbest bırak.
            bool ilkTiklama = false;
            sayi.Enter += (gonderen, e) =>
            {
                ilkTiklama = Control.MouseButtons == MouseButtons.Left;
                if (!ilkTiklama) sayi.Select(0, sayi.Text.Length);
            };
            sayi.MouseUp += (gonderen, e) =>
            {
                if (!ilkTiklama || e.Button != MouseButtons.Left) return;
                ilkTiklama = false;
                sayi.Select(0, sayi.Text.Length);
            };
            sayi.Leave += (gonderen, e) => ilkTiklama = false;
        }

        /// <summary>Tabloları paletle uyumlu hale getirir: düz başlık, ince çizgiler, mavi seçim.</summary>
        internal static void TabloyuBicimlendir(DataGridView tablo)
        {
            tablo.BorderStyle = BorderStyle.None;
            tablo.BackgroundColor = Color.White;
            tablo.GridColor = Color.FromArgb(234, 240, 248);
            tablo.EnableHeadersVisualStyles = false;
            tablo.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            tablo.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            tablo.ColumnHeadersDefaultCellStyle.BackColor = Lacivert;
            tablo.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            tablo.ColumnHeadersDefaultCellStyle.SelectionBackColor = Lacivert;
            tablo.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            tablo.ColumnHeadersDefaultCellStyle.Padding = new Padding(4, 0, 2, 0);
            tablo.DefaultCellStyle.BackColor = Color.White;
            tablo.DefaultCellStyle.ForeColor = Murekkep;
            tablo.DefaultCellStyle.SelectionBackColor = MusaitZemin;
            tablo.DefaultCellStyle.SelectionForeColor = Lacivert;
            tablo.DefaultCellStyle.Padding = new Padding(4, 0, 2, 0);
            tablo.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 251, 254);
            tablo.RowHeadersVisible = false;
        }

        internal static void TablolariBicimlendir(Control kok)
        {
            if (kok is DataGridView tablo) TabloyuBicimlendir(tablo);
            foreach (Control cocuk in kok.Controls) TablolariBicimlendir(cocuk);
        }
    }

    /// <summary>Yuvarlak köşeli, ince kenarlıklı kart paneli.</summary>
    [ToolboxItem(true)]
    public class YuvarlakPanel : Panel
    {
        private int yaricap = 14;
        private Color kenarRengi = Color.FromArgb(220, 229, 242);

        public YuvarlakPanel()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            BackColor = Color.White;
        }

        [DefaultValue(14), Category("Görünüm")]
        public int Yaricap { get => yaricap; set { yaricap = Math.Max(0, value); Invalidate(); } }

        [Category("Görünüm")]
        public Color KenarRengi { get => kenarRengi; set { kenarRengi = value; Invalidate(); } }
        private bool ShouldSerializeKenarRengi() => kenarRengi != Color.FromArgb(220, 229, 242);
        private void ResetKenarRengi() => KenarRengi = Color.FromArgb(220, 229, 242);

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Tema.DisZemin(this));
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var alan = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            using (var yol = Tema.YuvarlakYol(alan, yaricap))
            using (var firca = new SolidBrush(BackColor))
            {
                g.FillPath(firca, yol);
                if (kenarRengi.A > 0 && kenarRengi != BackColor)
                    using (var kalem = new Pen(kenarRengi)) g.DrawPath(kalem, yol);
            }
        }
    }

    /// <summary>Arka plan görselini kırpmadan doldurarak (cover) çizen panel; giriş ve kayıt ekranındaki fotoğraf için.</summary>
    [ToolboxItem(true)]
    public class KapakPanel : Panel
    {
        private float odakY = 0.62f;

        public KapakPanel()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
        }

        [DefaultValue(0.62f), Category("Görünüm"), Description("Görsel kırpılırken dikeyde odaklanılacak nokta (0 üst, 1 alt).")]
        public float OdakY { get => odakY; set { odakY = Math.Max(0, Math.Min(1, value)); Invalidate(); } }

        private int yaricap;
        [DefaultValue(0), Category("Görünüm")]
        public int Yaricap { get => yaricap; set { yaricap = Math.Max(0, value); Invalidate(); } }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(yaricap > 0 ? Tema.DisZemin(this) : BackColor);
            var gorsel = BackgroundImage;
            if (Width <= 0 || Height <= 0) return;
            if (yaricap > 0)
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (var yol = Tema.YuvarlakYol(new RectangleF(0, 0, Width, Height), yaricap))
                {
                    using (var firca = new SolidBrush(BackColor)) g.FillPath(firca, yol);
                    g.SetClip(yol);
                }
            }
            if (gorsel == null) return;
            float oran = Math.Max(Width / (float)gorsel.Width, Height / (float)gorsel.Height);
            float genislik = Width / oran, yukseklik = Height / oran;
            var kaynak = new RectangleF((gorsel.Width - genislik) / 2, (gorsel.Height - yukseklik) * odakY, genislik, yukseklik);
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.DrawImage(gorsel, new RectangleF(0, 0, Width, Height), kaynak, GraphicsUnit.Pixel);
        }
    }

    /// <summary>Görseli kutuyu kırpmadan dolduracak şekilde (cover) çizen, üst köşeleri yuvarlak resim kutusu; katalog kartları için.</summary>
    [ToolboxItem(true)]
    public class KapakResim : PictureBox
    {
        private int ustYaricap = 14;

        public KapakResim()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
        }

        [DefaultValue(14), Category("Görünüm")]
        public int UstYaricap { get => ustYaricap; set { ustYaricap = Math.Max(0, value); Invalidate(); } }

        protected override void OnPaintBackground(PaintEventArgs e) { }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Tema.DisZemin(this));
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float cap = Math.Min(ustYaricap * 2, Math.Min(Width, Height));
            using (var yol = new GraphicsPath())
            {
                if (cap >= 1)
                {
                    yol.AddArc(0, 0, cap, cap, 180, 90);
                    yol.AddArc(Width - cap, 0, cap, cap, 270, 90);
                }
                else yol.AddLine(0, 0, Width, 0);
                yol.AddLine(Width, Height, 0, Height);
                yol.CloseFigure();
                using (var firca = new SolidBrush(BackColor)) g.FillPath(firca, yol);
                var gorsel = Image;
                if (gorsel == null || Width <= 0 || Height <= 0) return;
                g.SetClip(yol);
                float oran = Math.Max(Width / (float)gorsel.Width, Height / (float)gorsel.Height);
                float genislik = Width / oran, yukseklik = Height / oran;
                var kaynak = new RectangleF((gorsel.Width - genislik) / 2, (gorsel.Height - yukseklik) / 2, genislik, yukseklik);
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.DrawImage(gorsel, new RectangleF(0, 0, Width, Height), kaynak, GraphicsUnit.Pixel);
            }
        }
    }

    /// <summary>Yuvarlak köşeli, kenar yumuşatmalı düz düğme. Renkleri BackColor, ForeColor ve FlatAppearance.BorderColor'dan alır.</summary>
    [ToolboxItem(true)]
    public class YuvarlakDugme : Button
    {
        private int yaricap = 10;
        private bool basili;

        public YuvarlakDugme()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            FlatStyle = FlatStyle.Flat;
            Cursor = Cursors.Hand;
        }

        [DefaultValue(10), Category("Görünüm")]
        public int Yaricap { get => yaricap; set { yaricap = Math.Max(0, value); Invalidate(); } }

        private IkonTuru ikon;
        private bool sadeceIkon;

        [DefaultValue(IkonTuru.Yok), Category("Görünüm"), Description("Metnin solunda gösterilecek ikon.")]
        public IkonTuru Ikon { get => ikon; set { ikon = value; Invalidate(); } }

        [DefaultValue(false), Category("Görünüm"), Description("Metni gizleyip yalnızca ikonu ortada gösterir (daraltılmış menü).")]
        public bool SadeceIkon { get => sadeceIkon; set { sadeceIkon = value; Invalidate(); } }

        private int rozet;

        /// <summary>İkonun köşesinde gösterilen sayı (ör. onay bekleyen talepler); 0 ise çizilmez.</summary>
        [DefaultValue(0), Category("Görünüm")]
        public int Rozet
        {
            get => rozet;
            set
            {
                if (rozet == value) return;
                rozet = value;
                AccessibleDescription = value > 0 ? value + " bekleyen" : null;
                Invalidate();
            }
        }

        /// <summary>Rozeti ikonun sağ üst köşesine çizer; sayı büyüdükçe sola uzar, yazının üstüne binmez.</summary>
        private void RozetCiz(Graphics g, float ikonSagi, Color zemin)
        {
            if (rozet <= 0) return;
            string sayi = rozet > 99 ? "99+" : rozet.ToString();
            using (var yaziTipi = new Font("Segoe UI", 7F, FontStyle.Bold))
            {
                var olcu = TextRenderer.MeasureText(sayi, yaziTipi, Size.Empty, TextFormatFlags.NoPadding);
                int yukseklik = olcu.Height + 1, genislik = Math.Max(yukseklik, olcu.Width + 6);
                var alan = new Rectangle((int)ikonSagi + 6 - genislik, 4, genislik, yukseklik);
                using (var yol = Tema.YuvarlakYol(alan, yukseklik / 2f))
                using (var firca = new SolidBrush(Tema.Kehribar))
                using (var halka = new Pen(zemin, 3))
                {
                    g.DrawPath(halka, yol);
                    g.FillPath(firca, yol);
                }
                TextRenderer.DrawText(g, sayi, yaziTipi, alan, Tema.Murekkep,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }
        }

        private bool daireKesimi;

        /// <summary>
        /// Düğme tam daire olarak kesilir: dairenin dışı hiç boyanmaz, altta kalan denetim (ör. profil resmi) görünür.
        /// Başka bir denetimin üstüne binen yuvarlak düğmeler için; kenarında beyaz bir halka çizilir.
        /// </summary>
        [DefaultValue(false), Category("Görünüm")]
        public bool DaireKesimi { get => daireKesimi; set { daireKesimi = value; BolgeyiGuncelle(); Invalidate(); } }

        private void BolgeyiGuncelle()
        {
            var eski = Region;
            if (daireKesimi && Width > 0 && Height > 0)
            {
                using (var yol = new GraphicsPath())
                {
                    yol.AddEllipse(0, 0, Width, Height);
                    Region = new Region(yol);
                }
            }
            else Region = null;
            eski?.Dispose();
        }

        protected override void OnSizeChanged(EventArgs e) { base.OnSizeChanged(e); if (daireKesimi) BolgeyiGuncelle(); }

        protected override void OnMouseDown(MouseEventArgs e) { basili = e.Button == MouseButtons.Left; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { basili = false; Invalidate(); base.OnMouseUp(e); }
        protected override void OnMouseLeave(EventArgs e) { basili = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Tema.DisZemin(this));
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color dolgu = BackColor.A == 0 ? Tema.DisZemin(this) : BackColor;
            Color yazi = ForeColor;
            if (!Enabled)
            {
                dolgu = Motion.Blend(dolgu, Color.White, 0.45);
                yazi = Motion.Blend(yazi, Color.White, 0.5);
            }
            else if (basili) dolgu = Motion.Blend(dolgu, Color.FromArgb(10, 37, 64), 0.12);

            var alan = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            using (var yol = Tema.YuvarlakYol(alan, yaricap))
            {
                using (var firca = new SolidBrush(dolgu)) g.FillPath(firca, yol);
                if (daireKesimi)
                    using (var halka = new Pen(Color.White, 3)) g.DrawEllipse(halka, 1.5f, 1.5f, Width - 3f, Height - 3f);
                Color kenar = FlatAppearance.BorderColor;
                // Yalnızca açık renkli kenarlıklar çizilir (ikincil beyaz düğmeler); koyu düğmelerde kenar dolguyla aynıdır
                // ve üzerine gelme animasyonu sırasında eski renkte görünmemesi gerekir.
                if (FlatAppearance.BorderSize > 0 && !kenar.IsEmpty && kenar.A > 0 && kenar.GetBrightness() > 0.75f &&
                    kenar.ToArgb() != BackColor.ToArgb())
                    using (var kalem = new Pen(kenar)) g.DrawPath(kalem, yol);
            }

            if (Focused && ShowFocusCues)
            {
                var odak = new RectangleF(2.5f, 2.5f, Width - 5.5f, Height - 5.5f);
                using (var yol = Tema.YuvarlakYol(odak, Math.Max(0, yaricap - 2)))
                using (var kalem = new Pen(Tema.Odak, 2)) g.DrawPath(kalem, yol);
            }

            bool ikonVar = ikon != IkonTuru.Yok && Ikonlar.Kullanilabilir;
            float ikonBoyutu = Math.Max(14, Font.Size * 1.55f);
            if (ikonVar && (sadeceIkon || string.IsNullOrEmpty(Text)))
            {
                Ikonlar.Ciz(g, ikon, new RectangleF(0, 0, Width, Height), yazi, ikonBoyutu);
                RozetCiz(g, (Width + ikonBoyutu) / 2, dolgu);
                return;
            }

            var bayraklar = TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter;
            if (!UseMnemonic) bayraklar |= TextFormatFlags.NoPrefix;
            int kenarBosluk = Math.Max(8, Padding.Left);
            var metinAlani = Rectangle.Inflate(ClientRectangle, -kenarBosluk, 0);
            if (!ikonVar)
            {
                TextRenderer.DrawText(g, Text, Font, metinAlani, yazi, bayraklar | Hizala(TextAlign));
                return;
            }

            // İkon + metin bir grup olarak hizalanır: sola, ortaya veya sağa.
            const int aralik = 8;
            int ikonGenisligi = (int)Math.Ceiling(ikonBoyutu);
            // Ölçüm çizim bağlamından bağımsız yapılır; ekran dışı çizimlerde (DrawToBitmap) bağlam farklı ölçebiliyor.
            int metinGenisligi = TextRenderer.MeasureText(Text, Font, Size.Empty,
                TextFormatFlags.SingleLine | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix).Width + 2;
            var yatay = Hizala(TextAlign) & (TextFormatFlags.HorizontalCenter | TextFormatFlags.Right);
            if (yatay == 0) metinAlani = new Rectangle(metinAlani.Left, 0, Width - metinAlani.Left - 6, Height); // sola hizada sağ boşluk dar
            int toplam = Math.Min(metinAlani.Width, ikonGenisligi + aralik + metinGenisligi);
            int baslangic = yatay == TextFormatFlags.Left ? metinAlani.Left
                : yatay == TextFormatFlags.Right ? metinAlani.Right - toplam
                : metinAlani.Left + (metinAlani.Width - toplam) / 2;
            Ikonlar.Ciz(g, ikon, new RectangleF(baslangic, 0, ikonGenisligi, Height), yazi, ikonBoyutu);
            var yaziAlani = new Rectangle(baslangic + ikonGenisligi + aralik, 0, Math.Max(1, metinAlani.Right - (baslangic + ikonGenisligi + aralik)), Height);
            TextRenderer.DrawText(g, Text, Font, yaziAlani, yazi, bayraklar | TextFormatFlags.Left);
            RozetCiz(g, baslangic + ikonGenisligi, dolgu);
        }

        private static TextFormatFlags Hizala(ContentAlignment hiza)
        {
            TextFormatFlags yatay = TextFormatFlags.HorizontalCenter;
            if (hiza == ContentAlignment.TopLeft || hiza == ContentAlignment.MiddleLeft || hiza == ContentAlignment.BottomLeft) yatay = TextFormatFlags.Left;
            if (hiza == ContentAlignment.TopRight || hiza == ContentAlignment.MiddleRight || hiza == ContentAlignment.BottomRight) yatay = TextFormatFlags.Right;
            return yatay | TextFormatFlags.VerticalCenter;
        }
    }

    /// <summary>Canlı parola gücü çubuğu ve kural listesi. Yalnızca Guncelle çağrıldığında yeniden çizilir.</summary>
    internal sealed class ParolaGucuPaneli : Control
    {
        private static readonly Color Kirmizi = Color.FromArgb(220, 38, 38);
        private static readonly Color Kehribar = Color.FromArgb(245, 158, 11);
        private static readonly Color Yesil = Color.FromArgb(22, 163, 74);
        private static readonly Color PasifMetin = Color.FromArgb(100, 116, 139);
        private static readonly Color BosCubuk = Color.FromArgb(226, 232, 240);

        private readonly Font etiketYazi;
        private readonly Font kuralYazi;
        private ParolaDurumu durum = RentalStore.EvaluatePassword("");
        private string sonParola = "";
        private string sonTekrar;

        internal ParolaGucuPaneli()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            TabStop = false;
            Height = 60;
            etiketYazi = new Font("Segoe UI", 8.25F, FontStyle.Bold);
            kuralYazi = new Font("Segoe UI", 8.25F, FontStyle.Regular);
        }

        internal void Guncelle(string parola, string tekrar = null)
        {
            parola = parola ?? "";
            if (string.Equals(parola, sonParola, StringComparison.Ordinal) &&
                string.Equals(tekrar, sonTekrar, StringComparison.Ordinal))
                return;
            sonParola = parola;
            sonTekrar = tekrar;
            durum = RentalStore.EvaluatePassword(parola);
            Invalidate();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                etiketYazi.Dispose();
                kuralYazi.Dispose();
            }
            base.Dispose(disposing);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Tema.DisZemin(this));
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color aktifRenk = BosCubuk;
            string seviyeMetni = "";
            int doluSegment = 0;

            if (!durum.BosMu)
            {
                if (!durum.BoslukYok || durum.Puan <= 1)
                {
                    aktifRenk = Kirmizi;
                    seviyeMetni = "Zayıf";
                    doluSegment = durum.BoslukYok ? 1 : 0;
                }
                else if (durum.Puan == 2)
                {
                    aktifRenk = Kehribar;
                    seviyeMetni = "Orta";
                    doluSegment = 2;
                }
                else if (durum.Puan == 3)
                {
                    aktifRenk = Tema.Mavi;
                    seviyeMetni = "İyi";
                    doluSegment = 3;
                }
                else
                {
                    aktifRenk = Yesil;
                    seviyeMetni = "Güçlü";
                    doluSegment = 4;
                }
            }

            const int etiketGenislik = 56;
            const int cubukBosluk = 5;
            int cubukToplamGenislik = Math.Max(40, Width - etiketGenislik - 8);
            float segmentGenislik = (cubukToplamGenislik - cubukBosluk * 3) / 4f;
            const float cubukY = 4.5f;
            const float cubukYukseklik = 5.5f;

            using (var bosFirca = new SolidBrush(BosCubuk))
            using (var aktifFirca = new SolidBrush(aktifRenk))
            {
                for (int i = 0; i < 4; i++)
                {
                    float x = i * (segmentGenislik + cubukBosluk);
                    var parca = new RectangleF(x, cubukY, segmentGenislik, cubukYukseklik);
                    using (var yol = Tema.YuvarlakYol(parca, 2.5f))
                        g.FillPath(i < doluSegment ? aktifFirca : bosFirca, yol);
                }
            }

            if (seviyeMetni.Length > 0)
            {
                var seviyeAlani = new Rectangle(Width - etiketGenislik, 0, etiketGenislik, 15);
                TextRenderer.DrawText(g, seviyeMetni, etiketYazi, seviyeAlani, aktifRenk,
                    TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding);
            }

            int sutunGenislik = Math.Max(60, Width / 2);
            KuralCiz(g, 0, 17, sutunGenislik - 4, "8+ karakter", durum.UzunlukTamam);
            KuralCiz(g, sutunGenislik, 17, Width - sutunGenislik, "Büyük ve küçük harf", durum.BuyukHarfVar && durum.KucukHarfVar);
            KuralCiz(g, 0, 32, sutunGenislik - 4, "En az 1 rakam", durum.RakamVar);
            KuralCiz(g, sutunGenislik, 32, Width - sutunGenislik, "Özel karakter (!@#…)", durum.OzelKarakterVar);

            string ipucu = null;
            Color ipucuRengi = PasifMetin;
            if (!durum.BoslukYok)
            {
                ipucu = "Boşluk kullanılamaz";
                ipucuRengi = Kirmizi;
            }
            else if (!string.IsNullOrEmpty(sonTekrar))
            {
                bool eslesiyor = string.Equals(sonParola, sonTekrar, StringComparison.Ordinal);
                ipucu = eslesiyor ? "Parolalar eşleşiyor" : "Parolalar eşleşmiyor";
                ipucuRengi = eslesiyor ? Yesil : Kirmizi;
            }

            if (ipucu != null)
            {
                var ipucuAlani = new Rectangle(0, 46, Width, 14);
                TextRenderer.DrawText(g, ipucu, etiketYazi, ipucuAlani, ipucuRengi,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis);
            }
        }

        private void KuralCiz(Graphics g, int x, int y, int genislik, string metin, bool tamam)
        {
            Color renk = tamam ? Yesil : PasifMetin;
            string onEk = tamam ? "✓ " : "• ";
            var alan = new Rectangle(x, y, Math.Max(1, genislik), 15);
            TextRenderer.DrawText(g, onEk + metin, kuralYazi, alan, renk,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis);
        }
    }
}
