using System;
using System.Collections.Generic;
using System.Drawing;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace arackiralamaotomasyonu
{
    /// <summary>
    /// DriveFlow arayüzü için hafif animasyonlar: sayfa geçişi, kart yükselmesi, sayaçlar ve
    /// düğme renk geçişleri. Tüm hareketler tek bir zamanlayıcıyla, ease-out eğrisiyle çalışır.
    /// Windows'ta "Animasyon efektleri" kapalıysa veya DRIVEFLOW_ANIMASYON=0 ise anında biter.
    /// </summary>
    internal static class Motion
    {
        private sealed class Tween
        {
            internal Control Owner;
            internal object Key;
            internal int Start;
            internal int Delay;
            internal int Duration;
            internal Action<double> Step;
            internal Action Done;
        }

        private sealed class HoverState
        {
            internal Color Rest;
            internal bool Hover;
        }

        private sealed class Box<T> { internal T Value; }

        private static readonly List<Tween> animasyonlar = new List<Tween>();
        private static readonly Timer zamanlayici = new Timer { Interval = 15 };
        private static readonly ConditionalWeakTable<Button, HoverState> uzerineGelmeler = new ConditionalWeakTable<Button, HoverState>();
        private static readonly ConditionalWeakTable<Label, Box<decimal>> sayaclar = new ConditionalWeakTable<Label, Box<decimal>>();
        private static readonly ConditionalWeakTable<Control, Box<int>> anaKonumlar = new ConditionalWeakTable<Control, Box<int>>();

        internal static readonly bool Enabled =
            Environment.GetEnvironmentVariable("DRIVEFLOW_ANIMASYON") != "0" && SystemInformation.UIEffectsEnabled;

        static Motion()
        {
            zamanlayici.Tick += (gonderen, e) => Tick();
        }

        /// <summary>Bir değeri 0→1 arasında ease-out ile ilerletir. Aynı anahtarla gelen yeni animasyon eskisini iptal eder.</summary>
        internal static void Animate(Control sahip, object anahtar, int sure, Action<double> adim, Action bitince = null, int bekleme = 0)
        {
            if (anahtar != null) animasyonlar.RemoveAll(t => ReferenceEquals(t.Key, anahtar));
            if (!Enabled || sahip == null || sahip.IsDisposed)
            {
                adim(1);
                bitince?.Invoke();
                return;
            }
            animasyonlar.Add(new Tween
            {
                Owner = sahip, Key = anahtar, Start = Environment.TickCount, Delay = bekleme,
                Duration = Math.Max(1, sure), Step = adim, Done = bitince
            });
            if (!zamanlayici.Enabled) zamanlayici.Start();
        }

        private static void Tick()
        {
            int simdi = Environment.TickCount;
            foreach (var animasyon in animasyonlar.ToArray())
            {
                if (!animasyonlar.Contains(animasyon)) continue;
                if (animasyon.Owner.IsDisposed) { animasyonlar.Remove(animasyon); continue; }
                int gecen = unchecked(simdi - animasyon.Start) - animasyon.Delay;
                if (gecen < 0) continue;
                double t = Math.Min(1.0, gecen / (double)animasyon.Duration);
                try
                {
                    animasyon.Step(EaseOut(t));
                    if (t < 1) continue;
                    animasyonlar.Remove(animasyon);
                    animasyon.Done?.Invoke();
                }
                catch (ObjectDisposedException)
                {
                    animasyonlar.Remove(animasyon);
                }
            }
            if (animasyonlar.Count == 0) zamanlayici.Stop();
        }

        private static double EaseOut(double t) => 1 - Math.Pow(1 - t, 3);

        internal static Color Blend(Color ilkDeger, Color varis, double tutarDegeri)
        {
            int Mix(int a, int b) => (int)Math.Round(a + (b - a) * tutarDegeri);
            return Color.FromArgb(Mix(ilkDeger.A, varis.A), Mix(ilkDeger.R, varis.R), Mix(ilkDeger.G, varis.G), Mix(ilkDeger.B, varis.B));
        }

        /// <summary>Pencere ilk gösterildiğinde yumuşakça belirir.</summary>
        internal static void FadeInOnShow(Form form, int sure = 320)
        {
            if (!Enabled) return;
            form.Opacity = 0;
            form.Shown += (gonderen, e) => Animate(form, form, sure, v => form.Opacity = v, () => form.Opacity = 1);
        }

        /// <summary>Sayfa yüzeyini sağdan (veya geri dönüşte soldan) kaydırarak getirir.</summary>
        internal static void SlideIn(Control yuzey, bool geriye = false, int sure = 240)
        {
            var ust = yuzey.Parent;
            if (!Enabled || ust == null || yuzey.Dock != DockStyle.Fill) return;
            int kayma = geriye ? -48 : 48;
            // Yanaşık kardeş denetimlerin (ör. başlık çubuğu) bıraktığı alan: yüzeyin yerleşik konumu.
            ust.PerformLayout();
            var alan = yuzey.Bounds;
            SetDoubleBuffered(yuzey);
            ust.SuspendLayout();
            yuzey.Dock = DockStyle.None;
            yuzey.Bounds = new Rectangle(alan.X + kayma, alan.Y, alan.Width, alan.Height);
            ust.ResumeLayout(false);
            Animate(yuzey, yuzey, sure,
                v => yuzey.Left = alan.X + (int)Math.Round(kayma * (1 - v)),
                () => yuzey.Dock = DockStyle.Fill);
        }

        /// <summary>Kartı kısa bir gecikmeyle aşağıdan yerine yükseltir.</summary>
        internal static void Rise(Control denetim, int bekleme = 0, int mesafe = 18, int sure = 300)
        {
            // Kaydırılabilir bir kapta Top, kaydırma payı kadar kayar; ana konum kaydırmadan bağımsız saklanır
            // ve her adımda o anki kaydırma payı eklenir. Böylece sayfa aşağı kaydırılmışken kartlar yerinden oynamaz.
            int Kayma() => denetim.Parent is ScrollableControl kap ? kap.AutoScrollPosition.Y : 0;
            var ana = anaKonumlar.GetValue(denetim, c => new Box<int> { Value = c.Top - Kayma() });
            if (!Enabled) { denetim.Top = ana.Value + Kayma(); return; }
            denetim.Top = ana.Value + Kayma() + mesafe;
            Animate(denetim, denetim, sure,
                v => denetim.Top = ana.Value + Kayma() + (int)Math.Round(mesafe * (1 - v)),
                () => denetim.Top = ana.Value + Kayma(), bekleme);
        }

        /// <summary>Birden çok kartı sırayla yükseltir.</summary>
        internal static void Stagger(int adim, params Control[] denetimler)
        {
            for (int i = 0; i < denetimler.Length; i++) Rise(denetimler[i], i * adim);
        }

        /// <summary>Etiketteki sayıyı önceki değerinden yenisine sayarak getirir.</summary>
        internal static void CountUp(Label etiket, decimal hedef, Func<decimal, string> bicim = null, int sure = 700)
        {
            bicim = bicim ?? (v => v.ToString("#,0", FormTools.Turkish));
            var kutu = sayaclar.GetValue(etiket, l => new Box<decimal>());
            decimal ilkDeger = kutu.Value;
            kutu.Value = hedef;
            if (ilkDeger == hedef) { etiket.Text = bicim(hedef); return; }
            Animate(etiket, etiket, sure,
                v => etiket.Text = bicim(Math.Round(ilkDeger + (hedef - ilkDeger) * (decimal)v)),
                () => etiket.Text = bicim(hedef));
        }

        /// <summary>Kontrol ağacındaki düz (flat) düğmelere yumuşak üzerine gelme rengi ekler.</summary>
        internal static void AttachHover(Control kok)
        {
            if (kok is Button dugme && dugme.FlatStyle == FlatStyle.Flat && !uzerineGelmeler.TryGetValue(dugme, out _))
            {
                var hal = new HoverState { Rest = dugme.BackColor };
                uzerineGelmeler.Add(dugme, hal);
                dugme.FlatAppearance.MouseOverBackColor = dugme.BackColor;
                dugme.MouseEnter += (gonderen, e) => { hal.Hover = true; FadeButton(dugme, hal); };
                dugme.MouseLeave += (gonderen, e) => { hal.Hover = false; FadeButton(dugme, hal); };
            }
            foreach (Control cocuk in kok.Controls) AttachHover(cocuk);
        }

        /// <summary>Düğmenin dinlenme rengini (ör. seçili menü) animasyonla değiştirir.</summary>
        internal static void SetRestColor(Button dugme, Color renk)
        {
            if (!uzerineGelmeler.TryGetValue(dugme, out var hal))
            {
                dugme.BackColor = renk;
                return;
            }
            hal.Rest = renk;
            FadeButton(dugme, hal, 200);
        }

        private static void FadeButton(Button dugme, HoverState hal, int sure = 150)
        {
            Color ilkDeger = dugme.BackColor;
            Color varis = hal.Hover ? HoverColor(hal.Rest) : hal.Rest;
            Animate(dugme, dugme, sure, v =>
            {
                var renk = Blend(ilkDeger, varis, v);
                dugme.BackColor = renk;
                dugme.FlatAppearance.MouseOverBackColor = renk;
            });
        }

        private static Color HoverColor(Color durgun)
        {
            float parlaklik = durgun.GetBrightness();
            if (parlaklik < 0.45f) return Blend(durgun, Color.White, 0.16);
            if (parlaklik > 0.93f) return Color.FromArgb(234, 241, 252);
            return Blend(durgun, Color.FromArgb(10, 37, 64), 0.10);
        }

        private static void SetDoubleBuffered(Control denetim)
        {
            typeof(Control).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic)
                ?.SetValue(denetim, true, null);
        }
    }
}
