using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace arackiralamaotomasyonu
{
    public partial class Form1 : Form
    {
        private readonly RentalStore depo;
        private readonly Control[] girisDenetimleri;
        private readonly Size girisBoyutu;
        private Control icerik;

        public Form1()
        {
            InitializeComponent();
        }

        internal Form1(RentalStore depo) : this()
        {
            this.depo = depo;
            girisDenetimleri = Controls.Cast<Control>().ToArray();
            // Giriş ekranı, kendi başlık çubuğumuzun altına kaydırılır.
            foreach (var denetim in girisDenetimleri) denetim.Top += BaslikCubugu.Yukseklik;
            ClientSize = new Size(ClientSize.Width, ClientSize.Height + BaslikCubugu.Yukseklik);
            AutoScrollMinSize = ClientSize;
            girisBoyutu = ClientSize;
            ShowDemoControls();
            Icon = Properties.Resources.UygulamaIkonu;
            Tema.GirdiOdagi(epostaKutu, epostaText);
            Tema.GirdiOdagi(parolaKutu, parolaText);
            Motion.AttachHover(this);
            baslikCubugu = new BaslikCubugu(this);
            Controls.Add(baslikCubugu);
            Motion.FadeInOnShow(this);
            Disposed += (gonderen, e) => personelMenusu.Dispose();
        }

        private readonly BaslikCubugu baslikCubugu;
        private readonly ContextMenuStrip personelMenusu = new ContextMenuStrip
        {
            ShowImageMargin = false, Font = new Font("Segoe UI", 10F), BackColor = Color.White,
            ForeColor = Tema.Murekkep, AccessibleName = "Personel girişi için ofis seçin"
        };

        // Kenarlıksız pencere: görev çubuğundan küçültme/geri getirme ve sağ tık menüsü için sistem stilleri,
        // ayrıca pencere gölgesi.
        protected override CreateParams CreateParams
        {
            get
            {
                var parametreler = base.CreateParams;
                parametreler.Style |= 0x00020000 /* WS_MINIMIZEBOX */ | 0x00080000 /* WS_SYSMENU */;
                parametreler.ClassStyle |= 0x00020000; // CS_DROPSHADOW
                return parametreler;
            }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            // Windows 11'de kenarlıksız pencerenin köşeleri de yuvarlak olsun (eski sürümlerde sessizce yok sayılır).
            try
            {
                int yuvarlak = 2; // DWMWCP_ROUND
                DwmSetWindowAttribute(Handle, 33 /* DWMWA_WINDOW_CORNER_PREFERENCE */, ref yuvarlak, sizeof(int));
            }
            catch (DllNotFoundException) { }
            catch (EntryPointNotFoundException) { }
        }

        [System.Runtime.InteropServices.DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr pencere, int ozellik, ref int deger, int boyut);

        private void girisButton_Click(object gonderen, EventArgs e) => SignIn(epostaText.Text, parolaText.Text);
        private void uyeDemoButton_Click(object gonderen, EventArgs e) => SignIn(RentalStore.DemoMember, RentalStore.MemberPassword);
        private void adminDemoButton_Click(object gonderen, EventArgs e) => SignIn(RentalStore.DemoAdmin, RentalStore.AdminPassword);
        // Personel düğmesi önce ofisi sorar; seçilen ofisin demo personeliyle giriş yapılır.
        private void personelDemoButton_Click(object gonderen, EventArgs e) => FormTools.Run(this, () =>
        {
            var hesaplar = depo.DemoStaffAccounts();
            if (hesaplar.Count == 0) throw new InvalidOperationException("Etkin demo personel hesabı bulunamadı.");
            personelMenusu.Items.Clear();
            foreach (var hesap in hesaplar)
                personelMenusu.Items.Add(new ToolStripMenuItem(hesap.Office.Replace("&", "&&"), null,
                    (oge, olay) => SignIn(hesap.Email, RentalStore.StaffPassword)) { Padding = new Padding(4, 6, 4, 6) });
            personelMenusu.Show(personelDemoButton, new Point(0, -4), ToolStripDropDownDirection.AboveRight);
        });
        private void parolaGoster_CheckedChanged(object gonderen, EventArgs e) => parolaText.UseSystemPasswordChar = !parolaGoster.Checked;

        private void SignIn(string epostaAdresi, string parola)
        {
            FormTools.RunInBackground(this, () => depo.Authenticate(epostaAdresi, parola), OpenDashboard,
                girisButton, "Giriş yapılıyor…", uyeDemoButton, personelDemoButton, adminDemoButton, kayitButton, parolaSifirlaButton);
        }

        private void kayitButton_Click(object gonderen, EventArgs e)
        {
            var kayitEkrani = new KayitFormu(depo, OpenDashboard, ShowLogin);
            SetContent(WorkspacePages.CreateSurface(kayitEkrani));
            kayitEkrani.Show();
            SetPageButtons(kayitEkrani);
        }

        private void parolaSifirlaButton_Click(object gonderen, EventArgs e)
        {
            var sifirlama = new ParolaSifirlamaFormu(depo, epostaText.Text, ShowLogin);
            SetContent(WorkspacePages.CreateSurface(sifirlama));
            sifirlama.Show();
            SetPageButtons(sifirlama);
        }

        private void OpenDashboard(Member uye)
        {
            var sayfalar = new WorkspacePages(this);
            if (uye.IsAdmin || uye.IsStaff)
            {
                // Personel aynı paneli kısıtlı hâliyle kullanır: üyeler ve raporlar sayfaları yoktur.
                var ana = new AdminFormu(depo, uye, sayfalar, ShowLogin);
                sayfalar.AddPage(WorkspacePage.Home, () => ana, f => ((AdminFormu)f).RefreshPage());
                sayfalar.AddPage(WorkspacePage.Offices, () => new OfislerFormu(depo, uye, sayfalar), f => ((OfislerFormu)f).RefreshPage());
                sayfalar.AddPage(WorkspacePage.Fleet, () => new FiloYonetimiFormu(depo, uye, sayfalar), f => ((FiloYonetimiFormu)f).RefreshPage());
                sayfalar.AddPage(WorkspacePage.RentalManagement, () => new KiralamaYonetimiFormu(depo, uye, sayfalar), f => ((KiralamaYonetimiFormu)f).RefreshPage());
                new TalepBildirimi(depo, uye, sayfalar); // sayfalarla birlikte kapanır
                if (uye.IsAdmin)
                {
                    sayfalar.AddPage(WorkspacePage.Members, () => new UyeYonetimiFormu(depo, uye, sayfalar), f => ((UyeYonetimiFormu)f).RefreshPage());
                    sayfalar.AddPage(WorkspacePage.Reports, () => new RaporFormu(depo, uye.Id, sayfalar), f => ((RaporFormu)f).RefreshPage());
                }
            }
            else
            {
                var ana = new AnaSayfaFormu(depo, uye, sayfalar, ShowLogin);
                sayfalar.AddPage(WorkspacePage.Home, () => ana, f => ((AnaSayfaFormu)f).RefreshPage());
                sayfalar.AddPage(WorkspacePage.Catalog, () => new AracKataloguFormu(depo, uye, sayfalar), f => ((AracKataloguFormu)f).RefreshPage());
                sayfalar.AddPage(WorkspacePage.Offices, () => new OfislerFormu(depo, uye, sayfalar), f => ((OfislerFormu)f).RefreshPage());
                sayfalar.AddPage(WorkspacePage.MyRentals, () => new KiralamalarimFormu(depo, uye, sayfalar), f => ((KiralamalarimFormu)f).RefreshPage());
                sayfalar.AddPage(WorkspacePage.Profile, () => new ProfilFormu(depo, uye, sayfalar), f => ((ProfilFormu)f).RefreshPage());
            }
            parolaText.Clear();
            parolaGoster.Checked = false;
            SetContent(sayfalar, calismaAlani: true);
            sayfalar.GoTo(WorkspacePage.Home);
        }

        private void SetContent(Control mevcut, bool calismaAlani = false)
        {
            AcceptButton = null;
            CancelButton = null;
            icerik?.Dispose();
            icerik = mevcut;
            bool giris = mevcut == null;
            foreach (Control denetim in girisDenetimleri) denetim.Visible = giris;
            if (giris) baslikCubugu?.EskiBoyutaDon();
            MaximizeBox = calismaAlani; // giriş, kayıt ve parola sıfırlama sabit boyutlu
            baslikCubugu?.Guncelle();
            AutoScroll = giris;
            AutoScrollMinSize = giris ? girisBoyutu : Size.Empty;
            var alan = Screen.FromControl(this).WorkingArea;
            var cerceve = SizeFromClientSize(Size.Empty);
            ClientSize = new Size(Math.Min(girisBoyutu.Width + (calismaAlani ? 220 : 0), alan.Width - cerceve.Width),
                Math.Min(girisBoyutu.Height + (calismaAlani ? 32 : 0), alan.Height - cerceve.Height));
            if (WindowState == FormWindowState.Normal)
                Location = new Point(Math.Max(alan.Left, Math.Min(Left, alan.Right - Width)),
                    Math.Max(alan.Top, Math.Min(Top, alan.Bottom - Height)));
            if (mevcut != null)
            {
                Controls.Add(mevcut);
                mevcut.BringToFront();
                if (!calismaAlani) Motion.SlideIn(mevcut);
            }
        }

        internal void SetPageButtons(Form sayfa)
        {
            AcceptButton = sayfa?.AcceptButton;
            CancelButton = sayfa?.CancelButton;
        }

        private void ShowLogin()
        {
            SetContent(null);
            ShowDemoControls();
            AcceptButton = girisButton;
            epostaText.Focus();
        }

        private void ShowDemoControls()
        {
            demoEtiket.Visible = uyeDemoButton.Visible = personelDemoButton.Visible = adminDemoButton.Visible = RentalStore.DemoEnabled;
        }
    }
}
