using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Linq;
using System.Windows.Forms;

namespace arackiralamaotomasyonu
{
    /// <summary>Arayüzde kullanılan ikonlar. Windows'un ikon yazı tipiyle (Segoe Fluent Icons / Segoe MDL2 Assets) çizilir.</summary>
    public enum IkonTuru
    {
        Yok, Menu, AnaSayfa, Pano, Arac, Takvim, Liste, Kisiler, Kisi, KisiEkle, Rapor, Cikis, Giris,
        Geri, Ileri, Sol, Sag, Kaydet, Onay, Tamam, Iptal, Sil, Duzenle, Ekle, Filtre, Ara, Yazdir, Indir,
        Odeme, Para, Anahtar, Kilit, Bakim, Gecmis, Bilgi, Goz, Saat, Teslim, IadeAl, Fotograf, Uyari, Konum,
        PencereKucult, PencereBuyut, PencereEskiBoyut, PencereKapat
    }

    internal static class Ikonlar
    {
        private static readonly Dictionary<IkonTuru, char> karakterler = new Dictionary<IkonTuru, char>
        {
            [IkonTuru.Menu] = '', [IkonTuru.AnaSayfa] = '', [IkonTuru.Pano] = '', [IkonTuru.Arac] = '',
            [IkonTuru.Takvim] = '', [IkonTuru.Liste] = '', [IkonTuru.Kisiler] = '', [IkonTuru.Kisi] = '',
            [IkonTuru.KisiEkle] = '', [IkonTuru.Rapor] = '', [IkonTuru.Cikis] = '', [IkonTuru.Giris] = '',
            [IkonTuru.Geri] = '', [IkonTuru.Ileri] = '', [IkonTuru.Sol] = '', [IkonTuru.Sag] = '',
            [IkonTuru.Kaydet] = '', [IkonTuru.Onay] = '', [IkonTuru.Tamam] = '', [IkonTuru.Iptal] = '',
            [IkonTuru.Sil] = '', [IkonTuru.Duzenle] = '', [IkonTuru.Ekle] = '', [IkonTuru.Filtre] = '',
            [IkonTuru.Ara] = '', [IkonTuru.Yazdir] = '', [IkonTuru.Indir] = '', [IkonTuru.Odeme] = '',
            [IkonTuru.Para] = '', [IkonTuru.Anahtar] = '', [IkonTuru.Kilit] = '', [IkonTuru.Bakim] = '',
            [IkonTuru.Gecmis] = '', [IkonTuru.Bilgi] = '', [IkonTuru.Goz] = '', [IkonTuru.Saat] = '',
            [IkonTuru.Teslim] = '', [IkonTuru.IadeAl] = '', [IkonTuru.Fotograf] = '', [IkonTuru.Uyari] = '',
            [IkonTuru.Konum] = '',
            [IkonTuru.PencereKucult] = '', [IkonTuru.PencereBuyut] = '', [IkonTuru.PencereEskiBoyut] = '',
            [IkonTuru.PencereKapat] = '',
        };

        private static readonly string aile = YaziTipiAilesi();
        private static readonly Dictionary<float, Font> yaziTipleri = new Dictionary<float, Font>();

        private static string YaziTipiAilesi()
        {
            using (var kurulu = new InstalledFontCollection())
            {
                var adlar = kurulu.Families.Select(a => a.Name).ToList();
                if (adlar.Contains("Segoe Fluent Icons")) return "Segoe Fluent Icons";
                if (adlar.Contains("Segoe MDL2 Assets")) return "Segoe MDL2 Assets";
            }
            return null;
        }

        internal static bool Kullanilabilir => aile != null;

        private static Font YaziTipi(float boyut)
        {
            boyut = (float)Math.Round(boyut * 2) / 2;
            if (!yaziTipleri.TryGetValue(boyut, out var yaziTipi))
                yaziTipleri[boyut] = yaziTipi = new Font(aile, boyut, GraphicsUnit.Pixel);
            return yaziTipi;
        }

