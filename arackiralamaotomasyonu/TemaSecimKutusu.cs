using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace arackiralamaotomasyonu
{
    /// <summary>
    /// ComboBox ve DateTimePicker'ı metin kutularıyla aynı görünüme getirir: yuvarlak köşe, ince mavi-gri kenar,
    /// odakta mavi kenar, sağda ok ya da takvim ikonu. Denetimin türü değişmez (Designer dosyaları olduğu gibi kalır);
    /// pencerenin çizimi araya girilerek (alt sınıflama) yerel görünümün üstüne yeniden çizilir.
    /// </summary>
    internal sealed class TemaSecimKutusu : NativeWindow
    {
        private const int WM_PAINT = 0x000F;
        private const int WM_NCPAINT = 0x0085;
        private const int WM_LBUTTONDOWN = 0x0201;
        private const int WM_LBUTTONDBLCLK = 0x0203;
        private const int Yaricap = 8;

        private static readonly ConditionalWeakTable<Control, TemaSecimKutusu> bagliOlanlar = new ConditionalWeakTable<Control, TemaSecimKutusu>();

        private readonly Control denetim;
        private bool uzerinde;

        private TemaSecimKutusu(Control denetim)
        {
            this.denetim = denetim;
            if (denetim.IsHandleCreated) AssignHandle(denetim.Handle);
            denetim.HandleCreated += (gonderen, e) => AssignHandle(denetim.Handle);
            denetim.HandleDestroyed += (gonderen, e) => ReleaseHandle();
            EventHandler yenile = (gonderen, e) => denetim.Invalidate();
            denetim.GotFocus += yenile;
            denetim.LostFocus += yenile;
            denetim.EnabledChanged += yenile;
            denetim.MouseEnter += (gonderen, e) => { uzerinde = true; denetim.Invalidate(); };
            denetim.MouseLeave += (gonderen, e) => { uzerinde = false; denetim.Invalidate(); };
            if (denetim is ComboBox secim)
            {
                secim.FlatStyle = FlatStyle.Flat;
                secim.DrawMode = DrawMode.OwnerDrawFixed;
                secim.ItemHeight = Math.Max(secim.ItemHeight, 22);
                secim.DrawItem += ListeOgesiniCiz;
                secim.SelectedIndexChanged += yenile;
                secim.DropDownClosed += yenile;
            }
            else if (denetim is DateTimePicker tarih)
            {
                tarih.ValueChanged += yenile;
                tarih.CloseUp += yenile;
            }
        }

        /// <summary>Denetimi temaya bağlar (aynı denetim ikinci kez bağlanmaz).</summary>
        internal static void Bagla(Control denetim)
        {
            if (!(denetim is ComboBox) && !(denetim is DateTimePicker)) return;
            if (bagliOlanlar.TryGetValue(denetim, out _)) return;
            bagliOlanlar.Add(denetim, new TemaSecimKutusu(denetim));
        }

        protected override void WndProc(ref Message m)
        {
            // Tarih kutusunda herhangi bir yere tıklamak takvimi açsın: tıklama sağdaki düğmeye yönlendirilir.
            if (denetim is DateTimePicker && (m.Msg == WM_LBUTTONDOWN || m.Msg == WM_LBUTTONDBLCLK))
                m.LParam = (IntPtr)(((denetim.ClientSize.Height / 2) << 16) | Math.Max(0, denetim.ClientSize.Width - 8));
            base.WndProc(ref m);
            if (m.Msg == WM_PAINT || m.Msg == WM_NCPAINT) Ciz();
        }

        private void Ciz()
        {
            if (denetim.IsDisposed || !denetim.IsHandleCreated) return;
            IntPtr dc = GetWindowDC(Handle);
            if (dc == IntPtr.Zero) return;
            try
            {
                using (var g = Graphics.FromHdc(dc))
                {
                    var alan = new Rectangle(0, 0, denetim.Width, denetim.Height);
                    var ustRenk = UstZemin(denetim);
                    using (var zemin = new SolidBrush(ustRenk)) g.FillRectangle(zemin, alan);
                    g.SmoothingMode = SmoothingMode.AntiAlias;

                    bool odak = denetim.Focused || (denetim is ComboBox acik && acik.DroppedDown);
                    Color kenar = !denetim.Enabled ? Tema.Cizgi : odak ? Tema.Mavi : uzerinde ? Color.FromArgb(132, 164, 214) : Tema.GirdiCizgisi;
                    Color ic = denetim.Enabled ? Color.White : Color.FromArgb(246, 248, 251);
                    var kutu = new RectangleF(0.5f, 0.5f, alan.Width - 1.5f, alan.Height - 1.5f);
                    using (var yol = Tema.YuvarlakYol(kutu, Yaricap))
                    using (var dolgu = new SolidBrush(ic))
                    using (var kalem = new Pen(kenar, odak ? 1.6f : 1f))
                    {
                        g.FillPath(dolgu, yol);
                        g.DrawPath(kalem, yol);
                    }

                    // Sağdaki ikon alanı
                    int ikonGenislik = denetim is DateTimePicker ? 24 : 28;
                    var ikonAlani = new RectangleF(alan.Width - ikonGenislik - 2, 0, ikonGenislik, alan.Height);
                    Color ikonRengi = denetim.Enabled ? (odak ? Tema.Mavi : Tema.Soluk) : Tema.Cizgi;
                    if (denetim is DateTimePicker) Ikonlar.Ciz(g, IkonTuru.Takvim, ikonAlani, ikonRengi, 13f);
                    else AsagiOk(g, ikonAlani, ikonRengi);

                    // Metin
                    var metinAlani = new Rectangle(9, 0, alan.Width - ikonGenislik - 10, alan.Height);
                    var bayraklar = TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine |
                        (denetim is DateTimePicker ? TextFormatFlags.NoClipping : TextFormatFlags.EndEllipsis);
                    TextRenderer.DrawText(g, Metin(), denetim.Font, metinAlani, denetim.Enabled ? Tema.Murekkep : Tema.Soluk, bayraklar);
                }
            }
            finally
            {
                ReleaseDC(Handle, dc);
            }
        }

        private string Metin()
        {
            if (denetim is DateTimePicker tarih)
            {
                string bicim = tarih.Format == DateTimePickerFormat.Custom && !string.IsNullOrEmpty(tarih.CustomFormat)
                    ? tarih.CustomFormat
                    : tarih.Format == DateTimePickerFormat.Long ? "d MMMM yyyy" : "dd.MM.yyyy";
                return tarih.Value.ToString(bicim, FormTools.Turkish);
            }
            return denetim.Text;
        }

        private static void AsagiOk(Graphics g, RectangleF alan, Color renk)
        {
            float x = alan.X + alan.Width / 2, y = alan.Y + alan.Height / 2;
            using (var kalem = new Pen(renk, 1.7f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
                g.DrawLines(kalem, new[] { new PointF(x - 4.5f, y - 2f), new PointF(x, y + 2.5f), new PointF(x + 4.5f, y - 2f) });
        }

        private static Color UstZemin(Control denetim)
        {
            for (var ust = denetim.Parent; ust != null; ust = ust.Parent)
                if (ust.BackColor.A == 255) return ust.BackColor;
            return Tema.Zemin;
        }

        /// <summary>Açılan listedeki seçenekler: seçili satır açık mavi zemin, koyu mavi yazı.</summary>
        private static void ListeOgesiniCiz(object gonderen, DrawItemEventArgs e)
        {
            var secim = (ComboBox)gonderen;
            if (e.Index < 0) return;
            bool secili = (e.State & DrawItemState.Selected) != 0 && (e.State & DrawItemState.ComboBoxEdit) == 0;
            using (var zemin = new SolidBrush(secili ? Tema.BuzMavisi : Color.White))
                e.Graphics.FillRectangle(zemin, e.Bounds);
            string metin = secim.GetItemText(secim.Items[e.Index]);
            var metinAlani = new Rectangle(e.Bounds.X + 8, e.Bounds.Y, e.Bounds.Width - 10, e.Bounds.Height);
            TextRenderer.DrawText(e.Graphics, metin, secim.Font, metinAlani, secili ? Tema.KoyuMavi : Tema.Murekkep,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);
        }

        [DllImport("user32.dll")] private static extern IntPtr GetWindowDC(IntPtr pencere);
        [DllImport("user32.dll")] private static extern int ReleaseDC(IntPtr pencere, IntPtr dc);
    }
}
