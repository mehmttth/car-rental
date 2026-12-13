using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace arackiralamaotomasyonu
{
    partial class AnaSayfaFormu
    {
        private IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.menuPanel = new Panel();
            this.markaLogo = new PictureBox();
            this.rolEtiket = new Label();
            this.anasayfaButton = new arackiralamaotomasyonu.YuvarlakDugme();
            this.katalogButton = new arackiralamaotomasyonu.YuvarlakDugme();
            this.ofislerButton = new YuvarlakDugme();
            this.kiralamaButton = new arackiralamaotomasyonu.YuvarlakDugme();
            this.profilButton = new arackiralamaotomasyonu.YuvarlakDugme();
            this.cikisButton = new arackiralamaotomasyonu.YuvarlakDugme();
            this.icerikDuzeni = new TableLayoutPanel();
            this.ustPanel = new Panel();
            this.baslik = new Label();
            this.aciklama = new Label();
            this.bannerPanel = new arackiralamaotomasyonu.YuvarlakPanel();
            this.bannerKategori = new Label();
            this.bannerMetin = new Label();
            this.inceleButton = new arackiralamaotomasyonu.YuvarlakDugme();
            this.bannerGorsel = new arackiralamaotomasyonu.KapakPanel();
            this.kpiDuzeni = new TableLayoutPanel();
            this.musaitPanel = new arackiralamaotomasyonu.YuvarlakPanel();
            this.musaitEtiket = new Label();
            this.musaitDeger = new Label();
            this.musaitAciklama = new Label();
            this.musaitIkon = new IkonKutusu();
            this.acikPanel = new arackiralamaotomasyonu.YuvarlakPanel();
            this.acikEtiket = new Label();
            this.acikDeger = new Label();
            this.acikAciklama = new Label();
            this.acikIkon = new IkonKutusu();
            this.tamamPanel = new arackiralamaotomasyonu.YuvarlakPanel();
            this.tamamEtiket = new Label();
            this.tamamDeger = new Label();
            this.tamamAciklama = new Label();
            this.tamamIkon = new IkonKutusu();
            this.yaklasanPanel = new arackiralamaotomasyonu.YuvarlakPanel();
            this.yaklasanBaslik = new Label();
            this.yaklasanMetin = new Label();
            this.menuPanel.SuspendLayout();
            this.icerikDuzeni.SuspendLayout();
            this.ustPanel.SuspendLayout();
            this.bannerPanel.SuspendLayout();
            this.kpiDuzeni.SuspendLayout();
            this.musaitPanel.SuspendLayout();
            this.acikPanel.SuspendLayout();
            this.tamamPanel.SuspendLayout();
            this.yaklasanPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuPanel
            // 
            this.menuPanel.BackColor = Color.FromArgb(10, 37, 64);
            this.menuPanel.Controls.Add(this.markaLogo);
            this.menuPanel.Controls.Add(this.rolEtiket);
            this.menuPanel.Controls.Add(this.anasayfaButton);
            this.menuPanel.Controls.Add(this.katalogButton);
            this.menuPanel.Controls.Add(this.ofislerButton);
            this.menuPanel.Controls.Add(this.kiralamaButton);
            this.menuPanel.Controls.Add(this.profilButton);
            this.menuPanel.Controls.Add(this.cikisButton);
            this.menuPanel.Dock = DockStyle.Left;
            this.menuPanel.Location = new Point(0, 0);
            this.menuPanel.Name = "menuPanel";
            this.menuPanel.Size = new Size(208, 700);
            this.menuPanel.TabIndex = 0;
            // 
            // markaLogo
            // 
            this.markaLogo.BackColor = Color.Transparent;
            this.markaLogo.Image = global::arackiralamaotomasyonu.Properties.Resources.Logo;
            this.markaLogo.Location = new Point(16, 16);
            this.markaLogo.Name = "markaLogo";
            this.markaLogo.Size = new Size(92, 44);
            this.markaLogo.SizeMode = PictureBoxSizeMode.Zoom;
            this.markaLogo.TabStop = false;
            // 
            // rolEtiket
            // 
            this.rolEtiket.BackColor = Color.Transparent;
            this.rolEtiket.Font = new Font("Segoe UI", 8.5F);
            this.rolEtiket.ForeColor = Color.FromArgb(169, 190, 220);
            this.rolEtiket.Location = new Point(20, 62);
            this.rolEtiket.Name = "rolEtiket";
            this.rolEtiket.Size = new Size(170, 18);
            this.rolEtiket.Text = "Üye paneli";
            this.rolEtiket.UseMnemonic = false;
            this.rolEtiket.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // anasayfaButton
            // 
            this.anasayfaButton.BackColor = Color.FromArgb(24, 89, 214);
            this.anasayfaButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.anasayfaButton.ForeColor = Color.White;
            this.anasayfaButton.Location = new Point(12, 96);
            this.anasayfaButton.Name = "anasayfaButton";
            this.anasayfaButton.Size = new Size(184, 44);
            this.anasayfaButton.TabIndex = 1;
            this.anasayfaButton.Text = "Ana sayfa";
            this.anasayfaButton.UseMnemonic = false;
            this.anasayfaButton.UseVisualStyleBackColor = false;
            this.anasayfaButton.TextAlign = ContentAlignment.MiddleLeft;
            this.anasayfaButton.Padding = new Padding(16, 0, 0, 0);
            this.anasayfaButton.Ikon = arackiralamaotomasyonu.IkonTuru.AnaSayfa;
            this.anasayfaButton.Click += new EventHandler(this.anasayfaButton_Click);
            // 
            // katalogButton
            // 
            this.katalogButton.BackColor = Color.FromArgb(10, 37, 64);
            this.katalogButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.katalogButton.ForeColor = Color.FromArgb(214, 226, 243);
            this.katalogButton.Location = new Point(12, 146);
            this.katalogButton.Name = "katalogButton";
            this.katalogButton.Size = new Size(184, 44);
            this.katalogButton.TabIndex = 2;
            this.katalogButton.Text = "Araç kataloğu";
            this.katalogButton.UseMnemonic = false;
            this.katalogButton.UseVisualStyleBackColor = false;
            this.katalogButton.TextAlign = ContentAlignment.MiddleLeft;
            this.katalogButton.Padding = new Padding(16, 0, 0, 0);
            this.katalogButton.Ikon = arackiralamaotomasyonu.IkonTuru.Arac;
            this.katalogButton.Click += new EventHandler(this.katalogButton_Click);
            // 
            // kiralamaButton
            // 
            this.ofislerButton.BackColor = Color.FromArgb(10, 37, 64);
            this.ofislerButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.ofislerButton.ForeColor = Color.FromArgb(214, 226, 243);
            this.ofislerButton.Location = new Point(12, 196);
            this.ofislerButton.Name = "ofislerButton";
            this.ofislerButton.Size = new Size(184, 44);
            this.ofislerButton.TabIndex = 3;
            this.ofislerButton.Text = "Ofislerimiz";
            this.ofislerButton.UseMnemonic = false;
            this.ofislerButton.UseVisualStyleBackColor = false;
            this.ofislerButton.TextAlign = ContentAlignment.MiddleLeft;
            this.ofislerButton.Padding = new Padding(16, 0, 0, 0);
            this.ofislerButton.Ikon = IkonTuru.Konum;
            this.ofislerButton.Click += new EventHandler(this.ofislerButton_Click);

            this.kiralamaButton.BackColor = Color.FromArgb(10, 37, 64);
            this.kiralamaButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.kiralamaButton.ForeColor = Color.FromArgb(214, 226, 243);
            this.kiralamaButton.Location = new Point(12, 246);
            this.kiralamaButton.Name = "kiralamaButton";
            this.kiralamaButton.Size = new Size(184, 44);
            this.kiralamaButton.TabIndex = 4;
            this.kiralamaButton.Text = "Kiralamalarım";
            this.kiralamaButton.UseMnemonic = false;
            this.kiralamaButton.UseVisualStyleBackColor = false;
            this.kiralamaButton.TextAlign = ContentAlignment.MiddleLeft;
            this.kiralamaButton.Padding = new Padding(16, 0, 0, 0);
            this.kiralamaButton.Ikon = arackiralamaotomasyonu.IkonTuru.Liste;
            this.kiralamaButton.Click += new EventHandler(this.kiralamaButton_Click);
            // 
            // profilButton
            // 
            this.profilButton.BackColor = Color.FromArgb(10, 37, 64);
            this.profilButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.profilButton.ForeColor = Color.FromArgb(214, 226, 243);
            this.profilButton.Location = new Point(12, 296);
            this.profilButton.Name = "profilButton";
            this.profilButton.Size = new Size(184, 44);
            this.profilButton.TabIndex = 5;
            this.profilButton.Text = "Profilim";
            this.profilButton.UseMnemonic = false;
            this.profilButton.UseVisualStyleBackColor = false;
            this.profilButton.TextAlign = ContentAlignment.MiddleLeft;
            this.profilButton.Padding = new Padding(16, 0, 0, 0);
            this.profilButton.Ikon = arackiralamaotomasyonu.IkonTuru.Kisi;
            this.profilButton.Click += new EventHandler(this.profilButton_Click);
            // 
            // cikisButton
            // 
            this.cikisButton.BackColor = Color.FromArgb(22, 52, 86);
            this.cikisButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.cikisButton.ForeColor = Color.FromArgb(214, 226, 243);
            this.cikisButton.Location = new Point(12, 632);
            this.cikisButton.Name = "cikisButton";
            this.cikisButton.Size = new Size(184, 44);
            this.cikisButton.TabIndex = 6;
            this.cikisButton.Text = "Oturumu kapat";
            this.cikisButton.UseMnemonic = false;
            this.cikisButton.UseVisualStyleBackColor = false;
            this.cikisButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.cikisButton.Ikon = arackiralamaotomasyonu.IkonTuru.Cikis;
            this.cikisButton.Click += new EventHandler(this.cikisButton_Click);
            // 
            // icerikDuzeni
            // 
            this.icerikDuzeni.AutoScroll = true;
            this.icerikDuzeni.BackColor = Color.FromArgb(244, 247, 252);
            this.icerikDuzeni.ColumnCount = 1;
            this.icerikDuzeni.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.icerikDuzeni.Controls.Add(this.ustPanel, 0, 0);
            this.icerikDuzeni.Controls.Add(this.bannerPanel, 0, 1);
            this.icerikDuzeni.Controls.Add(this.kpiDuzeni, 0, 2);
            this.icerikDuzeni.Controls.Add(this.yaklasanPanel, 0, 3);
            this.icerikDuzeni.Dock = DockStyle.Fill;
            this.icerikDuzeni.Location = new Point(208, 0);
            this.icerikDuzeni.Name = "icerikDuzeni";
            this.icerikDuzeni.Padding = new Padding(32, 24, 20, 16);
            this.icerikDuzeni.RowCount = 5;
            this.icerikDuzeni.RowStyles.Add(new RowStyle(SizeType.Absolute, 80F));
            this.icerikDuzeni.RowStyles.Add(new RowStyle(SizeType.Absolute, 252F));
            this.icerikDuzeni.RowStyles.Add(new RowStyle(SizeType.Absolute, 126F));
            this.icerikDuzeni.RowStyles.Add(new RowStyle(SizeType.Absolute, 96F));
            this.icerikDuzeni.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.icerikDuzeni.Size = new Size(912, 700);
            this.icerikDuzeni.TabIndex = 1;
            // 
            // ustPanel
            // 
            this.ustPanel.BackColor = Color.Transparent;
            this.ustPanel.Controls.Add(this.baslik);
            this.ustPanel.Controls.Add(this.aciklama);
            this.ustPanel.Dock = DockStyle.Fill;
            this.ustPanel.Margin = new Padding(0);
            this.ustPanel.Name = "ustPanel";
            this.ustPanel.Size = new Size(860, 80);
            this.ustPanel.TabIndex = 0;
            // 
            // baslik
            // 
            this.baslik.BackColor = Color.Transparent;
            this.baslik.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            this.baslik.ForeColor = Color.FromArgb(10, 37, 64);
            this.baslik.Location = new Point(0, 0);
            this.baslik.Name = "baslik";
            this.baslik.Size = new Size(600, 42);
            this.baslik.Text = "Hoş geldiniz";
            this.baslik.UseMnemonic = false;
            this.baslik.TextAlign = ContentAlignment.MiddleLeft;
            this.baslik.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            // 
            // aciklama
            // 
            this.aciklama.BackColor = Color.Transparent;
            this.aciklama.Font = new Font("Segoe UI", 10F);
            this.aciklama.ForeColor = Color.FromArgb(77, 93, 117);
            this.aciklama.Location = new Point(2, 42);
            this.aciklama.Name = "aciklama";
            this.aciklama.Size = new Size(600, 22);
            this.aciklama.Text = "Bir sonraki yolculuğunuzu planlayın ve kiralamalarınızı takip edin.";
            this.aciklama.UseMnemonic = false;
            this.aciklama.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            // 
            // bannerPanel
            // 
            this.bannerPanel.BackColor = Color.FromArgb(10, 37, 64);
            this.bannerPanel.Controls.Add(this.bannerKategori);
            this.bannerPanel.Controls.Add(this.bannerMetin);
            this.bannerPanel.Controls.Add(this.inceleButton);
            this.bannerPanel.Controls.Add(this.bannerGorsel);
            this.bannerPanel.Dock = DockStyle.Fill;
            this.bannerPanel.KenarRengi = Color.FromArgb(10, 37, 64);
            this.bannerPanel.Margin = new Padding(0, 0, 12, 12);
            this.bannerPanel.Name = "bannerPanel";
            this.bannerPanel.Size = new Size(848, 240);
            this.bannerPanel.TabIndex = 1;
            this.bannerPanel.Yaricap = 16;
            // 
            // bannerKategori
            // 
            this.bannerKategori.BackColor = Color.FromArgb(28, 61, 99);
            this.bannerKategori.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.bannerKategori.ForeColor = Color.FromArgb(195, 211, 234);
            this.bannerKategori.Location = new Point(32, 32);
            this.bannerKategori.Name = "bannerKategori";
            this.bannerKategori.Size = new Size(132, 26);
            this.bannerKategori.Text = "ARAÇ KİRALAMA";
            this.bannerKategori.UseMnemonic = false;
            this.bannerKategori.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // bannerMetin
            // 
            this.bannerMetin.BackColor = Color.Transparent;
            this.bannerMetin.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            this.bannerMetin.ForeColor = Color.White;
            this.bannerMetin.Location = new Point(28, 66);
            this.bannerMetin.Name = "bannerMetin";
            this.bannerMetin.Size = new Size(380, 96);
            this.bannerMetin.Text = "Yolculuğuna uygun\naracı bul.";
            this.bannerMetin.UseMnemonic = false;
            this.bannerMetin.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // inceleButton
            // 
            this.inceleButton.BackColor = Color.White;
            this.inceleButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.inceleButton.ForeColor = Color.FromArgb(10, 37, 64);
            this.inceleButton.Location = new Point(32, 172);
            this.inceleButton.Name = "inceleButton";
            this.inceleButton.Size = new Size(190, 46);
            this.inceleButton.TabIndex = 1;
            this.inceleButton.Text = "Araçları incele";
            this.inceleButton.UseMnemonic = false;
            this.inceleButton.UseVisualStyleBackColor = false;
            this.inceleButton.Ikon = arackiralamaotomasyonu.IkonTuru.Arac;
            this.inceleButton.Click += new EventHandler(this.katalogButton_Click);
            // 
            // bannerGorsel
            // 
            this.bannerGorsel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.bannerGorsel.BackColor = Color.FromArgb(10, 37, 64);
            this.bannerGorsel.BackgroundImage = global::arackiralamaotomasyonu.Properties.Resources.Banner;
            this.bannerGorsel.Location = new Point(420, 14);
            this.bannerGorsel.Name = "bannerGorsel";
            this.bannerGorsel.OdakY = 0.5F;
            this.bannerGorsel.Size = new Size(414, 212);
            this.bannerGorsel.TabIndex = 3;
            this.bannerGorsel.Yaricap = 12;
            // 
            // kpiDuzeni
            // 
            this.kpiDuzeni.ColumnCount = 3;
            this.kpiDuzeni.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
            this.kpiDuzeni.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
            this.kpiDuzeni.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
            this.kpiDuzeni.Controls.Add(this.musaitPanel, 0, 0);
            this.kpiDuzeni.Controls.Add(this.acikPanel, 1, 0);
            this.kpiDuzeni.Controls.Add(this.tamamPanel, 2, 0);
            this.kpiDuzeni.Dock = DockStyle.Fill;
            this.kpiDuzeni.Margin = new Padding(0);
            this.kpiDuzeni.Name = "kpiDuzeni";
            this.kpiDuzeni.RowCount = 1;
            this.kpiDuzeni.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.kpiDuzeni.Size = new Size(860, 126);
            this.kpiDuzeni.TabIndex = 2;
            // 
            // musaitPanel
            // 
            this.musaitPanel.BackColor = Color.White;
            this.musaitPanel.Controls.Add(this.musaitEtiket);
            this.musaitPanel.Controls.Add(this.musaitDeger);
            this.musaitPanel.Controls.Add(this.musaitAciklama);
            this.musaitPanel.Controls.Add(this.musaitIkon);
            this.musaitPanel.Dock = DockStyle.Fill;
            this.musaitPanel.Margin = new Padding(0, 0, 12, 12);
            this.musaitPanel.Name = "musaitPanel";
            this.musaitPanel.Size = new Size(274, 114);
            this.musaitPanel.TabIndex = 0;
            // 
            // musaitEtiket
            // 
            this.musaitEtiket.BackColor = Color.Transparent;
            this.musaitEtiket.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.musaitEtiket.ForeColor = Color.FromArgb(77, 93, 117);
            this.musaitEtiket.Location = new Point(84, 16);
            this.musaitEtiket.Name = "musaitEtiket";
            this.musaitEtiket.Size = new Size(172, 20);
            this.musaitEtiket.Text = "Kiralamaya açık araç";
            this.musaitEtiket.UseMnemonic = false;
            this.musaitEtiket.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            // 
            // musaitDeger
            // 
            this.musaitDeger.BackColor = Color.Transparent;
            this.musaitDeger.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            this.musaitDeger.ForeColor = Color.FromArgb(10, 37, 64);
            this.musaitDeger.Location = new Point(81, 38);
            this.musaitDeger.Name = "musaitDeger";
            this.musaitDeger.Size = new Size(176, 42);
            this.musaitDeger.Text = "0";
            this.musaitDeger.UseMnemonic = false;
            this.musaitDeger.TextAlign = ContentAlignment.MiddleLeft;
            this.musaitDeger.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            // 
            // musaitAciklama
            // 
            this.musaitAciklama.BackColor = Color.Transparent;
            this.musaitAciklama.Font = new Font("Segoe UI", 9F);
            this.musaitAciklama.ForeColor = Color.FromArgb(77, 93, 117);
            this.musaitAciklama.Location = new Point(84, 82);
            this.musaitAciklama.Name = "musaitAciklama";
            this.musaitAciklama.Size = new Size(172, 18);
            this.musaitAciklama.Text = "İstanbul ve Ankara";
            this.musaitAciklama.UseMnemonic = false;
            this.musaitAciklama.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            // 
            // musaitIkon
            // 
            this.musaitIkon.Ikon = arackiralamaotomasyonu.IkonTuru.Arac;
            this.musaitIkon.Location = new Point(20, 33);
            this.musaitIkon.Name = "musaitIkon";
            this.musaitIkon.Size = new Size(48, 48);
            this.musaitIkon.TabIndex = 3;
            // 
            // acikPanel
            // 
            this.acikPanel.BackColor = Color.White;
            this.acikPanel.Controls.Add(this.acikEtiket);
            this.acikPanel.Controls.Add(this.acikDeger);
            this.acikPanel.Controls.Add(this.acikAciklama);
            this.acikPanel.Controls.Add(this.acikIkon);
            this.acikPanel.Dock = DockStyle.Fill;
            this.acikPanel.Margin = new Padding(0, 0, 12, 12);
            this.acikPanel.Name = "acikPanel";
            this.acikPanel.Size = new Size(274, 114);
            this.acikPanel.TabIndex = 1;
            // 
            // acikEtiket
            // 
            this.acikEtiket.BackColor = Color.Transparent;
            this.acikEtiket.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.acikEtiket.ForeColor = Color.FromArgb(77, 93, 117);
            this.acikEtiket.Location = new Point(84, 16);
            this.acikEtiket.Name = "acikEtiket";
            this.acikEtiket.Size = new Size(172, 20);
            this.acikEtiket.Text = "Açık kiralamam";
            this.acikEtiket.UseMnemonic = false;
            this.acikEtiket.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            // 
            // acikDeger
            // 
            this.acikDeger.BackColor = Color.Transparent;
            this.acikDeger.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            this.acikDeger.ForeColor = Color.FromArgb(10, 37, 64);
            this.acikDeger.Location = new Point(81, 38);
            this.acikDeger.Name = "acikDeger";
            this.acikDeger.Size = new Size(176, 42);
            this.acikDeger.Text = "0";
            this.acikDeger.UseMnemonic = false;
            this.acikDeger.TextAlign = ContentAlignment.MiddleLeft;
            this.acikDeger.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            // 
            // acikAciklama
            // 
            this.acikAciklama.BackColor = Color.Transparent;
            this.acikAciklama.Font = new Font("Segoe UI", 9F);
            this.acikAciklama.ForeColor = Color.FromArgb(77, 93, 117);
            this.acikAciklama.Location = new Point(84, 82);
            this.acikAciklama.Name = "acikAciklama";
            this.acikAciklama.Size = new Size(172, 18);
            this.acikAciklama.Text = "Talep, onay ve teslim";
            this.acikAciklama.UseMnemonic = false;
            this.acikAciklama.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            // 
            // acikIkon
            // 
            this.acikIkon.Ikon = arackiralamaotomasyonu.IkonTuru.Takvim;
            this.acikIkon.Location = new Point(20, 33);
            this.acikIkon.Name = "acikIkon";
            this.acikIkon.Size = new Size(48, 48);
            this.acikIkon.TabIndex = 3;
            // 
            // tamamPanel
            // 
            this.tamamPanel.BackColor = Color.White;
            this.tamamPanel.Controls.Add(this.tamamEtiket);
            this.tamamPanel.Controls.Add(this.tamamDeger);
            this.tamamPanel.Controls.Add(this.tamamAciklama);
            this.tamamPanel.Controls.Add(this.tamamIkon);
            this.tamamPanel.Dock = DockStyle.Fill;
            this.tamamPanel.Margin = new Padding(0, 0, 12, 12);
            this.tamamPanel.Name = "tamamPanel";
            this.tamamPanel.Size = new Size(274, 114);
            this.tamamPanel.TabIndex = 2;
            // 
            // tamamEtiket
            // 
            this.tamamEtiket.BackColor = Color.Transparent;
            this.tamamEtiket.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.tamamEtiket.ForeColor = Color.FromArgb(77, 93, 117);
            this.tamamEtiket.Location = new Point(84, 16);
            this.tamamEtiket.Name = "tamamEtiket";
            this.tamamEtiket.Size = new Size(172, 20);
            this.tamamEtiket.Text = "Tamamlanan kiralamam";
            this.tamamEtiket.UseMnemonic = false;
            this.tamamEtiket.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            // 
            // tamamDeger
            // 
            this.tamamDeger.BackColor = Color.Transparent;
            this.tamamDeger.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            this.tamamDeger.ForeColor = Color.FromArgb(10, 37, 64);
            this.tamamDeger.Location = new Point(81, 38);
            this.tamamDeger.Name = "tamamDeger";
            this.tamamDeger.Size = new Size(176, 42);
            this.tamamDeger.Text = "0";
            this.tamamDeger.UseMnemonic = false;
            this.tamamDeger.TextAlign = ContentAlignment.MiddleLeft;
            this.tamamDeger.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            // 
            // tamamAciklama
            // 
            this.tamamAciklama.BackColor = Color.Transparent;
            this.tamamAciklama.Font = new Font("Segoe UI", 9F);
            this.tamamAciklama.ForeColor = Color.FromArgb(77, 93, 117);
            this.tamamAciklama.Location = new Point(84, 82);
            this.tamamAciklama.Name = "tamamAciklama";
            this.tamamAciklama.Size = new Size(172, 18);
            this.tamamAciklama.Text = "İade alınan araçlar";
            this.tamamAciklama.UseMnemonic = false;
            this.tamamAciklama.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            // 
            // tamamIkon
            // 
            this.tamamIkon.Ikon = arackiralamaotomasyonu.IkonTuru.Tamam;
            this.tamamIkon.Location = new Point(20, 33);
            this.tamamIkon.Name = "tamamIkon";
            this.tamamIkon.Size = new Size(48, 48);
            this.tamamIkon.TabIndex = 3;
            // 
            // yaklasanPanel
            // 
            this.yaklasanPanel.BackColor = Color.White;
            this.yaklasanPanel.Controls.Add(this.yaklasanBaslik);
            this.yaklasanPanel.Controls.Add(this.yaklasanMetin);
            this.yaklasanPanel.Dock = DockStyle.Fill;
            this.yaklasanPanel.Margin = new Padding(0, 0, 12, 0);
            this.yaklasanPanel.Name = "yaklasanPanel";
            this.yaklasanPanel.Size = new Size(848, 96);
            this.yaklasanPanel.TabIndex = 3;
            // 
            // yaklasanBaslik
            // 
            this.yaklasanBaslik.BackColor = Color.Transparent;
            this.yaklasanBaslik.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.yaklasanBaslik.ForeColor = Color.FromArgb(77, 93, 117);
            this.yaklasanBaslik.Location = new Point(20, 18);
            this.yaklasanBaslik.Name = "yaklasanBaslik";
            this.yaklasanBaslik.Size = new Size(300, 20);
            this.yaklasanBaslik.Text = "Sıradaki kiralamanız";
            this.yaklasanBaslik.UseMnemonic = false;
            this.yaklasanBaslik.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            // 
            // yaklasanMetin
            // 
            this.yaklasanMetin.BackColor = Color.Transparent;
            this.yaklasanMetin.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.yaklasanMetin.ForeColor = Color.FromArgb(10, 37, 64);
            this.yaklasanMetin.Location = new Point(20, 42);
            this.yaklasanMetin.Name = "yaklasanMetin";
            this.yaklasanMetin.Size = new Size(800, 34);
            this.yaklasanMetin.Text = "Henüz açık kiralamanız yok.";
            this.yaklasanMetin.UseMnemonic = false;
            this.yaklasanMetin.TextAlign = ContentAlignment.MiddleLeft;
            this.yaklasanMetin.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            // 
            // AnaSayfaFormu
            // 
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.BackColor = Color.FromArgb(244, 247, 252);
            this.ClientSize = new Size(1120, 700);
            this.Controls.Add(this.icerikDuzeni);
            this.Controls.Add(this.menuPanel);
            this.Font = new Font("Segoe UI", 9F);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "AnaSayfaFormu";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "DriveFlow | Üye Ana Sayfası";
            this.yaklasanPanel.ResumeLayout(false);
            this.tamamPanel.ResumeLayout(false);
            this.acikPanel.ResumeLayout(false);
            this.musaitPanel.ResumeLayout(false);
            this.kpiDuzeni.ResumeLayout(false);
            this.bannerPanel.ResumeLayout(false);
            this.ustPanel.ResumeLayout(false);
            this.icerikDuzeni.ResumeLayout(false);
            this.menuPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Panel menuPanel;
        private PictureBox markaLogo;
        private Label rolEtiket;
        private YuvarlakDugme anasayfaButton;
        private YuvarlakDugme katalogButton;
        private YuvarlakDugme ofislerButton;
        private YuvarlakDugme kiralamaButton;
        private YuvarlakDugme profilButton;
        private YuvarlakDugme cikisButton;
        private TableLayoutPanel icerikDuzeni;
        private Panel ustPanel;
        private Label baslik;
        private Label aciklama;
        private YuvarlakPanel bannerPanel;
        private Label bannerKategori;
        private Label bannerMetin;
        private YuvarlakDugme inceleButton;
        private KapakPanel bannerGorsel;
        private TableLayoutPanel kpiDuzeni;
        private YuvarlakPanel musaitPanel;
        private Label musaitEtiket;
        private Label musaitDeger;
        private Label musaitAciklama;
        private IkonKutusu musaitIkon;
        private YuvarlakPanel acikPanel;
        private Label acikEtiket;
        private Label acikDeger;
        private Label acikAciklama;
        private IkonKutusu acikIkon;
        private YuvarlakPanel tamamPanel;
        private Label tamamEtiket;
        private Label tamamDeger;
        private Label tamamAciklama;
        private IkonKutusu tamamIkon;
        private YuvarlakPanel yaklasanPanel;
        private Label yaklasanBaslik;
        private Label yaklasanMetin;
    }
}