        /// <summary>İkonu verilen alanın ortasına çizer. boyut piksel cinsindendir.</summary>
        internal static void Ciz(Graphics g, IkonTuru ikon, RectangleF alan, Color renk, float boyut)
        {
            if (ikon == IkonTuru.Yok || aile == null || !karakterler.TryGetValue(ikon, out char karakter)) return;
            var eski = g.TextRenderingHint;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            using (var bicim = new StringFormat(StringFormat.GenericTypographic)
                   { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            using (var firca = new SolidBrush(renk))
                g.DrawString(karakter.ToString(), YaziTipi(boyut), firca, alan, bicim);
            g.TextRenderingHint = eski;
        }
    }

    /// <summary>Yuvarlak köşeli zemin üzerinde ortalanmış ikon; gösterge kartlarında kullanılır.</summary>
    [ToolboxItem(true)]
    public class IkonKutusu : Control
    {
        private IkonTuru ikon = IkonTuru.Bilgi;
        private int yaricap = 12;

        public IkonKutusu()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.FromArgb(238, 244, 253);
            ForeColor = Color.FromArgb(24, 89, 214);
            Size = new Size(48, 48);
            TabStop = false;
        }

        [DefaultValue(IkonTuru.Bilgi), Category("Görünüm")]
        public IkonTuru Ikon { get => ikon; set { ikon = value; Invalidate(); } }

        [DefaultValue(12), Category("Görünüm")]
        public int Yaricap { get => yaricap; set { yaricap = Math.Max(0, value); Invalidate(); } }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Tema.DisZemin(this));
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var yol = Tema.YuvarlakYol(new RectangleF(0, 0, Width - 0.5f, Height - 0.5f), yaricap))
            using (var firca = new SolidBrush(BackColor)) g.FillPath(firca, yol);
            Ikonlar.Ciz(g, ikon, new RectangleF(0, 0, Width, Height), ForeColor, Math.Min(Width, Height) * 0.46f);
        }
    }

    /// <summary>Yuvarlak profil resmi. Görsel yoksa baş harfleri mavi zemin üzerinde gösterir.</summary>
    [ToolboxItem(true)]
    public class ProfilResmi : Control
    {
        private Image gorsel;
        private string basHarfler = "";

        public ProfilResmi()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.UserPaint, true);
            BackColor = Color.FromArgb(24, 89, 214);
            ForeColor = Color.White;
            Size = new Size(120, 120);
            TabStop = false;
        }

        /// <summary>Gösterilecek fotoğraf. Kontrol görseli sahiplenmez; çağıran taraf serbest bırakır.</summary>
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Image Gorsel { get => gorsel; set { gorsel = value; Invalidate(); } }

        [DefaultValue(""), Category("Görünüm")]
        public string BasHarfler { get => basHarfler; set { basHarfler = value ?? ""; Invalidate(); } }

        internal static string HarfleriBul(string adSoyad)
        {
            var parcalar = (adSoyad ?? "").Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parcalar.Length == 0) return "?";
            string ilk = parcalar[0].Substring(0, 1), son = parcalar.Length > 1 ? parcalar[parcalar.Length - 1].Substring(0, 1) : "";
            return (ilk + son).ToUpper(FormTools.Turkish);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Tema.DisZemin(this));
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var daire = new RectangleF(2, 2, Width - 4.5f, Height - 4.5f);
            using (var yol = new GraphicsPath())
            {
                yol.AddEllipse(daire);
                if (gorsel == null)
                {
                    using (var firca = new SolidBrush(BackColor)) g.FillPath(firca, yol);
                    using (var yazi = new Font("Segoe UI", Math.Max(8, Height * 0.30f), FontStyle.Bold, GraphicsUnit.Pixel))
                        TextRenderer.DrawText(g, basHarfler, yazi, Rectangle.Round(daire), ForeColor,
                            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
                }
                else
                {
                    var eskiKirpma = g.Clip;
                    g.SetClip(yol);
                    float oran = Math.Max(daire.Width / gorsel.Width, daire.Height / gorsel.Height);
                    float genislik = daire.Width / oran, yukseklik = daire.Height / oran;
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.DrawImage(gorsel, daire, new RectangleF((gorsel.Width - genislik) / 2, (gorsel.Height - yukseklik) / 2, genislik, yukseklik), GraphicsUnit.Pixel);
                    g.Clip = eskiKirpma;
                }
                using (var kalem = new Pen(Color.White, 3)) g.DrawPath(kalem, yol);
                using (var kalem = new Pen(Color.FromArgb(220, 229, 242), 1))
                    g.DrawEllipse(kalem, new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f));
            }
        }
    }
}
