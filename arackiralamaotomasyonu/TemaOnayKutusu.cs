using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace arackiralamaotomasyonu
{
    /// <summary>
    /// Mavi-beyaz temaya uygun onay kutusu: yuvarlak köşeli kare; işaretliyken mavi zemin ve beyaz tik.
    /// Üzerine gelince veya odaklanınca kenar mavileşir. Davranışı standart CheckBox ile aynıdır.
    /// </summary>
    [ToolboxItem(true)]
    public class TemaOnayKutusu : CheckBox
    {
        private const int KutuBoyutu = 18;
        private bool ustunde;

        public TemaOnayKutusu()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
            Cursor = Cursors.Hand;
        }

        protected override void OnMouseEnter(EventArgs e) { ustunde = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { ustunde = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
        protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }
        protected override void OnCheckedChanged(EventArgs e) { Invalidate(); base.OnCheckedChanged(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(BackColor.A == 255 ? BackColor : Tema.DisZemin(this));
            g.SmoothingMode = SmoothingMode.AntiAlias;

            var kutu = new RectangleF(1.5f, (Height - KutuBoyutu) / 2f, KutuBoyutu, KutuBoyutu);
            Color kenar = ustunde || Focused ? Tema.Mavi : Tema.GirdiCizgisi;
            Color dolgu = Checked ? Tema.Mavi : Color.White;
            Color yazi = ForeColor;
            if (!Enabled)
            {
                kenar = Motion.Blend(kenar, Color.White, 0.5);
                dolgu = Motion.Blend(dolgu, Color.White, 0.5);
                yazi = Motion.Blend(yazi, Color.White, 0.5);
            }

            using (var yol = Tema.YuvarlakYol(kutu, 5))
            {
                using (var firca = new SolidBrush(dolgu)) g.FillPath(firca, yol);
                using (var kalem = new Pen(Checked ? dolgu : kenar, 1.5f)) g.DrawPath(kalem, yol);
            }
            if (Checked)
            {
                using (var tik = new Pen(Color.White, 2.2f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
                    g.DrawLines(tik, new[]
                    {
                        new PointF(kutu.X + 4.5f, kutu.Y + 9.5f),
                        new PointF(kutu.X + 7.8f, kutu.Y + 12.8f),
                        new PointF(kutu.X + 13.5f, kutu.Y + 5.5f)
                    });
            }

            var metinAlani = new Rectangle(KutuBoyutu + 9, 0, Math.Max(1, Width - KutuBoyutu - 9), Height);
            TextRenderer.DrawText(g, Text, Font, metinAlani, yazi,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }
    }
}
