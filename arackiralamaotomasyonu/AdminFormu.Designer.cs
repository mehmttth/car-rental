using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace arackiralamaotomasyonu
{
    partial class AdminFormu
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
            this.filoButton = new arackiralamaotomasyonu.YuvarlakDugme();
            this.kiralamaButton = new arackiralamaotomasyonu.YuvarlakDugme();
            this.uyeButton = new arackiralamaotomasyonu.YuvarlakDugme();
            this.raporButton = new arackiralamaotomasyonu.YuvarlakDugme();
            this.cikisButton = new arackiralamaotomasyonu.YuvarlakDugme();
            this.icerikDuzeni = new TableLayoutPanel();
            this.ustPanel = new Panel();
            this.baslik = new Label();
            this.aciklama = new Label();
            this.gecikenButton = new arackiralamaotomasyonu.YuvarlakDugme();
            this.taleplereGitButton = new arackiralamaotomasyonu.YuvarlakDugme();
            this.kpiDuzeni = new TableLayoutPanel();
            this.filoPanel = new arackiralamaotomasyonu.YuvarlakPanel();
            this.filoEtiket = new Label();
            this.filoDeger = new Label();
            this.filoAciklama = new Label();
            this.filoIkon = new IkonKutusu();
            this.bekleyenPanel = new arackiralamaotomasyonu.YuvarlakPanel();
            this.bekleyenEtiket = new Label();
            this.bekleyenDeger = new Label();
            this.bekleyenAciklama = new Label();
            this.bekleyenIkon = new IkonKutusu();
            this.teslimPanel = new arackiralamaotomasyonu.YuvarlakPanel();
            this.teslimEtiket = new Label();
            this.teslimDeger = new Label();
            this.teslimAciklama = new Label();
            this.teslimIkon = new IkonKutusu();
            this.uyePanel = new arackiralamaotomasyonu.YuvarlakPanel();
            this.uyeEtiket = new Label();
            this.uyeDeger = new Label();
            this.uyeAciklama = new Label();
            this.uyeIkon = new IkonKutusu();
            this.iadePanel = new arackiralamaotomasyonu.YuvarlakPanel();
            this.iadeEtiket = new Label();
            this.iadeDeger = new Label();
            this.iadeAciklama = new Label();
            this.iadeIkon = new IkonKutusu();
            this.tutarPanel = new arackiralamaotomasyonu.YuvarlakPanel();
            this.tutarEtiket = new Label();
            this.tutarDeger = new Label();
            this.tutarAciklama = new Label();
            this.tutarIkon = new IkonKutusu();
            this.grafikDuzeni = new TableLayoutPanel();
            this.gelirPanel = new arackiralamaotomasyonu.YuvarlakPanel();
            this.gelirBaslik = new Label();
            this.gelirAlt = new Label();
            this.gelirGrafik = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.filoDurumPanel = new arackiralamaotomasyonu.YuvarlakPanel();
            this.filoDurumBaslik = new Label();
            this.filoDurumAlt = new Label();
            this.filoGrafik = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.takipPanel = new arackiralamaotomasyonu.YuvarlakPanel();
            this.takipIkon = new IkonKutusu();
            this.takipBaslik = new Label();
            this.takipMetin = new Label();
            ((ISupportInitialize)(this.gelirGrafik)).BeginInit();
            ((ISupportInitialize)(this.filoGrafik)).BeginInit();
            this.menuPanel.SuspendLayout();
            this.icerikDuzeni.SuspendLayout();
            this.ustPanel.SuspendLayout();
            this.kpiDuzeni.SuspendLayout();
            this.filoPanel.SuspendLayout();
            this.bekleyenPanel.SuspendLayout();
            this.teslimPanel.SuspendLayout();
            this.uyePanel.SuspendLayout();
            this.iadePanel.SuspendLayout();
            this.tutarPanel.SuspendLayout();
            this.grafikDuzeni.SuspendLayout();
            this.gelirPanel.SuspendLayout();
            this.filoDurumPanel.SuspendLayout();
            this.takipPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuPanel
            // 
            this.menuPanel.BackColor = Color.FromArgb(10, 37, 64);
            this.menuPanel.Controls.Add(this.markaLogo);
            this.menuPanel.Controls.Add(this.rolEtiket);
            this.menuPanel.Controls.Add(this.anasayfaButton);
            this.menuPanel.Controls.Add(this.filoButton);
            this.menuPanel.Controls.Add(this.kiralamaButton);
            this.menuPanel.Controls.Add(this.uyeButton);
            this.menuPanel.Controls.Add(this.raporButton);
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
            this.rolEtiket.Text = "Yönetici paneli";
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
            this.anasayfaButton.Text = "Yönetim özeti";
            this.anasayfaButton.UseMnemonic = false;
            this.anasayfaButton.UseVisualStyleBackColor = false;
            this.anasayfaButton.TextAlign = ContentAlignment.MiddleLeft;
            this.anasayfaButton.Padding = new Padding(16, 0, 0, 0);
            this.anasayfaButton.Ikon = arackiralamaotomasyonu.IkonTuru.Pano;
            this.anasayfaButton.Click += new EventHandler(this.anasayfaButton_Click);
            // 
            // filoButton
            // 
            this.filoButton.BackColor = Color.FromArgb(10, 37, 64);
            this.filoButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.filoButton.ForeColor = Color.FromArgb(214, 226, 243);
            this.filoButton.Location = new Point(12, 146);
            this.filoButton.Name = "filoButton";
            this.filoButton.Size = new Size(184, 44);
            this.filoButton.TabIndex = 2;
            this.filoButton.Text = "Filo yönetimi";
            this.filoButton.UseMnemonic = false;
            this.filoButton.UseVisualStyleBackColor = false;
            this.filoButton.TextAlign = ContentAlignment.MiddleLeft;
            this.filoButton.Padding = new Padding(16, 0, 0, 0);
            this.filoButton.Ikon = arackiralamaotomasyonu.IkonTuru.Arac;
            this.filoButton.Click += new EventHandler(this.filoButton_Click);
            // 
            // kiralamaButton
            // 
            this.kiralamaButton.BackColor = Color.FromArgb(10, 37, 64);
            this.kiralamaButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.kiralamaButton.ForeColor = Color.FromArgb(214, 226, 243);
            this.kiralamaButton.Location = new Point(12, 196);
            this.kiralamaButton.Name = "kiralamaButton";
            this.kiralamaButton.Size = new Size(184, 44);
            this.kiralamaButton.TabIndex = 3;
            this.kiralamaButton.Text = "Kiralama yönetimi";
            this.kiralamaButton.UseMnemonic = false;
            this.kiralamaButton.UseVisualStyleBackColor = false;
            this.kiralamaButton.TextAlign = ContentAlignment.MiddleLeft;
            this.kiralamaButton.Padding = new Padding(16, 0, 0, 0);
            this.kiralamaButton.Ikon = arackiralamaotomasyonu.IkonTuru.Takvim;
            this.kiralamaButton.Click += new EventHandler(this.kiralamaButton_Click);
            // 
            // uyeButton
            // 
            this.uyeButton.BackColor = Color.FromArgb(10, 37, 64);
            this.uyeButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.uyeButton.ForeColor = Color.FromArgb(214, 226, 243);
            this.uyeButton.Location = new Point(12, 246);
            this.uyeButton.Name = "uyeButton";
            this.uyeButton.Size = new Size(184, 44);
            this.uyeButton.TabIndex = 4;
            this.uyeButton.Text = "Üyeler";
            this.uyeButton.UseMnemonic = false;
            this.uyeButton.UseVisualStyleBackColor = false;
            this.uyeButton.TextAlign = ContentAlignment.MiddleLeft;
            this.uyeButton.Padding = new Padding(16, 0, 0, 0);
            this.uyeButton.Ikon = arackiralamaotomasyonu.IkonTuru.Kisiler;
            this.uyeButton.Click += new EventHandler(this.uyeButton_Click);
            // 
            // raporButton
            // 
            this.raporButton.BackColor = Color.FromArgb(10, 37, 64);
            this.raporButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.raporButton.ForeColor = Color.FromArgb(214, 226, 243);
            this.raporButton.Location = new Point(12, 296);
            this.raporButton.Name = "raporButton";
            this.raporButton.Size = new Size(184, 44);
            this.raporButton.TabIndex = 5;
            this.raporButton.Text = "Raporlar";
            this.raporButton.UseMnemonic = false;
            this.raporButton.UseVisualStyleBackColor = false;
            this.raporButton.TextAlign = ContentAlignment.MiddleLeft;
            this.raporButton.Padding = new Padding(16, 0, 0, 0);
            this.raporButton.Ikon = arackiralamaotomasyonu.IkonTuru.Rapor;
            this.raporButton.Click += new EventHandler(this.raporButton_Click);
            // 
            // ofislerButton
            //
            this.ofislerButton = new YuvarlakDugme
            {
                BackColor = Color.FromArgb(10, 37, 64),
                ForeColor = Color.FromArgb(214, 226, 243),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Location = new Point(12, 346), Size = new Size(184, 44),
                Name = "ofislerButton", TabIndex = 6, Text = "Ofislerimiz",
                UseMnemonic = false, UseVisualStyleBackColor = false,
                TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(16, 0, 0, 0),
                Ikon = IkonTuru.Konum
            };
            this.ofislerButton.Click += new EventHandler(this.ofislerButton_Click);
            this.menuPanel.Controls.Add(this.ofislerButton);
            //
            // cikisButton
            // 
            this.cikisButton.BackColor = Color.FromArgb(22, 52, 86);
            this.cikisButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.cikisButton.ForeColor = Color.FromArgb(214, 226, 243);
            this.cikisButton.Location = new Point(12, 632);
            this.cikisButton.Name = "cikisButton";
            this.cikisButton.Size = new Size(184, 44);
            this.cikisButton.TabIndex = 7;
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
            this.icerikDuzeni.Controls.Add(this.kpiDuzeni, 0, 1);
            this.icerikDuzeni.Controls.Add(this.grafikDuzeni, 0, 2);
            this.icerikDuzeni.Controls.Add(this.takipPanel, 0, 3);
            this.icerikDuzeni.Dock = DockStyle.Fill;
            this.icerikDuzeni.Location = new Point(208, 0);
            this.icerikDuzeni.Name = "icerikDuzeni";
            this.icerikDuzeni.Padding = new Padding(32, 24, 20, 16);
            this.icerikDuzeni.RowCount = 5;
            this.icerikDuzeni.RowStyles.Add(new RowStyle(SizeType.Absolute, 80F));
            this.icerikDuzeni.RowStyles.Add(new RowStyle(SizeType.Absolute, 228F));
            this.icerikDuzeni.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.icerikDuzeni.RowStyles.Add(new RowStyle(SizeType.Absolute, 92F));
            this.icerikDuzeni.RowStyles.Add(new RowStyle(SizeType.Absolute, 0F));
            this.icerikDuzeni.Size = new Size(912, 700);
            this.icerikDuzeni.TabIndex = 1;
            // 
            // ustPanel
            // 
            this.ustPanel.BackColor = Color.Transparent;
            this.ustPanel.Controls.Add(this.baslik);
            this.ustPanel.Controls.Add(this.aciklama);
            this.ustPanel.Controls.Add(this.taleplereGitButton);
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
            this.baslik.Size = new Size(440, 42);
            this.baslik.Text = "Yönetim özeti";
            this.baslik.UseMnemonic = false;
            this.baslik.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // aciklama
            // 
            this.aciklama.BackColor = Color.Transparent;
            this.aciklama.Font = new Font("Segoe UI", 10F);
            this.aciklama.ForeColor = Color.FromArgb(77, 93, 117);
            this.aciklama.Location = new Point(2, 42);
            this.aciklama.Name = "aciklama";
            this.aciklama.Size = new Size(440, 22);
            this.aciklama.Text = "Filo durumunu ve kiralama operasyonunu takip edin.";
            this.aciklama.UseMnemonic = false;
            // 
            // gecikenButton
            // 
            this.gecikenButton.BackColor = Color.White;
            this.gecikenButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.gecikenButton.ForeColor = Color.FromArgb(10, 37, 64);
            this.gecikenButton.Location = new Point(654, 24);
            this.gecikenButton.Name = "gecikenButton";
            this.gecikenButton.Size = new Size(170, 44);
            this.gecikenButton.TabIndex = 3;
            this.gecikenButton.Text = "Gecikenleri gör";
            this.gecikenButton.UseMnemonic = false;
            this.gecikenButton.UseVisualStyleBackColor = false;
            this.gecikenButton.FlatAppearance.BorderColor = Color.FromArgb(196, 211, 234);
            this.gecikenButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.gecikenButton.Ikon = arackiralamaotomasyonu.IkonTuru.Saat;
            this.gecikenButton.Click += new EventHandler(this.gecikenButton_Click);
            // 
            // taleplereGitButton
            // 
            this.taleplereGitButton.BackColor = Color.FromArgb(24, 89, 214);
            this.taleplereGitButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.taleplereGitButton.ForeColor = Color.White;
            this.taleplereGitButton.Location = new Point(630, 8);
            this.taleplereGitButton.Name = "taleplereGitButton";
            this.taleplereGitButton.Size = new Size(218, 44);
            this.taleplereGitButton.TabIndex = 2;
            this.taleplereGitButton.Text = "Kiralama yönetimine git";
            this.taleplereGitButton.UseMnemonic = false;
            this.taleplereGitButton.UseVisualStyleBackColor = false;
            this.taleplereGitButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.taleplereGitButton.Ikon = arackiralamaotomasyonu.IkonTuru.Takvim;
            this.taleplereGitButton.Click += new EventHandler(this.kiralamaButton_Click);
            // 
            // kpiDuzeni
            // 
            this.kpiDuzeni.ColumnCount = 3;
            this.kpiDuzeni.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
            this.kpiDuzeni.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
            this.kpiDuzeni.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
            this.kpiDuzeni.Controls.Add(this.filoPanel, 0, 0);
            this.kpiDuzeni.Controls.Add(this.bekleyenPanel, 1, 0);
            this.kpiDuzeni.Controls.Add(this.teslimPanel, 2, 0);
            this.kpiDuzeni.Controls.Add(this.uyePanel, 0, 1);
            this.kpiDuzeni.Controls.Add(this.iadePanel, 1, 1);
            this.kpiDuzeni.Controls.Add(this.tutarPanel, 2, 1);
            this.kpiDuzeni.Dock = DockStyle.Fill;
            this.kpiDuzeni.Margin = new Padding(0);
            this.kpiDuzeni.Name = "kpiDuzeni";
            this.kpiDuzeni.RowCount = 2;
            this.kpiDuzeni.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            this.kpiDuzeni.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            this.kpiDuzeni.Size = new Size(860, 228);
            this.kpiDuzeni.TabIndex = 1;
            // 
            // filoPanel
            // 
            this.filoPanel.BackColor = Color.White;
            this.filoPanel.Controls.Add(this.filoEtiket);
            this.filoPanel.Controls.Add(this.filoDeger);
            this.filoPanel.Controls.Add(this.filoAciklama);
            this.filoPanel.Controls.Add(this.filoIkon);
            this.filoPanel.Dock = DockStyle.Fill;
            this.filoPanel.Margin = new Padding(0, 0, 12, 12);
            this.filoPanel.Name = "filoPanel";
            this.filoPanel.Size = new Size(274, 102);
            this.filoPanel.TabIndex = 0;
            // 
            // filoEtiket
            // 
            this.filoEtiket.BackColor = Color.Transparent;
            this.filoEtiket.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.filoEtiket.ForeColor = Color.FromArgb(77, 93, 117);
            this.filoEtiket.Location = new Point(84, 14);
            this.filoEtiket.Name = "filoEtiket";
            this.filoEtiket.Size = new Size(172, 20);
            this.filoEtiket.Text = "Filo büyüklüğü";
            this.filoEtiket.UseMnemonic = false;
            this.filoEtiket.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            // 
            // filoDeger
            // 
            this.filoDeger.BackColor = Color.Transparent;
            this.filoDeger.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            this.filoDeger.ForeColor = Color.FromArgb(10, 37, 64);
            this.filoDeger.Location = new Point(81, 34);
            this.filoDeger.Name = "filoDeger";
            this.filoDeger.Size = new Size(176, 40);
            this.filoDeger.Text = "0";
            this.filoDeger.UseMnemonic = false;
            this.filoDeger.TextAlign = ContentAlignment.MiddleLeft;
            this.filoDeger.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            // 
            // filoAciklama
            // 
            this.filoAciklama.BackColor = Color.Transparent;
            this.filoAciklama.Font = new Font("Segoe UI", 9F);
            this.filoAciklama.ForeColor = Color.FromArgb(77, 93, 117);
            this.filoAciklama.Location = new Point(84, 74);
            this.filoAciklama.Name = "filoAciklama";
            this.filoAciklama.Size = new Size(172, 18);
            this.filoAciklama.Text = "Arşiv dışındaki araçlar";
            this.filoAciklama.UseMnemonic = false;
            this.filoAciklama.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            // 
            // filoIkon
            // 
            this.filoIkon.Ikon = arackiralamaotomasyonu.IkonTuru.Arac;
            this.filoIkon.Location = new Point(20, 27);
            this.filoIkon.Name = "filoIkon";
            this.filoIkon.Size = new Size(48, 48);
            this.filoIkon.TabIndex = 3;
            // 
            // bekleyenPanel
            // 
            this.bekleyenPanel.BackColor = Color.White;
            this.bekleyenPanel.Controls.Add(this.bekleyenEtiket);
            this.bekleyenPanel.Controls.Add(this.bekleyenDeger);
            this.bekleyenPanel.Controls.Add(this.bekleyenAciklama);
            this.bekleyenPanel.Controls.Add(this.bekleyenIkon);
            this.bekleyenPanel.Dock = DockStyle.Fill;
            this.bekleyenPanel.Margin = new Padding(0, 0, 12, 12);
            this.bekleyenPanel.Name = "bekleyenPanel";
            this.bekleyenPanel.Size = new Size(274, 102);
            this.bekleyenPanel.TabIndex = 1;
            // 
            // bekleyenEtiket
            // 
            this.bekleyenEtiket.BackColor = Color.Transparent;
            this.bekleyenEtiket.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.bekleyenEtiket.ForeColor = Color.FromArgb(77, 93, 117);
            this.bekleyenEtiket.Location = new Point(84, 14);
            this.bekleyenEtiket.Name = "bekleyenEtiket";
            this.bekleyenEtiket.Size = new Size(172, 20);
            this.bekleyenEtiket.Text = "Onay bekleyen";
            this.bekleyenEtiket.UseMnemonic = false;
            this.bekleyenEtiket.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            // 
            // bekleyenDeger
            // 
            this.bekleyenDeger.BackColor = Color.Transparent;
            this.bekleyenDeger.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            this.bekleyenDeger.ForeColor = Color.FromArgb(10, 37, 64);
            this.bekleyenDeger.Location = new Point(81, 34);
            this.bekleyenDeger.Name = "bekleyenDeger";
            this.bekleyenDeger.Size = new Size(176, 40);
            this.bekleyenDeger.Text = "0";
            this.bekleyenDeger.UseMnemonic = false;
            this.bekleyenDeger.TextAlign = ContentAlignment.MiddleLeft;
            this.bekleyenDeger.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            // 
            // bekleyenAciklama
            // 
            this.bekleyenAciklama.BackColor = Color.Transparent;
            this.bekleyenAciklama.Font = new Font("Segoe UI", 9F);
            this.bekleyenAciklama.ForeColor = Color.FromArgb(77, 93, 117);
            this.bekleyenAciklama.Location = new Point(84, 74);
            this.bekleyenAciklama.Name = "bekleyenAciklama";
            this.bekleyenAciklama.Size = new Size(172, 18);
            this.bekleyenAciklama.Text = "Yeni kiralama talepleri";
            this.bekleyenAciklama.UseMnemonic = false;
            this.bekleyenAciklama.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            // 
            // bekleyenIkon
            // 
            this.bekleyenIkon.Ikon = arackiralamaotomasyonu.IkonTuru.Saat;
            this.bekleyenIkon.Location = new Point(20, 27);
            this.bekleyenIkon.Name = "bekleyenIkon";
            this.bekleyenIkon.Size = new Size(48, 48);
            this.bekleyenIkon.TabIndex = 3;
            // 
            // teslimPanel
            // 
            this.teslimPanel.BackColor = Color.White;
            this.teslimPanel.Controls.Add(this.teslimEtiket);
            this.teslimPanel.Controls.Add(this.teslimDeger);
            this.teslimPanel.Controls.Add(this.teslimAciklama);
            this.teslimPanel.Controls.Add(this.teslimIkon);
            this.teslimPanel.Dock = DockStyle.Fill;
            this.teslimPanel.Margin = new Padding(0, 0, 12, 12);
            this.teslimPanel.Name = "teslimPanel";
            this.teslimPanel.Size = new Size(274, 102);
            this.teslimPanel.TabIndex = 2;
            // 
            // teslimEtiket
            // 
            this.teslimEtiket.BackColor = Color.Transparent;
            this.teslimEtiket.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.teslimEtiket.ForeColor = Color.FromArgb(77, 93, 117);
            this.teslimEtiket.Location = new Point(84, 14);
            this.teslimEtiket.Name = "teslimEtiket";
            this.teslimEtiket.Size = new Size(172, 20);
            this.teslimEtiket.Text = "Teslim edilen";
            this.teslimEtiket.UseMnemonic = false;
            this.teslimEtiket.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            // 
            // teslimDeger
            // 
            this.teslimDeger.BackColor = Color.Transparent;
            this.teslimDeger.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            this.teslimDeger.ForeColor = Color.FromArgb(10, 37, 64);
            this.teslimDeger.Location = new Point(81, 34);
            this.teslimDeger.Name = "teslimDeger";
            this.teslimDeger.Size = new Size(176, 40);
            this.teslimDeger.Text = "0";
            this.teslimDeger.UseMnemonic = false;
            this.teslimDeger.TextAlign = ContentAlignment.MiddleLeft;
            this.teslimDeger.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            // 
            // teslimAciklama
            // 
            this.teslimAciklama.BackColor = Color.Transparent;
            this.teslimAciklama.Font = new Font("Segoe UI", 9F);
            this.teslimAciklama.ForeColor = Color.FromArgb(77, 93, 117);
            this.teslimAciklama.Location = new Point(84, 74);
            this.teslimAciklama.Name = "teslimAciklama";
            this.teslimAciklama.Size = new Size(172, 18);
            this.teslimAciklama.Text = "İadesi beklenen araçlar";
            this.teslimAciklama.UseMnemonic = false;
            this.teslimAciklama.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            // 
            // teslimIkon
            // 
            this.teslimIkon.Ikon = arackiralamaotomasyonu.IkonTuru.Teslim;
            this.teslimIkon.Location = new Point(20, 27);
            this.teslimIkon.Name = "teslimIkon";
            this.teslimIkon.Size = new Size(48, 48);
            this.teslimIkon.TabIndex = 3;
            // 
            // uyePanel
            // 
            this.uyePanel.BackColor = Color.White;
            this.uyePanel.Controls.Add(this.uyeEtiket);
            this.uyePanel.Controls.Add(this.uyeDeger);
            this.uyePanel.Controls.Add(this.uyeAciklama);
            this.uyePanel.Controls.Add(this.uyeIkon);
            this.uyePanel.Dock = DockStyle.Fill;
            this.uyePanel.Margin = new Padding(0, 0, 12, 12);
            this.uyePanel.Name = "uyePanel";
            this.uyePanel.Size = new Size(274, 102);
            this.uyePanel.TabIndex = 3;
            // 
            // uyeEtiket
            // 
            this.uyeEtiket.BackColor = Color.Transparent;
            this.uyeEtiket.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.uyeEtiket.ForeColor = Color.FromArgb(77, 93, 117);
            this.uyeEtiket.Location = new Point(84, 14);
            this.uyeEtiket.Name = "uyeEtiket";
            this.uyeEtiket.Size = new Size(172, 20);
            this.uyeEtiket.Text = "Aktif üye";
            this.uyeEtiket.UseMnemonic = false;
            this.uyeEtiket.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            // 
            // uyeDeger
            // 
            this.uyeDeger.BackColor = Color.Transparent;
            this.uyeDeger.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            this.uyeDeger.ForeColor = Color.FromArgb(10, 37, 64);
            this.uyeDeger.Location = new Point(81, 34);
            this.uyeDeger.Name = "uyeDeger";
            this.uyeDeger.Size = new Size(176, 40);
            this.uyeDeger.Text = "0";
            this.uyeDeger.UseMnemonic = false;
            this.uyeDeger.TextAlign = ContentAlignment.MiddleLeft;
            this.uyeDeger.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            // 
            // uyeAciklama
            // 
            this.uyeAciklama.BackColor = Color.Transparent;
            this.uyeAciklama.Font = new Font("Segoe UI", 9F);
            this.uyeAciklama.ForeColor = Color.FromArgb(77, 93, 117);
            this.uyeAciklama.Location = new Point(84, 74);
            this.uyeAciklama.Name = "uyeAciklama";
            this.uyeAciklama.Size = new Size(172, 18);
            this.uyeAciklama.Text = "Giriş yapabilen üyeler";
            this.uyeAciklama.UseMnemonic = false;
            this.uyeAciklama.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            // 
            // uyeIkon
            // 
            this.uyeIkon.Ikon = arackiralamaotomasyonu.IkonTuru.Kisiler;
            this.uyeIkon.Location = new Point(20, 27);
            this.uyeIkon.Name = "uyeIkon";
            this.uyeIkon.Size = new Size(48, 48);
            this.uyeIkon.TabIndex = 3;
            // 
            // iadePanel
            // 
            this.iadePanel.BackColor = Color.White;
            this.iadePanel.Controls.Add(this.iadeEtiket);
            this.iadePanel.Controls.Add(this.iadeDeger);
            this.iadePanel.Controls.Add(this.iadeAciklama);
            this.iadePanel.Controls.Add(this.iadeIkon);
            this.iadePanel.Dock = DockStyle.Fill;
            this.iadePanel.Margin = new Padding(0, 0, 12, 12);
            this.iadePanel.Name = "iadePanel";
            this.iadePanel.Size = new Size(274, 102);
            this.iadePanel.TabIndex = 4;
            // 
            // iadeEtiket
            // 
            this.iadeEtiket.BackColor = Color.Transparent;
            this.iadeEtiket.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.iadeEtiket.ForeColor = Color.FromArgb(77, 93, 117);
            this.iadeEtiket.Location = new Point(84, 14);
            this.iadeEtiket.Name = "iadeEtiket";
            this.iadeEtiket.Size = new Size(172, 20);
            this.iadeEtiket.Text = "İade alınan";
            this.iadeEtiket.UseMnemonic = false;
            this.iadeEtiket.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            // 
            // iadeDeger
            // 
            this.iadeDeger.BackColor = Color.Transparent;
            this.iadeDeger.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            this.iadeDeger.ForeColor = Color.FromArgb(10, 37, 64);
            this.iadeDeger.Location = new Point(81, 34);
            this.iadeDeger.Name = "iadeDeger";
            this.iadeDeger.Size = new Size(176, 40);
            this.iadeDeger.Text = "0";
            this.iadeDeger.UseMnemonic = false;
            this.iadeDeger.TextAlign = ContentAlignment.MiddleLeft;
            this.iadeDeger.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            // 
            // iadeAciklama
            // 
            this.iadeAciklama.BackColor = Color.Transparent;
            this.iadeAciklama.Font = new Font("Segoe UI", 9F);
            this.iadeAciklama.ForeColor = Color.FromArgb(77, 93, 117);
            this.iadeAciklama.Location = new Point(84, 74);
            this.iadeAciklama.Name = "iadeAciklama";
            this.iadeAciklama.Size = new Size(172, 18);
            this.iadeAciklama.Text = "Tamamlanan kiralamalar";
            this.iadeAciklama.UseMnemonic = false;
            this.iadeAciklama.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            // 
            // iadeIkon
            // 
            this.iadeIkon.Ikon = arackiralamaotomasyonu.IkonTuru.IadeAl;
            this.iadeIkon.Location = new Point(20, 27);
            this.iadeIkon.Name = "iadeIkon";
            this.iadeIkon.Size = new Size(48, 48);
            this.iadeIkon.TabIndex = 3;
            // 
            // tutarPanel
            // 
            this.tutarPanel.BackColor = Color.White;
            this.tutarPanel.Controls.Add(this.tutarEtiket);
            this.tutarPanel.Controls.Add(this.tutarDeger);
            this.tutarPanel.Controls.Add(this.tutarAciklama);
            this.tutarPanel.Controls.Add(this.tutarIkon);
            this.tutarPanel.Dock = DockStyle.Fill;
            this.tutarPanel.Margin = new Padding(0, 0, 12, 12);
            this.tutarPanel.Name = "tutarPanel";
            this.tutarPanel.Size = new Size(274, 102);
            this.tutarPanel.TabIndex = 5;
            // 
            // tutarEtiket
            // 
            this.tutarEtiket.BackColor = Color.Transparent;
            this.tutarEtiket.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.tutarEtiket.ForeColor = Color.FromArgb(77, 93, 117);
            this.tutarEtiket.Location = new Point(84, 14);
            this.tutarEtiket.Name = "tutarEtiket";
            this.tutarEtiket.Size = new Size(172, 20);
            this.tutarEtiket.Text = "Kiralama tutarı";
            this.tutarEtiket.UseMnemonic = false;
            this.tutarEtiket.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            // 
            // tutarDeger
            // 
            this.tutarDeger.BackColor = Color.Transparent;
            this.tutarDeger.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            this.tutarDeger.ForeColor = Color.FromArgb(10, 37, 64);
            this.tutarDeger.Location = new Point(81, 34);
            this.tutarDeger.Name = "tutarDeger";
            this.tutarDeger.Size = new Size(176, 40);
            this.tutarDeger.Text = "0";
            this.tutarDeger.UseMnemonic = false;
            this.tutarDeger.TextAlign = ContentAlignment.MiddleLeft;
            this.tutarDeger.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            // 
            // tutarAciklama
            // 
            this.tutarAciklama.BackColor = Color.Transparent;
            this.tutarAciklama.Font = new Font("Segoe UI", 9F);
            this.tutarAciklama.ForeColor = Color.FromArgb(77, 93, 117);
            this.tutarAciklama.Location = new Point(84, 74);
            this.tutarAciklama.Name = "tutarAciklama";
            this.tutarAciklama.Size = new Size(172, 18);
            this.tutarAciklama.Text = "Tamamlanan kayıtların toplamı";
            this.tutarAciklama.UseMnemonic = false;
            this.tutarAciklama.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            // 
            // tutarIkon
            // 
            this.tutarIkon.Ikon = arackiralamaotomasyonu.IkonTuru.Para;
            this.tutarIkon.Location = new Point(20, 27);
            this.tutarIkon.Name = "tutarIkon";
            this.tutarIkon.Size = new Size(48, 48);
            this.tutarIkon.TabIndex = 3;
            // 
            // grafikDuzeni
            // 
            this.grafikDuzeni.ColumnCount = 2;
            this.grafikDuzeni.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 66.66666F));
            this.grafikDuzeni.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
            this.grafikDuzeni.Controls.Add(this.gelirPanel, 0, 0);
            this.grafikDuzeni.Controls.Add(this.filoDurumPanel, 1, 0);
            this.grafikDuzeni.Dock = DockStyle.Fill;
            this.grafikDuzeni.Margin = new Padding(0);
            this.grafikDuzeni.Name = "grafikDuzeni";
            this.grafikDuzeni.RowCount = 1;
            this.grafikDuzeni.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.grafikDuzeni.Size = new Size(860, 286);
            this.grafikDuzeni.TabIndex = 2;
            // 
            // gelirPanel
            // 
            this.gelirPanel.BackColor = Color.White;
            this.gelirPanel.Controls.Add(this.gelirBaslik);
            this.gelirPanel.Controls.Add(this.gelirAlt);
            this.gelirPanel.Controls.Add(this.gelirGrafik);
            this.gelirPanel.Dock = DockStyle.Fill;
            this.gelirPanel.Margin = new Padding(0, 0, 12, 12);
            this.gelirPanel.Name = "gelirPanel";
            this.gelirPanel.Size = new Size(562, 274);
            this.gelirPanel.TabIndex = 0;
            // 
            // gelirBaslik
            // 
            this.gelirBaslik.BackColor = Color.Transparent;
            this.gelirBaslik.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.gelirBaslik.ForeColor = Color.FromArgb(10, 37, 64);
            this.gelirBaslik.Location = new Point(20, 14);
            this.gelirBaslik.Name = "gelirBaslik";
            this.gelirBaslik.Size = new Size(522, 24);
            this.gelirBaslik.Text = "Aylık kiralama geliri";
            this.gelirBaslik.UseMnemonic = false;
            this.gelirBaslik.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            // 
            // gelirAlt
            // 
            this.gelirAlt.BackColor = Color.Transparent;
            this.gelirAlt.Font = new Font("Segoe UI", 9F);
            this.gelirAlt.ForeColor = Color.FromArgb(77, 93, 117);
            this.gelirAlt.Location = new Point(20, 38);
            this.gelirAlt.Name = "gelirAlt";
            this.gelirAlt.Size = new Size(522, 18);
            this.gelirAlt.Text = "İade alınan kiralamalar · son 6 ay";
            this.gelirAlt.UseMnemonic = false;
            this.gelirAlt.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            // 
            // gelirGrafik
            // 
            this.gelirGrafik.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.gelirGrafik.BackColor = Color.White;
            this.gelirGrafik.Location = new Point(12, 62);
            this.gelirGrafik.Name = "gelirGrafik";
            this.gelirGrafik.Size = new Size(538, 200);
            this.gelirGrafik.TabIndex = 2;
            this.gelirGrafik.Text = "Aylık kiralama geliri";
            // 
            // filoDurumPanel
            // 
            this.filoDurumPanel.BackColor = Color.White;
            this.filoDurumPanel.Controls.Add(this.filoDurumBaslik);
            this.filoDurumPanel.Controls.Add(this.filoDurumAlt);
            this.filoDurumPanel.Controls.Add(this.filoGrafik);
            this.filoDurumPanel.Dock = DockStyle.Fill;
            this.filoDurumPanel.Margin = new Padding(0, 0, 12, 12);
            this.filoDurumPanel.Name = "filoDurumPanel";
            this.filoDurumPanel.Size = new Size(274, 274);
            this.filoDurumPanel.TabIndex = 1;
            // 
            // filoDurumBaslik
            // 
            this.filoDurumBaslik.BackColor = Color.Transparent;
            this.filoDurumBaslik.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.filoDurumBaslik.ForeColor = Color.FromArgb(10, 37, 64);
            this.filoDurumBaslik.Location = new Point(20, 14);
            this.filoDurumBaslik.Name = "filoDurumBaslik";
            this.filoDurumBaslik.Size = new Size(234, 24);
            this.filoDurumBaslik.Text = "Filo durumu";
            this.filoDurumBaslik.UseMnemonic = false;
            this.filoDurumBaslik.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            // 
            // filoDurumAlt
            // 
            this.filoDurumAlt.BackColor = Color.Transparent;
            this.filoDurumAlt.Font = new Font("Segoe UI", 9F);
            this.filoDurumAlt.ForeColor = Color.FromArgb(77, 93, 117);
            this.filoDurumAlt.Location = new Point(20, 38);
            this.filoDurumAlt.Name = "filoDurumAlt";
            this.filoDurumAlt.Size = new Size(234, 18);
            this.filoDurumAlt.Text = "Bugün · arşiv dışındaki araçlar";
            this.filoDurumAlt.UseMnemonic = false;
            this.filoDurumAlt.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            // 
            // filoGrafik
            // 
            this.filoGrafik.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.filoGrafik.BackColor = Color.White;
            this.filoGrafik.Location = new Point(12, 62);
            this.filoGrafik.Name = "filoGrafik";
            this.filoGrafik.Size = new Size(250, 200);
            this.filoGrafik.TabIndex = 2;
            this.filoGrafik.Text = "Filo durumu";
            // 
            // takipPanel
            // 
            this.takipPanel.BackColor = Color.White;
            this.takipPanel.Controls.Add(this.takipIkon);
            this.takipPanel.Controls.Add(this.takipBaslik);
            this.takipPanel.Controls.Add(this.takipMetin);
            this.takipPanel.Controls.Add(this.gecikenButton);
            this.takipPanel.Dock = DockStyle.Fill;
            this.takipPanel.Margin = new Padding(0, 0, 12, 0);
            this.takipPanel.Name = "takipPanel";
            this.takipPanel.Size = new Size(848, 92);
            this.takipPanel.TabIndex = 3;
            // 
            // takipIkon
            // 
            this.takipIkon.BackColor = Color.FromArgb(253, 235, 200);
            this.takipIkon.ForeColor = Color.FromArgb(122, 74, 0);
            this.takipIkon.Ikon = arackiralamaotomasyonu.IkonTuru.Uyari;
            this.takipIkon.Location = new Point(20, 22);
            this.takipIkon.Name = "takipIkon";
            this.takipIkon.Size = new Size(48, 48);
            this.takipIkon.TabIndex = 0;
            // 
            // takipBaslik
            // 
            this.takipBaslik.BackColor = Color.Transparent;
            this.takipBaslik.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.takipBaslik.ForeColor = Color.FromArgb(77, 93, 117);
            this.takipBaslik.Location = new Point(84, 20);
            this.takipBaslik.Name = "takipBaslik";
            this.takipBaslik.Size = new Size(400, 20);
            this.takipBaslik.Text = "İade takibi";
            this.takipBaslik.UseMnemonic = false;
            // 
            // takipMetin
            // 
            this.takipMetin.BackColor = Color.Transparent;
            this.takipMetin.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.takipMetin.ForeColor = Color.FromArgb(10, 37, 64);
            this.takipMetin.Location = new Point(84, 40);
            this.takipMetin.Name = "takipMetin";
            this.takipMetin.Size = new Size(540, 30);
            this.takipMetin.Text = "İadesi geciken araç yok.";
            this.takipMetin.UseMnemonic = false;
            this.takipMetin.TextAlign = ContentAlignment.MiddleLeft;
            this.takipMetin.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            // 
            // AdminFormu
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
            this.Name = "AdminFormu";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "DriveFlow | Yönetici Paneli";
            ((ISupportInitialize)(this.gelirGrafik)).EndInit();
            ((ISupportInitialize)(this.filoGrafik)).EndInit();
            this.takipPanel.ResumeLayout(false);
            this.filoDurumPanel.ResumeLayout(false);
            this.gelirPanel.ResumeLayout(false);
            this.grafikDuzeni.ResumeLayout(false);
            this.tutarPanel.ResumeLayout(false);
            this.iadePanel.ResumeLayout(false);
            this.uyePanel.ResumeLayout(false);
            this.teslimPanel.ResumeLayout(false);
            this.bekleyenPanel.ResumeLayout(false);
            this.filoPanel.ResumeLayout(false);
            this.kpiDuzeni.ResumeLayout(false);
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
        private YuvarlakDugme filoButton;
        private YuvarlakDugme kiralamaButton;
        private YuvarlakDugme uyeButton;
        private YuvarlakDugme raporButton;
        private YuvarlakDugme ofislerButton;
        private YuvarlakDugme cikisButton;
        private TableLayoutPanel icerikDuzeni;
        private Panel ustPanel;
        private Label baslik;
        private Label aciklama;
        private YuvarlakDugme gecikenButton;
        private YuvarlakDugme taleplereGitButton;
        private TableLayoutPanel kpiDuzeni;
        private YuvarlakPanel filoPanel;
        private Label filoEtiket;
        private Label filoDeger;
        private Label filoAciklama;
        private IkonKutusu filoIkon;
        private YuvarlakPanel bekleyenPanel;
        private Label bekleyenEtiket;
        private Label bekleyenDeger;
        private Label bekleyenAciklama;
        private IkonKutusu bekleyenIkon;
        private YuvarlakPanel teslimPanel;
        private Label teslimEtiket;
        private Label teslimDeger;
        private Label teslimAciklama;
        private IkonKutusu teslimIkon;
        private YuvarlakPanel uyePanel;
        private Label uyeEtiket;
        private Label uyeDeger;
        private Label uyeAciklama;
        private IkonKutusu uyeIkon;
        private YuvarlakPanel iadePanel;
        private Label iadeEtiket;
        private Label iadeDeger;
        private Label iadeAciklama;
        private IkonKutusu iadeIkon;
        private YuvarlakPanel tutarPanel;
        private Label tutarEtiket;
        private Label tutarDeger;
        private Label tutarAciklama;
        private IkonKutusu tutarIkon;
        private TableLayoutPanel grafikDuzeni;
        private YuvarlakPanel gelirPanel;
        private Label gelirBaslik;
        private Label gelirAlt;
        private System.Windows.Forms.DataVisualization.Charting.Chart gelirGrafik;
        private YuvarlakPanel filoDurumPanel;
        private Label filoDurumBaslik;
        private Label filoDurumAlt;
        private System.Windows.Forms.DataVisualization.Charting.Chart filoGrafik;
        private YuvarlakPanel takipPanel;
        private IkonKutusu takipIkon;
        private Label takipBaslik;
        private Label takipMetin;
    }
}
