using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace arackiralamaotomasyonu
{
    internal enum WorkspacePage { Home, Catalog, MyRentals, Profile, Fleet, RentalManagement, Members }

    internal sealed class WorkspaceTabs : TabControl
    {
        private sealed class Section
        {
            internal TabPage Tab;
            internal Func<Form> Create;
            internal Action<Form> Refresh;
            internal Form Root;
            internal Panel RootSurface;
            internal Form Detail;
            internal Panel DetailSurface;
        }

        private readonly Form1 pencere;
        private readonly Dictionary<WorkspacePage, Section> bolumler = new Dictionary<WorkspacePage, Section>();
        private readonly Dictionary<TabPage, Section> sekmeyeGore = new Dictionary<TabPage, Section>();

        internal WorkspaceTabs(Form1 pencere)
        {
            this.pencere = pencere;
            Dock = DockStyle.Fill;
            Font = new Font("Segoe UI", 10, FontStyle.Bold);
            Padding = new Point(18, 7);
            ItemSize = new Size(0, 33);
            AccessibleName = "DriveFlow sayfaları";
        }

        internal void AddPage(WorkspacePage anahtar, string baslikMetni, Func<Form> olustur, Action<Form> yenile = null)
        {
            var sekme = new TabPage(baslikMetni) { BackColor = Color.FromArgb(244, 247, 252), Padding = System.Windows.Forms.Padding.Empty };
            var bolum = new Section { Tab = sekme, Create = olustur, Refresh = yenile };
            bolumler.Add(anahtar, bolum);
            sekmeyeGore.Add(sekme, bolum);
            TabPages.Add(sekme);
        }

        internal void Start()
        {
            Selected += (gonderen, olayBilgisi) => ShowCurrent();
            ShowCurrent();
        }

        internal void GoTo(WorkspacePage sayfa)
        {
            var hedef = bolumler[sayfa].Tab;
            if (SelectedTab != hedef) SelectedTab = hedef;
            else ShowCurrent();
        }

        private void ShowCurrent()
        {
            if (SelectedTab == null || !sekmeyeGore.TryGetValue(SelectedTab, out var mevcut)) return;
            pencere.SetPageButtons(null);
            FormTools.Run(pencere, () =>
            {
                if (mevcut.Root == null)
                {
                    mevcut.Root = mevcut.Create();
                    mevcut.RootSurface = CreateSurface(mevcut.Root);
                    mevcut.Tab.Controls.Add(mevcut.RootSurface);
                    mevcut.Root.Show();
                }

                pencere.SetPageButtons(mevcut.Detail ?? mevcut.Root);
                if (mevcut.Detail == null) mevcut.Refresh?.Invoke(mevcut.Root);
            });
        }

        internal void OpenDetail(Form detay)
        {
            var mevcut = sekmeyeGore[SelectedTab];
            var yuzey = CreateSurface(detay);
            mevcut.Detail = detay;
            mevcut.DetailSurface = yuzey;
            mevcut.Tab.Controls.Add(yuzey);
            yuzey.BringToFront();
            mevcut.RootSurface.Hide();
            detay.Show();
            pencere.SetPageButtons(detay);
        }

        internal void Back()
        {
            var mevcut = sekmeyeGore[SelectedTab];
            if (mevcut.Detail == null)
            {
                GoTo(WorkspacePage.Home);
                return;
            }
            var yuzey = mevcut.DetailSurface;
            mevcut.Detail = null;
            mevcut.DetailSurface = null;
            mevcut.RootSurface.Show();
            pencere.SetPageButtons(mevcut.Root);
            yuzey.Dispose();
            FormTools.Run(pencere, () => mevcut.Refresh?.Invoke(mevcut.Root));
        }

        internal static Panel CreateSurface(Form icerik)
        {
            var yuzey = new Panel { Dock = DockStyle.Fill, BackColor = icerik.BackColor };
            Size tercihEdilen = icerik.ClientSize;
            icerik.TopLevel = false;
            icerik.FormBorderStyle = FormBorderStyle.None;
            yuzey.Controls.Add(icerik);
            if (tercihEdilen.Width >= 900)
            {
                icerik.Dock = DockStyle.Fill;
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
