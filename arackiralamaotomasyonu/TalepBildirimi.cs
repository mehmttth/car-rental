using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace arackiralamaotomasyonu
{
    /// <summary>
    /// Yönetici ve personel panelinde onay bekleyen kiralama taleplerini izler. 15 saniyede bir ve her sayfa yenilenişinde
    /// arka planda bakar; menüdeki sayıyı günceller, yeni talep gelince sağ altta kısa bir bildirim gösterir.
    /// Personel yalnız kendi ofisinin taleplerini görür (RentalStore.View bu sınırı uygular).
    /// </summary>
    internal sealed class TalepBildirimi : IDisposable
    {
        private const int KontrolAraligi = 15000, GosterimSuresi = 10000;

        private readonly RentalStore depo;
        private readonly Guid izleyen;
        private readonly WorkspacePages sayfalar;
        private readonly Timer kontrol = new Timer { Interval = KontrolAraligi };
        private readonly Timer gizleme = new Timer { Interval = GosterimSuresi };
        private readonly BildirimKarti kart = new BildirimKarti();
        private HashSet<Guid> bilinenler; // ilk kontrole kadar null
        private bool calisiyor, yenidenBak, kapandi;

        internal TalepBildirimi(RentalStore depo, Member izleyen, WorkspacePages sayfalar)
        {
            this.depo = depo;
            this.izleyen = izleyen.Id;
            this.sayfalar = sayfalar;
            sayfalar.Controls.Add(kart);
            kontrol.Tick += (gonderen, e) => Bak(ekraniYenile: true);
            gizleme.Tick += (gonderen, e) => Gizle();
            kart.Kapatildi += Gizle;
            kart.Acildi += () =>
            {
                Gizle();
                sayfalar.GoTo(WorkspacePage.RentalManagement, f => ((KiralamaYonetimiFormu)f).ShowPending());
            };
            sayfalar.Yenilendi += () => Bak(ekraniYenile: false);
            sayfalar.Disposed += (gonderen, e) => Dispose();
            kontrol.Start();
        }

        private async void Bak(bool ekraniYenile)
        {
            if (kapandi) return;
            if (calisiyor) { yenidenBak = true; return; }
            calisiyor = true;
            // Bağlantı hatası burada mesaj kutusu açmaz: 15 saniyede bir tekrarlanırdı. Sonraki turda yeniden denenir;
            // kullanıcı bir işlem yaptığında hata zaten gösterilir.
            var bekleyenler = await Task.Run(() =>
            {
                try { return depo.PendingRentals(izleyen); }
                catch (Exception) { return null; }
            });
            calisiyor = false;
            if (kapandi) return;
            if (bekleyenler != null) Uygula(bekleyenler, ekraniYenile);
            if (!yenidenBak) return;
            yenidenBak = false;
            Bak(ekraniYenile: false);
        }

        private void Uygula(List<Rental> bekleyenler, bool ekraniYenile)
        {
            var onceki = bilinenler;
            bilinenler = new HashSet<Guid>(bekleyenler.Select(r => r.Id));
            sayfalar.SetBadge(WorkspacePage.RentalManagement, bekleyenler.Count);
            if (onceki == null)
            {
                // Giriş yapılırken: oturum kapalıyken gelen talepler de haber verilir.
                if (bekleyenler.Count > 0) Goster("Onay bekleyen talep var", bekleyenler.Count == 1
                    ? Ozet(bekleyenler[0]) : bekleyenler.Count + " kiralama talebi onayınızı bekliyor.");
                return;
            }
            var yeniler = bekleyenler.Where(r => !onceki.Contains(r.Id)).ToList();
            if (yeniler.Count == 1) Goster("Yeni kiralama talebi", Ozet(yeniler[0]));
            else if (yeniler.Count > 1) Goster("Yeni kiralama talepleri", yeniler.Count + " yeni talep onayınızı bekliyor.");
            else if (bekleyenler.Count == 0) Gizle();
            if (ekraniYenile && !onceki.SetEquals(bilinenler)) sayfalar.RefreshCurrent();
        }

        private static string Ozet(Rental kiralama) => kiralama.VehicleName + " · " + kiralama.Branch + "\n" +
            FormTools.Date(kiralama.Start) + " – " + FormTools.Date(kiralama.End);

        private void Goster(string baslik, string metin)
        {
            gizleme.Stop();
            kart.Goster(baslik, metin);
            gizleme.Start();
        }

        private void Gizle()
        {
            gizleme.Stop();
            kart.Hide();
        }

        public void Dispose()
        {
            if (kapandi) return;
            kapandi = true;
            kontrol.Dispose();
            gizleme.Dispose();
        }
    }

    /// <summary>Sağ altta beliren bildirim kartı. Karta tıklayınca talepler açılır, çarpı kartı kapatır.</summary>
    internal sealed class BildirimKarti : Panel
    {
        private const int Kenar = 20;
        private readonly Label baslik, metin;

        internal event Action Acildi;
        internal event Action Kapatildi;

        internal BildirimKarti()
        {
            Visible = false;
            DoubleBuffered = true;
            Size = new Size(348, 108);
            BackColor = Color.White;
            Cursor = Cursors.Hand;
            AccessibleName = "Kiralama talebi bildirimi";
            baslik = Yazi(new Rectangle(58, 14, 244, 24), new Font("Segoe UI", 10.5F, FontStyle.Bold), Tema.Murekkep);
            metin = Yazi(new Rectangle(58, 40, 276, 56), new Font("Segoe UI", 9.5F), Tema.Soluk);
            var kapat = new YuvarlakDugme
            {
                Ikon = IkonTuru.PencereKapat, SadeceIkon = true, Text = "Kapat", AccessibleName = "Bildirimi kapat", BackColor = Color.White,
                ForeColor = Tema.Soluk, Location = new Point(308, 10), Size = new Size(28, 28), Font = new Font("Segoe UI", 7F), TabStop = false
            };
            kapat.FlatAppearance.BorderSize = 0;
            kapat.Click += (gonderen, e) => Kapatildi?.Invoke();
            Controls.Add(kapat);
            Click += (gonderen, e) => Acildi?.Invoke();
            using (var yol = Tema.YuvarlakYol(new RectangleF(0, 0, Width, Height), 12)) Region = new Region(yol);
        }

        private Label Yazi(Rectangle alan, Font yaziTipi, Color renk)
        {
            var etiket = new Label
            {
                Bounds = alan, Font = yaziTipi, ForeColor = renk, BackColor = Color.White,
                UseMnemonic = false, AutoEllipsis = true, Cursor = Cursors.Hand
            };
            etiket.Click += (gonderen, e) => Acildi?.Invoke();
            Controls.Add(etiket);
            return etiket;
        }

        internal void Goster(string baslikMetni, string aciklama)
        {
            if (Parent == null) return;
            baslik.Text = baslikMetni;
            metin.Text = aciklama;
            Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            Left = Parent.ClientSize.Width - Width - Kenar;
            BringToFront();
            Show();
            Motion.Animate(this, this, 260, v =>
            {
                if (Parent != null) Top = Parent.ClientSize.Height - Height - Kenar + (int)Math.Round(24 * (1 - v));
            });
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using (var firca = new SolidBrush(Tema.Mavi)) e.Graphics.FillRectangle(firca, 0, 0, 5, Height);
            Ikonlar.Ciz(e.Graphics, IkonTuru.Takvim, new RectangleF(18, 14, 28, 28), Tema.Mavi, 20);
            using (var yol = Tema.YuvarlakYol(new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f), 12))
            using (var kalem = new Pen(Tema.GirdiCizgisi)) e.Graphics.DrawPath(kalem, yol);
        }
    }
}
