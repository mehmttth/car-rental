using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace arackiralamaotomasyonu
{
    internal enum WorkspacePage { Home, Catalog, Offices, MyRentals, Profile, Fleet, RentalManagement, Members, Reports }

    internal sealed class WorkspacePages : Panel
    {
        private sealed class Section
        {
            internal Func<Form> Create;
            internal Action<Form> Refresh;
            internal Form Root;
            internal Panel RootSurface;
            internal Form Detail;
            internal Panel DetailSurface;
        }

        private readonly Form1 pencere;
        private readonly Panel sayfaAlani;
        private readonly Dictionary<WorkspacePage, Section> bolumler = new Dictionary<WorkspacePage, Section>();
        private readonly Dictionary<WorkspacePage, Button> menuDugmeleri = new Dictionary<WorkspacePage, Button>();
        private Section mevcut;

        /// <summary>Bir sayfa yeni verilerle gösterildiğinde çalışır.</summary>
        internal event Action Yenilendi;
        internal void NotifyRefreshed() => Yenilendi?.Invoke();

        internal void SetBadge(WorkspacePage sayfa, int sayi)
        {
            if (menuDugmeleri.TryGetValue(sayfa, out var dugme) && dugme is YuvarlakDugme yuvarlak) yuvarlak.Rozet = sayi;
        }

        /// <summary>Açık sayfayı yeniler; ayrıntı formu açıksa kullanıcının girdiği bilgiler bozulmasın diye dokunmaz.</summary>
        internal void RefreshCurrent()
        {
            if (mevcut == null || mevcut.Detail != null) return;
            if (mevcut == bolumler[WorkspacePage.Home] || mevcut == bolumler[WorkspacePage.RentalManagement])
                mevcut.Refresh?.Invoke(mevcut.Root);
        }

        internal WorkspacePages(Form1 pencere)
        {
            this.pencere = pencere;
            Dock = DockStyle.Fill;
            var yerlesim = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
            yerlesim.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 0));
            yerlesim.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            yerlesim.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            sayfaAlani = new Panel { Dock = DockStyle.Fill, Margin = Padding.Empty, AccessibleName = "Sayfa içeriği", BackColor = Color.FromArgb(244, 247, 252) };
            yerlesim.Controls.Add(sayfaAlani, 1, 0);
            Controls.Add(yerlesim);
        }

        internal void AttachMenu(Form ana, Panel menu, Button anaSayfaDugmesi, params (WorkspacePage Page, Button Button)[] ogeler)
        {
            int menuGenisligi = menu.Width;
            ana.Controls.Remove(menu);
            foreach (Control denetim in ana.Controls) denetim.Left -= menuGenisligi;
            ana.ClientSize = new Size(ana.ClientSize.Width - menuGenisligi, ana.ClientSize.Height);
            ana.AutoScrollMinSize = ana.ClientSize;

            menuDugmeleri.Add(WorkspacePage.Home, anaSayfaDugmesi);
            foreach (var oge in ogeler) menuDugmeleri.Add(oge.Page, oge.Button);
            var yerlesim = (TableLayoutPanel)sayfaAlani.Parent;
            yerlesim.ColumnStyles[0].Width = menuGenisligi;
            menu.Margin = Padding.Empty;
            menu.Dock = DockStyle.Fill;
            yerlesim.Controls.Add(menu, 0, 0);
            DaraltmaDugmesiEkle(menu, menuGenisligi);
            Motion.AttachHover(menu);
        }

        // ---- Açılıp kapanan menü ----
        private const int DarMenuGenisligi = 72;
        private static readonly object menuAnimasyonu = new object();
        private readonly ToolTip ipucu = new ToolTip();
        private Panel menuPaneli;
        private YuvarlakDugme daraltDugmesi;
        private int acikMenuGenisligi;
        private bool menuDaraltilmis;

        private void DaraltmaDugmesiEkle(Panel menu, int genislik)
        {
            menuPaneli = menu;
            acikMenuGenisligi = genislik;
            daraltDugmesi = new YuvarlakDugme
            {
                Ikon = IkonTuru.Menu, SadeceIkon = true, Text = "Menüyü daralt", AccessibleName = "Menüyü daralt veya genişlet",
                BackColor = menu.BackColor, ForeColor = Tema.MenuMetni, Size = new Size(36, 36),
                Location = new Point(genislik - 48, 26), Font = new Font("Segoe UI", 10F), TabIndex = 0
            };
            daraltDugmesi.FlatAppearance.BorderSize = 0;
            daraltDugmesi.Click += (gonderen, e) => MenuyuDaralt(!menuDaraltilmis);
            ipucu.SetToolTip(daraltDugmesi, "Menüyü daralt");
            menu.Controls.Add(daraltDugmesi);
            daraltDugmesi.BringToFront();
        }

        internal void MenuyuDaralt(bool daralt)
        {
            if (menuPaneli == null) return;
            menuDaraltilmis = daralt;
            var yerlesim = (TableLayoutPanel)sayfaAlani.Parent;
            float baslangic = yerlesim.ColumnStyles[0].Width;
            int hedef = daralt ? DarMenuGenisligi : acikMenuGenisligi;
            if (daralt) MenuGorunumunuAyarla(true);
            Motion.Animate(menuPaneli, menuAnimasyonu, 220,
                v => MenuGenisliginiAyarla(yerlesim, baslangic + (hedef - baslangic) * (float)v),
                () =>
                {
                    MenuGenisliginiAyarla(yerlesim, hedef);
                    if (!daralt) MenuGorunumunuAyarla(false);
                });
        }

        private void MenuGenisliginiAyarla(TableLayoutPanel yerlesim, float genislik)
        {
            int tamGenislik = (int)Math.Round(genislik);
            yerlesim.SuspendLayout();
            yerlesim.ColumnStyles[0].Width = tamGenislik;
            foreach (Control denetim in menuPaneli.Controls)
                if (denetim is YuvarlakDugme dugme && dugme != daraltDugmesi)
                {
                    dugme.Width = Math.Max(48, tamGenislik - 24);
                    dugme.Left = (tamGenislik - dugme.Width) / 2;
                }
            // Açık menüde sağ üst köşede, dar menüde tam ortada; animasyon boyunca iki konum arasında kayar.
            float acilma = acikMenuGenisligi <= DarMenuGenisligi ? 1f
                : Math.Max(0f, Math.Min(1f, (genislik - DarMenuGenisligi) / (acikMenuGenisligi - DarMenuGenisligi)));
            float ortada = (tamGenislik - daraltDugmesi.Width) / 2f, sagda = tamGenislik - 48;
            daraltDugmesi.Left = (int)Math.Round(ortada + (sagda - ortada) * acilma);
            yerlesim.ResumeLayout(true);
        }

        /// <summary>Daraltılmış menüde yazılar gizlenir, düğmeler yalnızca ikon gösterir ve adları ipucu olarak çıkar.</summary>
        private void MenuGorunumunuAyarla(bool dar)
        {
            foreach (Control denetim in menuPaneli.Controls)
            {
                if (denetim is Label || denetim is PictureBox) denetim.Visible = !dar;
                else if (denetim is YuvarlakDugme dugme && dugme != daraltDugmesi)
                {
                    dugme.SadeceIkon = dar;
                    ipucu.SetToolTip(dugme, dar ? dugme.Text : null);
                }
            }
            string metin = dar ? "Menüyü genişlet" : "Menüyü daralt";
            daraltDugmesi.Text = metin;
            ipucu.SetToolTip(daraltDugmesi, metin);
        }

        internal void AddPage(WorkspacePage anahtar, Func<Form> olustur, Action<Form> yenile = null)
        {
            bolumler.Add(anahtar, new Section { Create = olustur, Refresh = yenile });
        }

        internal void GoTo(WorkspacePage sayfa, Action<Form> ayarla = null)
        {
            FormTools.Run(pencere, () =>
            {
                var hedef = bolumler[sayfa];
                if (hedef.Root == null)
                {
                    hedef.Root = hedef.Create();
                    hedef.RootSurface = CreateSurface(hedef.Root);
                }

                bool degisti = mevcut != hedef;
                if (degisti)
                {
                    if (mevcut != null) (mevcut.DetailSurface ?? mevcut.RootSurface).Hide();
                    mevcut = hedef;
                }
                if (ayarla != null && mevcut.DetailSurface != null)
                {
                    mevcut.DetailSurface.Dispose();
                    mevcut.DetailSurface = null;
                    mevcut.Detail = null;
                    degisti = true;
                }
                ShowPage(mevcut.Detail ?? mevcut.Root, mevcut.DetailSurface ?? mevcut.RootSurface, degisti);
                HighlightMenu(sayfa);
                if (mevcut.Detail == null)
                {
                    ayarla?.Invoke(mevcut.Root);
                    mevcut.Refresh?.Invoke(mevcut.Root);
                }
            });
            NotifyRefreshed();
        }

        private void ShowPage(Form form, Panel yuzey, bool canlandir = true, bool geriye = false)
        {
            if (yuzey.Parent == null) sayfaAlani.Controls.Add(yuzey);
            yuzey.Show();
            yuzey.BringToFront();
            form.Show();
            if (canlandir) Motion.SlideIn(yuzey, geriye);
            pencere.SetPageButtons(form);
        }

        private void HighlightMenu(WorkspacePage sayfa)
        {
            foreach (var oge in menuDugmeleri)
            {
                bool secili = oge.Key == sayfa;
                Motion.SetRestColor(oge.Value, secili ? Tema.Mavi : Tema.Lacivert);
                oge.Value.ForeColor = secili ? Color.White : Tema.MenuMetni;
            }
        }

        internal void OpenDetail(Form detay)
        {
            var yuzey = CreateSurface(detay);
            mevcut.DetailSurface?.Dispose();
            mevcut.Detail = detay;
            mevcut.DetailSurface = yuzey;
            mevcut.RootSurface.Hide();
            ShowPage(detay, yuzey);
        }

        internal void Back()
        {
            if (mevcut.Detail == null)
            {
                GoTo(WorkspacePage.Home);
                return;
            }
            var yuzey = mevcut.DetailSurface;
            mevcut.Detail = null;
            mevcut.DetailSurface = null;
            ShowPage(mevcut.Root, mevcut.RootSurface, geriye: true);
            yuzey.Dispose();
            FormTools.Run(pencere, () => mevcut.Refresh?.Invoke(mevcut.Root));
            NotifyRefreshed();
        }

        /// <summary>
        /// Sabit konumlu (sağa bağlı ya da yayılan denetimi olmayan) geniş sayfalar tasarım genişliğinde çizilir.
        /// Alan daha genişse (ör. menü daraltılınca) bütün içerik yatayda ortalanır; sonradan eklenen denetimler de aynı payla kayar.
        /// </summary>
        private static void YataydaOrtala(Form icerik, int tasarimGenisligi)
        {
            int uygulanan = 0;
            void Ortala()
            {
                int pay = Math.Max(0, (icerik.ClientSize.Width - tasarimGenisligi) / 2);
                if (pay == uygulanan) return;
                icerik.SuspendLayout();
                foreach (Control denetim in icerik.Controls) denetim.Left += pay - uygulanan;
                uygulanan = pay;
                icerik.ResumeLayout(false);
                icerik.Invalidate(true); // Menü animasyonu sırasında kayan kartlar iz bırakmasın.
            }
            icerik.ControlAdded += (gonderen, e) => e.Control.Left += uygulanan;
            icerik.Resize += (gonderen, e) => Ortala();
            Ortala();
        }

        internal static Panel CreateSurface(Form icerik)
        {
            var yuzey = new Panel { Dock = DockStyle.Fill, BackColor = icerik.BackColor };
            Size tercihEdilen = icerik.ClientSize;
            icerik.TopLevel = false;
            icerik.FormBorderStyle = FormBorderStyle.None;
            yuzey.Controls.Add(icerik);
            Motion.AttachHover(icerik);
            Tema.TablolariBicimlendir(icerik);
            Tema.GirdileriYuvarla(icerik);
            if (tercihEdilen.Width >= 900)
            {
                icerik.Dock = DockStyle.Fill;
                bool sabitYerlesim = icerik.Controls.Cast<Control>()
                    .All(c => c.Dock == DockStyle.None && (c.Anchor & AnchorStyles.Right) == 0);
                if (sabitYerlesim) YataydaOrtala(icerik, tercihEdilen.Width);
            }
            else
            {
                void Center()
                {
                    var musait = yuzey.ClientSize;
                    int genislik = Math.Max(1, Math.Min(tercihEdilen.Width, musait.Width));
                    int yukseklik = Math.Max(1, Math.Min(tercihEdilen.Height, musait.Height));
                    icerik.Bounds = new Rectangle((musait.Width - genislik) / 2, (musait.Height - yukseklik) / 2, genislik, yukseklik);
                }
                yuzey.Resize += (gonderen, olayBilgisi) => Center();
                Center();
            }
            return yuzey;
        }
    }
}
