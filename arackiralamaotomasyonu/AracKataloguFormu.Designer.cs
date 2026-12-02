using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace arackiralamaotomasyonu
{
    partial class AracKataloguFormu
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
            this.baslik = new Label();
            this.aciklama = new Label();
            this.geriButton = new YuvarlakDugme();
            this.filtrePanel = new YuvarlakPanel();
            this.aramaTextEtiket = new Label();
            this.aramaText = new TextBox();
            this.sinifComboEtiket = new Label();
            this.sinifCombo = new ComboBox();
            this.siralaEtiket = new Label();
            this.siralaCombo = new ComboBox();
            this.subeComboEtiket = new Label();
            this.subeCombo = new ComboBox();
            this.alisTarihEtiket = new Label();
            this.alisTarih = new DateTimePicker();
            this.iadeTarihEtiket = new Label();
            this.iadeTarih = new DateTimePicker();
            this.musaitCheck = new arackiralamaotomasyonu.TemaOnayKutusu();
            this.filtreButton = new YuvarlakDugme();
            this.sonucEtiket = new Label();
            this.kart0 = new YuvarlakPanel();
            this.aracGorsel0 = new arackiralamaotomasyonu.KapakResim();
            this.aracRozet0 = new Label();
            this.aracAd0 = new Label();
            this.aracBilgi0 = new Label();
            this.aracUcret0 = new Label();
            this.aracSec0 = new YuvarlakDugme();
            this.kart1 = new YuvarlakPanel();
            this.aracGorsel1 = new arackiralamaotomasyonu.KapakResim();
            this.aracRozet1 = new Label();
            this.aracAd1 = new Label();
            this.aracBilgi1 = new Label();
            this.aracUcret1 = new Label();
            this.aracSec1 = new YuvarlakDugme();
            this.kart2 = new YuvarlakPanel();
            this.aracGorsel2 = new arackiralamaotomasyonu.KapakResim();
            this.aracRozet2 = new Label();
            this.aracAd2 = new Label();
            this.aracBilgi2 = new Label();
            this.aracUcret2 = new Label();
            this.aracSec2 = new YuvarlakDugme();
            this.kart3 = new YuvarlakPanel();
            this.aracGorsel3 = new arackiralamaotomasyonu.KapakResim();
            this.aracRozet3 = new Label();
            this.aracAd3 = new Label();
            this.aracBilgi3 = new Label();
            this.aracUcret3 = new Label();
            this.aracSec3 = new YuvarlakDugme();
            this.kart4 = new YuvarlakPanel();
            this.aracGorsel4 = new arackiralamaotomasyonu.KapakResim();
            this.aracRozet4 = new Label();
            this.aracAd4 = new Label();
            this.aracBilgi4 = new Label();
            this.aracUcret4 = new Label();
            this.aracSec4 = new YuvarlakDugme();
            this.kart5 = new YuvarlakPanel();
            this.aracGorsel5 = new arackiralamaotomasyonu.KapakResim();
            this.aracRozet5 = new Label();
            this.aracAd5 = new Label();
            this.aracBilgi5 = new Label();
            this.aracUcret5 = new Label();
            this.aracSec5 = new YuvarlakDugme();
            this.oncekiButton = new YuvarlakDugme();
            this.sayfaEtiket = new Label();
            this.sonrakiButton = new YuvarlakDugme();
            ((ISupportInitialize)(this.aracGorsel0)).BeginInit();
            ((ISupportInitialize)(this.aracGorsel1)).BeginInit();
            ((ISupportInitialize)(this.aracGorsel2)).BeginInit();
            ((ISupportInitialize)(this.aracGorsel3)).BeginInit();
            ((ISupportInitialize)(this.aracGorsel4)).BeginInit();
            ((ISupportInitialize)(this.aracGorsel5)).BeginInit();
            this.filtrePanel.SuspendLayout();
            this.kart0.SuspendLayout();
            this.kart1.SuspendLayout();
            this.kart2.SuspendLayout();
            this.kart3.SuspendLayout();
            this.kart4.SuspendLayout();
            this.kart5.SuspendLayout();
            this.SuspendLayout();
            // 
            // baslik
            // 
            this.baslik.Location = new Point(26, 18);
            this.baslik.Name = "baslik";
            this.baslik.Size = new Size(825, 44);
            this.baslik.Text = "Araç kataloğu";
            this.baslik.AutoEllipsis = true;
            this.baslik.BackColor = Color.Transparent;
            this.baslik.ForeColor = Color.FromArgb(15, 27, 45);
            this.baslik.Font = new Font("Segoe UI", 25F, FontStyle.Bold, GraphicsUnit.Point);
            this.baslik.UseMnemonic = false;
            this.baslik.TextAlign = ContentAlignment.MiddleLeft;
            this.baslik.TabIndex = 0;
            // 
            // aciklama
            // 
            this.aciklama.Location = new Point(28, 60);
            this.aciklama.Name = "aciklama";
            this.aciklama.Size = new Size(825, 24);
            this.aciklama.Text = "Tarih ve şubeye göre uygun araçları bulun.";
            this.aciklama.AutoEllipsis = true;
            this.aciklama.BackColor = Color.Transparent;
            this.aciklama.ForeColor = Color.FromArgb(77, 93, 117);
            this.aciklama.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            this.aciklama.UseMnemonic = false;
            this.aciklama.TextAlign = ContentAlignment.MiddleLeft;
            this.aciklama.TabIndex = 1;
            // 
            // geriButton
            // 
            this.geriButton.Location = new Point(950, 24);
            this.geriButton.Name = "geriButton";
            this.geriButton.Ikon = arackiralamaotomasyonu.IkonTuru.Geri;
            this.geriButton.Size = new Size(143, 42);
            this.geriButton.Text = "Geri dön";
            this.geriButton.FlatStyle = FlatStyle.Flat;
            this.geriButton.FlatAppearance.BorderColor = Color.FromArgb(220, 229, 242);
            this.geriButton.BackColor = Color.White;
            this.geriButton.ForeColor = Color.FromArgb(15, 27, 45);
            this.geriButton.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
            this.geriButton.Cursor = Cursors.Hand;
            this.geriButton.UseMnemonic = false;
            this.geriButton.UseVisualStyleBackColor = false;
            this.geriButton.TabIndex = 2;
            // 
            // filtrePanel
            // 
            this.filtrePanel.Location = new Point(27, 96);
            this.filtrePanel.Name = "filtrePanel";
            this.filtrePanel.Size = new Size(1066, 106);
            this.filtrePanel.BackColor = Color.White;
            this.filtrePanel.TabIndex = 3;
            // 
            // aramaTextEtiket
            // 
            this.aramaTextEtiket.Location = new Point(15, 13);
            this.aramaTextEtiket.Name = "aramaTextEtiket";
            this.aramaTextEtiket.Size = new Size(192, 20);
            this.aramaTextEtiket.Text = "Araç adı veya plaka";
            this.aramaTextEtiket.AutoEllipsis = true;
            this.aramaTextEtiket.BackColor = Color.Transparent;
            this.aramaTextEtiket.ForeColor = Color.FromArgb(15, 27, 45);
            this.aramaTextEtiket.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            this.aramaTextEtiket.UseMnemonic = false;
            this.aramaTextEtiket.TextAlign = ContentAlignment.MiddleLeft;
            this.aramaTextEtiket.TabIndex = 0;
            // 
            // aramaText
            // 
            this.aramaText.Location = new Point(15, 36);
            this.aramaText.Name = "aramaText";
            this.aramaText.Size = new Size(192, 30);
            this.aramaText.AccessibleName = "Araç adı veya plaka";
            this.aramaText.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
            this.aramaText.BorderStyle = BorderStyle.FixedSingle;
            this.aramaText.MaxLength = 120;
            this.aramaText.TabIndex = 1;
            // 
            // sinifComboEtiket
            // 
            this.sinifComboEtiket.Location = new Point(218, 13);
            this.sinifComboEtiket.Name = "sinifComboEtiket";
            this.sinifComboEtiket.Size = new Size(138, 20);
            this.sinifComboEtiket.Text = "Araç sınıfı";
            this.sinifComboEtiket.AutoEllipsis = true;
            this.sinifComboEtiket.BackColor = Color.Transparent;
            this.sinifComboEtiket.ForeColor = Color.FromArgb(15, 27, 45);
            this.sinifComboEtiket.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            this.sinifComboEtiket.UseMnemonic = false;
            this.sinifComboEtiket.TextAlign = ContentAlignment.MiddleLeft;
            this.sinifComboEtiket.TabIndex = 2;
            // 
            // siralaEtiket
            // 
            this.siralaEtiket.BackColor = Color.Transparent;
            this.siralaEtiket.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            this.siralaEtiket.ForeColor = Color.FromArgb(15, 27, 45);
            this.siralaEtiket.Location = new Point(218, 71);
            this.siralaEtiket.Name = "siralaEtiket";
            this.siralaEtiket.Size = new Size(48, 24);
            this.siralaEtiket.TabIndex = 20;
            this.siralaEtiket.Text = "Sırala";
            this.siralaEtiket.TextAlign = ContentAlignment.MiddleLeft;
            this.siralaEtiket.UseMnemonic = false;
            // 
            // siralaCombo
            // 
            this.siralaCombo.AccessibleName = "Sıralama";
            this.siralaCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            this.siralaCombo.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            this.siralaCombo.Items.AddRange(new object[] { "Önerilen (müsait önce, uygun fiyat)", "Fiyat: artan", "Fiyat: azalan", "Ada göre (A–Z)" });
            this.siralaCombo.Location = new Point(268, 70);
            this.siralaCombo.Name = "siralaCombo";
            this.siralaCombo.Size = new Size(300, 25);
            this.siralaCombo.TabIndex = 21;
            // 
            // sinifCombo
            // 
            this.sinifCombo.Location = new Point(218, 36);
            this.sinifCombo.Name = "sinifCombo";
            this.sinifCombo.Size = new Size(138, 30);
            this.sinifCombo.AccessibleName = "Araç sınıfı";
            this.sinifCombo.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
            this.sinifCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            this.sinifCombo.Items.AddRange(new object[] { "Tüm sınıflar", "Ekonomi", "Sedan", "SUV", "Premium" });
            this.sinifCombo.TabIndex = 3;
            // 
            // subeComboEtiket
            // 
            this.subeComboEtiket.Location = new Point(368, 13);
            this.subeComboEtiket.Name = "subeComboEtiket";
            this.subeComboEtiket.Size = new Size(186, 20);
            this.subeComboEtiket.Text = "Teslim şubesi";
            this.subeComboEtiket.AutoEllipsis = true;
            this.subeComboEtiket.BackColor = Color.Transparent;
            this.subeComboEtiket.ForeColor = Color.FromArgb(15, 27, 45);
            this.subeComboEtiket.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            this.subeComboEtiket.UseMnemonic = false;
            this.subeComboEtiket.TextAlign = ContentAlignment.MiddleLeft;
            this.subeComboEtiket.TabIndex = 4;
            // 
            // subeCombo
            // 
            this.subeCombo.Location = new Point(368, 36);
            this.subeCombo.Name = "subeCombo";
            this.subeCombo.Size = new Size(186, 30);
            this.subeCombo.AccessibleName = "Teslim şubesi";
            this.subeCombo.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
            this.subeCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            this.subeCombo.Items.AddRange(new object[] { "Tüm şubeler", "İstanbul · Kadıköy", "İstanbul · Havalimanı", "Ankara · Çankaya" });
            this.subeCombo.TabIndex = 5;
            // 
            // alisTarihEtiket
            // 
            this.alisTarihEtiket.Location = new Point(566, 13);
            this.alisTarihEtiket.Name = "alisTarihEtiket";
            this.alisTarihEtiket.Size = new Size(119, 20);
            this.alisTarihEtiket.Text = "Alış tarihi";
            this.alisTarihEtiket.AutoEllipsis = true;
            this.alisTarihEtiket.BackColor = Color.Transparent;
            this.alisTarihEtiket.ForeColor = Color.FromArgb(15, 27, 45);
            this.alisTarihEtiket.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            this.alisTarihEtiket.UseMnemonic = false;
            this.alisTarihEtiket.TextAlign = ContentAlignment.MiddleLeft;
            this.alisTarihEtiket.TabIndex = 6;
            // 
            // alisTarih
            // 
            this.alisTarih.Location = new Point(566, 36);
            this.alisTarih.Name = "alisTarih";
            this.alisTarih.Size = new Size(119, 30);
            this.alisTarih.AccessibleName = "Alış tarihi";
            this.alisTarih.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
            this.alisTarih.Format = DateTimePickerFormat.Custom;
            this.alisTarih.CustomFormat = "dd.MM.yyyy";
            this.alisTarih.TabIndex = 7;
            // 
            // iadeTarihEtiket
            // 
            this.iadeTarihEtiket.Location = new Point(697, 13);
            this.iadeTarihEtiket.Name = "iadeTarihEtiket";
            this.iadeTarihEtiket.Size = new Size(121, 20);
            this.iadeTarihEtiket.Text = "İade tarihi";
            this.iadeTarihEtiket.AutoEllipsis = true;
            this.iadeTarihEtiket.BackColor = Color.Transparent;
            this.iadeTarihEtiket.ForeColor = Color.FromArgb(15, 27, 45);
            this.iadeTarihEtiket.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            this.iadeTarihEtiket.UseMnemonic = false;
            this.iadeTarihEtiket.TextAlign = ContentAlignment.MiddleLeft;
            this.iadeTarihEtiket.TabIndex = 8;
            // 
            // iadeTarih
            // 
            this.iadeTarih.Location = new Point(697, 36);
            this.iadeTarih.Name = "iadeTarih";
            this.iadeTarih.Size = new Size(121, 30);
            this.iadeTarih.AccessibleName = "İade tarihi";
            this.iadeTarih.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
            this.iadeTarih.Format = DateTimePickerFormat.Custom;
            this.iadeTarih.CustomFormat = "dd.MM.yyyy";
            this.iadeTarih.TabIndex = 9;
            // 
            // musaitCheck
            // 
            this.musaitCheck.Location = new Point(16, 71);
            this.musaitCheck.Name = "musaitCheck";
            this.musaitCheck.Size = new Size(165, 24);
            this.musaitCheck.Text = "Yalnızca müsait";
            this.musaitCheck.ForeColor = Color.FromArgb(77, 93, 117);
            this.musaitCheck.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            this.musaitCheck.TabIndex = 10;
            // 
            // filtreButton
            // 
            this.filtreButton.Location = new Point(846, 30);
            this.filtreButton.Name = "filtreButton";
            this.filtreButton.Ikon = arackiralamaotomasyonu.IkonTuru.Filtre;
            this.filtreButton.Size = new Size(200, 44);
            this.filtreButton.Text = "Araçları filtrele";
            this.filtreButton.FlatStyle = FlatStyle.Flat;
            this.filtreButton.FlatAppearance.BorderColor = Color.FromArgb(24, 89, 214);
            this.filtreButton.BackColor = Color.FromArgb(24, 89, 214);
            this.filtreButton.ForeColor = Color.White;
            this.filtreButton.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
            this.filtreButton.Cursor = Cursors.Hand;
            this.filtreButton.UseMnemonic = false;
            this.filtreButton.UseVisualStyleBackColor = false;
            this.filtreButton.TabIndex = 11;
            // 
            // sonucEtiket
            // 
            this.sonucEtiket.Location = new Point(31, 210);
            this.sonucEtiket.Name = "sonucEtiket";
            this.sonucEtiket.Size = new Size(700, 24);
            this.sonucEtiket.Text = "6 araç";
            this.sonucEtiket.AutoEllipsis = true;
            this.sonucEtiket.BackColor = Color.Transparent;
            this.sonucEtiket.ForeColor = Color.FromArgb(15, 27, 45);
            this.sonucEtiket.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            this.sonucEtiket.UseMnemonic = false;
            this.sonucEtiket.TextAlign = ContentAlignment.MiddleLeft;
            this.sonucEtiket.TabIndex = 4;
            // 
            // kart0
            // 
            this.kart0.Location = new Point(27, 248);
            this.kart0.Name = "kart0";
            this.kart0.Size = new Size(346, 238);
            this.kart0.BackColor = Color.White;
            this.kart0.TabIndex = 5;
            // 
            // aracGorsel0
            // 
            this.aracGorsel0.Location = new Point(1, 1);
            this.aracGorsel0.Name = "aracGorsel0";
            this.aracGorsel0.Size = new Size(344, 132);
            this.aracGorsel0.BackColor = Color.FromArgb(238, 244, 253);
            this.aracGorsel0.Image = global::arackiralamaotomasyonu.Properties.Resources.Thumb0;
            this.aracGorsel0.TabStop = false;
            this.aracGorsel0.TabIndex = 0;
            // 
            // aracRozet0
            // 
            this.aracRozet0.Location = new Point(12, 12);
            this.aracRozet0.Name = "aracRozet0";
            this.aracRozet0.Size = new Size(84, 24);
            this.aracRozet0.Text = "Müsait";
            this.aracRozet0.AutoEllipsis = true;
            this.aracRozet0.BackColor = Color.FromArgb(220, 233, 253);
            this.aracRozet0.ForeColor = Color.FromArgb(24, 89, 214);
            this.aracRozet0.Font = new Font("Segoe UI", 8F, FontStyle.Bold, GraphicsUnit.Point);
            this.aracRozet0.UseMnemonic = false;
            this.aracRozet0.TextAlign = ContentAlignment.MiddleCenter;
            this.aracRozet0.TabIndex = 1;
            // 
            // aracAd0
            // 
            this.aracAd0.Location = new Point(16, 142);
            this.aracAd0.Name = "aracAd0";
            this.aracAd0.Size = new Size(314, 26);
            this.aracAd0.Text = "Renault Clio";
            this.aracAd0.AutoEllipsis = true;
            this.aracAd0.BackColor = Color.Transparent;
            this.aracAd0.ForeColor = Color.FromArgb(15, 27, 45);
            this.aracAd0.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            this.aracAd0.UseMnemonic = false;
            this.aracAd0.TextAlign = ContentAlignment.MiddleLeft;
            this.aracAd0.TabIndex = 2;
            // 
            // aracBilgi0
            // 
            this.aracBilgi0.Location = new Point(16, 168);
            this.aracBilgi0.Name = "aracBilgi0";
            this.aracBilgi0.Size = new Size(314, 20);
            this.aracBilgi0.Text = "Ekonomi · Manuel · Benzin · 5 koltuk";
            this.aracBilgi0.AutoEllipsis = true;
            this.aracBilgi0.BackColor = Color.Transparent;
            this.aracBilgi0.ForeColor = Color.FromArgb(77, 93, 117);
            this.aracBilgi0.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point);
            this.aracBilgi0.UseMnemonic = false;
            this.aracBilgi0.TextAlign = ContentAlignment.MiddleLeft;
            this.aracBilgi0.TabIndex = 3;
            // 
            // aracUcret0
            // 
            this.aracUcret0.Location = new Point(16, 196);
            this.aracUcret0.Name = "aracUcret0";
            this.aracUcret0.Size = new Size(156, 30);
            this.aracUcret0.Text = "₺990 / gün";
            this.aracUcret0.AutoEllipsis = true;
            this.aracUcret0.BackColor = Color.Transparent;
            this.aracUcret0.ForeColor = Color.FromArgb(24, 89, 214);
            this.aracUcret0.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point);
            this.aracUcret0.UseMnemonic = false;
            this.aracUcret0.TextAlign = ContentAlignment.MiddleLeft;
            this.aracUcret0.TabIndex = 4;
            // 
            // aracSec0
            // 
            this.aracSec0.Location = new Point(176, 192);
            this.aracSec0.Name = "aracSec0";
            this.aracSec0.Ikon = arackiralamaotomasyonu.IkonTuru.Arac;
            this.aracSec0.Size = new Size(154, 36);
            this.aracSec0.Text = "Detay ve kirala";
            this.aracSec0.FlatStyle = FlatStyle.Flat;
            this.aracSec0.FlatAppearance.BorderColor = Color.FromArgb(24, 89, 214);
            this.aracSec0.BackColor = Color.FromArgb(24, 89, 214);
            this.aracSec0.ForeColor = Color.White;
            this.aracSec0.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
            this.aracSec0.Cursor = Cursors.Hand;
            this.aracSec0.UseMnemonic = false;
            this.aracSec0.UseVisualStyleBackColor = false;
            this.aracSec0.Tag = "0";
            this.aracSec0.TabIndex = 5;
            // 
            // kart1
            // 
            this.kart1.Location = new Point(387, 248);
            this.kart1.Name = "kart1";
            this.kart1.Size = new Size(346, 238);
            this.kart1.BackColor = Color.White;
            this.kart1.TabIndex = 6;
            // 
            // aracGorsel1
            // 
            this.aracGorsel1.Location = new Point(1, 1);
            this.aracGorsel1.Name = "aracGorsel1";
            this.aracGorsel1.Size = new Size(344, 132);
            this.aracGorsel1.BackColor = Color.FromArgb(238, 244, 253);
            this.aracGorsel1.Image = global::arackiralamaotomasyonu.Properties.Resources.Thumb1;
            this.aracGorsel1.TabStop = false;
            this.aracGorsel1.TabIndex = 0;
            // 
            // aracRozet1
            // 
            this.aracRozet1.Location = new Point(12, 12);
            this.aracRozet1.Name = "aracRozet1";
            this.aracRozet1.Size = new Size(84, 24);
            this.aracRozet1.Text = "Müsait";
            this.aracRozet1.AutoEllipsis = true;
            this.aracRozet1.BackColor = Color.FromArgb(220, 233, 253);
            this.aracRozet1.ForeColor = Color.FromArgb(24, 89, 214);
            this.aracRozet1.Font = new Font("Segoe UI", 8F, FontStyle.Bold, GraphicsUnit.Point);
            this.aracRozet1.UseMnemonic = false;
            this.aracRozet1.TextAlign = ContentAlignment.MiddleCenter;
            this.aracRozet1.TabIndex = 1;
            // 
            // aracAd1
            // 
            this.aracAd1.Location = new Point(16, 142);
            this.aracAd1.Name = "aracAd1";
            this.aracAd1.Size = new Size(314, 26);
            this.aracAd1.Text = "Fiat Egea";
            this.aracAd1.AutoEllipsis = true;
            this.aracAd1.BackColor = Color.Transparent;
            this.aracAd1.ForeColor = Color.FromArgb(15, 27, 45);
            this.aracAd1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            this.aracAd1.UseMnemonic = false;
            this.aracAd1.TextAlign = ContentAlignment.MiddleLeft;
            this.aracAd1.TabIndex = 2;
            // 
            // aracBilgi1
            // 
            this.aracBilgi1.Location = new Point(16, 168);
            this.aracBilgi1.Name = "aracBilgi1";
            this.aracBilgi1.Size = new Size(314, 20);
            this.aracBilgi1.Text = "Sedan · Manuel · Dizel · 5 koltuk";
            this.aracBilgi1.AutoEllipsis = true;
            this.aracBilgi1.BackColor = Color.Transparent;
            this.aracBilgi1.ForeColor = Color.FromArgb(77, 93, 117);
            this.aracBilgi1.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point);
            this.aracBilgi1.UseMnemonic = false;
            this.aracBilgi1.TextAlign = ContentAlignment.MiddleLeft;
            this.aracBilgi1.TabIndex = 3;
            // 
            // aracUcret1
            // 
            this.aracUcret1.Location = new Point(16, 196);
            this.aracUcret1.Name = "aracUcret1";
            this.aracUcret1.Size = new Size(156, 30);
            this.aracUcret1.Text = "₺1.190 / gün";
            this.aracUcret1.AutoEllipsis = true;
            this.aracUcret1.BackColor = Color.Transparent;
            this.aracUcret1.ForeColor = Color.FromArgb(24, 89, 214);
            this.aracUcret1.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point);
            this.aracUcret1.UseMnemonic = false;
            this.aracUcret1.TextAlign = ContentAlignment.MiddleLeft;
            this.aracUcret1.TabIndex = 4;
            // 
            // aracSec1
            // 
            this.aracSec1.Location = new Point(176, 192);
            this.aracSec1.Name = "aracSec1";
            this.aracSec1.Ikon = arackiralamaotomasyonu.IkonTuru.Arac;
            this.aracSec1.Size = new Size(154, 36);
            this.aracSec1.Text = "Detay ve kirala";
            this.aracSec1.FlatStyle = FlatStyle.Flat;
            this.aracSec1.FlatAppearance.BorderColor = Color.FromArgb(24, 89, 214);
            this.aracSec1.BackColor = Color.FromArgb(24, 89, 214);
            this.aracSec1.ForeColor = Color.White;
            this.aracSec1.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
            this.aracSec1.Cursor = Cursors.Hand;
            this.aracSec1.UseMnemonic = false;
            this.aracSec1.UseVisualStyleBackColor = false;
            this.aracSec1.Tag = "1";
            this.aracSec1.TabIndex = 5;
            // 
            // kart2
            // 
            this.kart2.Location = new Point(747, 248);
            this.kart2.Name = "kart2";
            this.kart2.Size = new Size(346, 238);
            this.kart2.BackColor = Color.White;
            this.kart2.TabIndex = 7;
            // 
            // aracGorsel2
            // 
            this.aracGorsel2.Location = new Point(1, 1);
            this.aracGorsel2.Name = "aracGorsel2";
            this.aracGorsel2.Size = new Size(344, 132);
            this.aracGorsel2.BackColor = Color.FromArgb(238, 244, 253);
            this.aracGorsel2.Image = global::arackiralamaotomasyonu.Properties.Resources.Thumb2;
            this.aracGorsel2.TabStop = false;
            this.aracGorsel2.TabIndex = 0;
            // 
            // aracRozet2
            // 
            this.aracRozet2.Location = new Point(12, 12);
            this.aracRozet2.Name = "aracRozet2";
            this.aracRozet2.Size = new Size(84, 24);
            this.aracRozet2.Text = "Müsait";
            this.aracRozet2.AutoEllipsis = true;
            this.aracRozet2.BackColor = Color.FromArgb(220, 233, 253);
            this.aracRozet2.ForeColor = Color.FromArgb(24, 89, 214);
            this.aracRozet2.Font = new Font("Segoe UI", 8F, FontStyle.Bold, GraphicsUnit.Point);
            this.aracRozet2.UseMnemonic = false;
            this.aracRozet2.TextAlign = ContentAlignment.MiddleCenter;
            this.aracRozet2.TabIndex = 1;
            // 
            // aracAd2
            // 
            this.aracAd2.Location = new Point(16, 142);
            this.aracAd2.Name = "aracAd2";
            this.aracAd2.Size = new Size(314, 26);
            this.aracAd2.Text = "Toyota Corolla";
            this.aracAd2.AutoEllipsis = true;
            this.aracAd2.BackColor = Color.Transparent;
            this.aracAd2.ForeColor = Color.FromArgb(15, 27, 45);
            this.aracAd2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            this.aracAd2.UseMnemonic = false;
            this.aracAd2.TextAlign = ContentAlignment.MiddleLeft;
            this.aracAd2.TabIndex = 2;
            // 
            // aracBilgi2
            // 
            this.aracBilgi2.Location = new Point(16, 168);
            this.aracBilgi2.Name = "aracBilgi2";
            this.aracBilgi2.Size = new Size(314, 20);
            this.aracBilgi2.Text = "Sedan · Otomatik · Hibrit · 5 koltuk";
            this.aracBilgi2.AutoEllipsis = true;
            this.aracBilgi2.BackColor = Color.Transparent;
            this.aracBilgi2.ForeColor = Color.FromArgb(77, 93, 117);
            this.aracBilgi2.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point);
            this.aracBilgi2.UseMnemonic = false;
            this.aracBilgi2.TextAlign = ContentAlignment.MiddleLeft;
            this.aracBilgi2.TabIndex = 3;
            // 
            // aracUcret2
            // 
            this.aracUcret2.Location = new Point(16, 196);
            this.aracUcret2.Name = "aracUcret2";
            this.aracUcret2.Size = new Size(156, 30);
            this.aracUcret2.Text = "₺1.490 / gün";
            this.aracUcret2.AutoEllipsis = true;
            this.aracUcret2.BackColor = Color.Transparent;
            this.aracUcret2.ForeColor = Color.FromArgb(24, 89, 214);
            this.aracUcret2.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point);
            this.aracUcret2.UseMnemonic = false;
            this.aracUcret2.TextAlign = ContentAlignment.MiddleLeft;
            this.aracUcret2.TabIndex = 4;
            // 
            // aracSec2
            // 
            this.aracSec2.Location = new Point(176, 192);
            this.aracSec2.Name = "aracSec2";
            this.aracSec2.Ikon = arackiralamaotomasyonu.IkonTuru.Arac;
            this.aracSec2.Size = new Size(154, 36);
            this.aracSec2.Text = "Detay ve kirala";
            this.aracSec2.FlatStyle = FlatStyle.Flat;
            this.aracSec2.FlatAppearance.BorderColor = Color.FromArgb(24, 89, 214);
            this.aracSec2.BackColor = Color.FromArgb(24, 89, 214);
            this.aracSec2.ForeColor = Color.White;
            this.aracSec2.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
            this.aracSec2.Cursor = Cursors.Hand;
            this.aracSec2.UseMnemonic = false;
            this.aracSec2.UseVisualStyleBackColor = false;
            this.aracSec2.Tag = "2";
            this.aracSec2.TabIndex = 5;
            // 
            // kart3
            // 
            this.kart3.Location = new Point(27, 500);
            this.kart3.Name = "kart3";
            this.kart3.Size = new Size(346, 238);
            this.kart3.BackColor = Color.White;
            this.kart3.TabIndex = 8;
            // 
            // aracGorsel3
            // 
            this.aracGorsel3.Location = new Point(1, 1);
            this.aracGorsel3.Name = "aracGorsel3";
            this.aracGorsel3.Size = new Size(344, 132);
            this.aracGorsel3.BackColor = Color.FromArgb(238, 244, 253);
            this.aracGorsel3.Image = global::arackiralamaotomasyonu.Properties.Resources.Thumb3;
            this.aracGorsel3.TabStop = false;
            this.aracGorsel3.TabIndex = 0;
            // 
            // aracRozet3
            // 
            this.aracRozet3.Location = new Point(12, 12);
            this.aracRozet3.Name = "aracRozet3";
            this.aracRozet3.Size = new Size(84, 24);
            this.aracRozet3.Text = "Müsait";
            this.aracRozet3.AutoEllipsis = true;
            this.aracRozet3.BackColor = Color.FromArgb(220, 233, 253);
            this.aracRozet3.ForeColor = Color.FromArgb(24, 89, 214);
            this.aracRozet3.Font = new Font("Segoe UI", 8F, FontStyle.Bold, GraphicsUnit.Point);
            this.aracRozet3.UseMnemonic = false;
            this.aracRozet3.TextAlign = ContentAlignment.MiddleCenter;
            this.aracRozet3.TabIndex = 1;
            // 
            // aracAd3
            // 
            this.aracAd3.Location = new Point(16, 142);
            this.aracAd3.Name = "aracAd3";
            this.aracAd3.Size = new Size(314, 26);
            this.aracAd3.Text = "Dacia Duster";
            this.aracAd3.AutoEllipsis = true;
            this.aracAd3.BackColor = Color.Transparent;
            this.aracAd3.ForeColor = Color.FromArgb(15, 27, 45);
            this.aracAd3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            this.aracAd3.UseMnemonic = false;
            this.aracAd3.TextAlign = ContentAlignment.MiddleLeft;
            this.aracAd3.TabIndex = 2;
            // 
            // aracBilgi3
            // 
            this.aracBilgi3.Location = new Point(16, 168);
            this.aracBilgi3.Name = "aracBilgi3";
            this.aracBilgi3.Size = new Size(314, 20);
            this.aracBilgi3.Text = "SUV · Manuel · Benzin · 5 koltuk";
            this.aracBilgi3.AutoEllipsis = true;
            this.aracBilgi3.BackColor = Color.Transparent;
            this.aracBilgi3.ForeColor = Color.FromArgb(77, 93, 117);
            this.aracBilgi3.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point);
            this.aracBilgi3.UseMnemonic = false;
            this.aracBilgi3.TextAlign = ContentAlignment.MiddleLeft;
            this.aracBilgi3.TabIndex = 3;
            // 
            // aracUcret3
            // 
            this.aracUcret3.Location = new Point(16, 196);
            this.aracUcret3.Name = "aracUcret3";
            this.aracUcret3.Size = new Size(156, 30);
            this.aracUcret3.Text = "₺1.650 / gün";
            this.aracUcret3.AutoEllipsis = true;
            this.aracUcret3.BackColor = Color.Transparent;
            this.aracUcret3.ForeColor = Color.FromArgb(24, 89, 214);
            this.aracUcret3.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point);
            this.aracUcret3.UseMnemonic = false;
            this.aracUcret3.TextAlign = ContentAlignment.MiddleLeft;
            this.aracUcret3.TabIndex = 4;
            // 
            // aracSec3
            // 
            this.aracSec3.Location = new Point(176, 192);
            this.aracSec3.Name = "aracSec3";
            this.aracSec3.Ikon = arackiralamaotomasyonu.IkonTuru.Arac;
            this.aracSec3.Size = new Size(154, 36);
            this.aracSec3.Text = "Detay ve kirala";
            this.aracSec3.FlatStyle = FlatStyle.Flat;
            this.aracSec3.FlatAppearance.BorderColor = Color.FromArgb(24, 89, 214);
            this.aracSec3.BackColor = Color.FromArgb(24, 89, 214);
            this.aracSec3.ForeColor = Color.White;
            this.aracSec3.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
            this.aracSec3.Cursor = Cursors.Hand;
            this.aracSec3.UseMnemonic = false;
            this.aracSec3.UseVisualStyleBackColor = false;
            this.aracSec3.Tag = "3";
            this.aracSec3.TabIndex = 5;
            // 
            // kart4
            // 
            this.kart4.Location = new Point(387, 500);
            this.kart4.Name = "kart4";
            this.kart4.Size = new Size(346, 238);
            this.kart4.BackColor = Color.White;
            this.kart4.TabIndex = 9;
            // 
            // aracGorsel4
            // 
            this.aracGorsel4.Location = new Point(1, 1);
            this.aracGorsel4.Name = "aracGorsel4";
            this.aracGorsel4.Size = new Size(344, 132);
            this.aracGorsel4.BackColor = Color.FromArgb(238, 244, 253);
            this.aracGorsel4.Image = global::arackiralamaotomasyonu.Properties.Resources.Thumb4;
            this.aracGorsel4.TabStop = false;
            this.aracGorsel4.TabIndex = 0;
            // 
            // aracRozet4
            // 
            this.aracRozet4.Location = new Point(12, 12);
            this.aracRozet4.Name = "aracRozet4";
            this.aracRozet4.Size = new Size(84, 24);
            this.aracRozet4.Text = "Müsait";
            this.aracRozet4.AutoEllipsis = true;
            this.aracRozet4.BackColor = Color.FromArgb(220, 233, 253);
            this.aracRozet4.ForeColor = Color.FromArgb(24, 89, 214);
            this.aracRozet4.Font = new Font("Segoe UI", 8F, FontStyle.Bold, GraphicsUnit.Point);
            this.aracRozet4.UseMnemonic = false;
            this.aracRozet4.TextAlign = ContentAlignment.MiddleCenter;
            this.aracRozet4.TabIndex = 1;
            // 
            // aracAd4
            // 
            this.aracAd4.Location = new Point(16, 142);
            this.aracAd4.Name = "aracAd4";
            this.aracAd4.Size = new Size(314, 26);
            this.aracAd4.Text = "Peugeot 3008";
            this.aracAd4.AutoEllipsis = true;
            this.aracAd4.BackColor = Color.Transparent;
            this.aracAd4.ForeColor = Color.FromArgb(15, 27, 45);
            this.aracAd4.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            this.aracAd4.UseMnemonic = false;
            this.aracAd4.TextAlign = ContentAlignment.MiddleLeft;
            this.aracAd4.TabIndex = 2;
            // 
            // aracBilgi4
            // 
            this.aracBilgi4.Location = new Point(16, 168);
            this.aracBilgi4.Name = "aracBilgi4";
            this.aracBilgi4.Size = new Size(314, 20);
            this.aracBilgi4.Text = "SUV · Otomatik · Benzin · 5 koltuk";
            this.aracBilgi4.AutoEllipsis = true;
            this.aracBilgi4.BackColor = Color.Transparent;
            this.aracBilgi4.ForeColor = Color.FromArgb(77, 93, 117);
            this.aracBilgi4.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point);
            this.aracBilgi4.UseMnemonic = false;
            this.aracBilgi4.TextAlign = ContentAlignment.MiddleLeft;
            this.aracBilgi4.TabIndex = 3;
            // 
            // aracUcret4
            // 
            this.aracUcret4.Location = new Point(16, 196);
            this.aracUcret4.Name = "aracUcret4";
            this.aracUcret4.Size = new Size(156, 30);
            this.aracUcret4.Text = "₺1.890 / gün";
            this.aracUcret4.AutoEllipsis = true;
            this.aracUcret4.BackColor = Color.Transparent;
            this.aracUcret4.ForeColor = Color.FromArgb(24, 89, 214);
            this.aracUcret4.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point);
            this.aracUcret4.UseMnemonic = false;
            this.aracUcret4.TextAlign = ContentAlignment.MiddleLeft;
            this.aracUcret4.TabIndex = 4;
            // 
            // aracSec4
            // 
            this.aracSec4.Location = new Point(176, 192);
            this.aracSec4.Name = "aracSec4";
            this.aracSec4.Ikon = arackiralamaotomasyonu.IkonTuru.Arac;
            this.aracSec4.Size = new Size(154, 36);
            this.aracSec4.Text = "Detay ve kirala";
            this.aracSec4.FlatStyle = FlatStyle.Flat;
            this.aracSec4.FlatAppearance.BorderColor = Color.FromArgb(24, 89, 214);
            this.aracSec4.BackColor = Color.FromArgb(24, 89, 214);
            this.aracSec4.ForeColor = Color.White;
            this.aracSec4.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
            this.aracSec4.Cursor = Cursors.Hand;
            this.aracSec4.UseMnemonic = false;
            this.aracSec4.UseVisualStyleBackColor = false;
            this.aracSec4.Tag = "4";
            this.aracSec4.TabIndex = 5;
            // 
            // kart5
            // 
            this.kart5.Location = new Point(747, 500);
            this.kart5.Name = "kart5";
            this.kart5.Size = new Size(346, 238);
            this.kart5.BackColor = Color.White;
            this.kart5.TabIndex = 10;
            // 
            // aracGorsel5
            // 
            this.aracGorsel5.Location = new Point(1, 1);
            this.aracGorsel5.Name = "aracGorsel5";
            this.aracGorsel5.Size = new Size(344, 132);
            this.aracGorsel5.BackColor = Color.FromArgb(238, 244, 253);
            this.aracGorsel5.Image = global::arackiralamaotomasyonu.Properties.Resources.Thumb5;
            this.aracGorsel5.TabStop = false;
            this.aracGorsel5.TabIndex = 0;
            // 
            // aracRozet5
            // 
            this.aracRozet5.Location = new Point(12, 12);
            this.aracRozet5.Name = "aracRozet5";
            this.aracRozet5.Size = new Size(84, 24);
            this.aracRozet5.Text = "Müsait";
            this.aracRozet5.AutoEllipsis = true;
            this.aracRozet5.BackColor = Color.FromArgb(220, 233, 253);
            this.aracRozet5.ForeColor = Color.FromArgb(24, 89, 214);
            this.aracRozet5.Font = new Font("Segoe UI", 8F, FontStyle.Bold, GraphicsUnit.Point);
            this.aracRozet5.UseMnemonic = false;
            this.aracRozet5.TextAlign = ContentAlignment.MiddleCenter;
            this.aracRozet5.TabIndex = 1;
            // 
            // aracAd5
            // 
            this.aracAd5.Location = new Point(16, 142);
            this.aracAd5.Name = "aracAd5";
            this.aracAd5.Size = new Size(314, 26);
            this.aracAd5.Text = "BMW 320i";
            this.aracAd5.AutoEllipsis = true;
            this.aracAd5.BackColor = Color.Transparent;
            this.aracAd5.ForeColor = Color.FromArgb(15, 27, 45);
            this.aracAd5.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            this.aracAd5.UseMnemonic = false;
            this.aracAd5.TextAlign = ContentAlignment.MiddleLeft;
            this.aracAd5.TabIndex = 2;
            // 
            // aracBilgi5
            // 
            this.aracBilgi5.Location = new Point(16, 168);
            this.aracBilgi5.Name = "aracBilgi5";
            this.aracBilgi5.Size = new Size(314, 20);
            this.aracBilgi5.Text = "Premium · Otomatik · Benzin · 5 koltuk";
            this.aracBilgi5.AutoEllipsis = true;
            this.aracBilgi5.BackColor = Color.Transparent;
            this.aracBilgi5.ForeColor = Color.FromArgb(77, 93, 117);
            this.aracBilgi5.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point);
            this.aracBilgi5.UseMnemonic = false;
            this.aracBilgi5.TextAlign = ContentAlignment.MiddleLeft;
            this.aracBilgi5.TabIndex = 3;
            // 
            // aracUcret5
            // 
            this.aracUcret5.Location = new Point(16, 196);
            this.aracUcret5.Name = "aracUcret5";
            this.aracUcret5.Size = new Size(156, 30);
            this.aracUcret5.Text = "₺2.790 / gün";
            this.aracUcret5.AutoEllipsis = true;
            this.aracUcret5.BackColor = Color.Transparent;
            this.aracUcret5.ForeColor = Color.FromArgb(24, 89, 214);
            this.aracUcret5.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point);
            this.aracUcret5.UseMnemonic = false;
            this.aracUcret5.TextAlign = ContentAlignment.MiddleLeft;
            this.aracUcret5.TabIndex = 4;
            // 
            // aracSec5
            // 
            this.aracSec5.Location = new Point(176, 192);
            this.aracSec5.Name = "aracSec5";
            this.aracSec5.Ikon = arackiralamaotomasyonu.IkonTuru.Arac;
            this.aracSec5.Size = new Size(154, 36);
            this.aracSec5.Text = "Detay ve kirala";
            this.aracSec5.FlatStyle = FlatStyle.Flat;
            this.aracSec5.FlatAppearance.BorderColor = Color.FromArgb(24, 89, 214);
            this.aracSec5.BackColor = Color.FromArgb(24, 89, 214);
            this.aracSec5.ForeColor = Color.White;
            this.aracSec5.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
            this.aracSec5.Cursor = Cursors.Hand;
            this.aracSec5.UseMnemonic = false;
            this.aracSec5.UseVisualStyleBackColor = false;
            this.aracSec5.Tag = "5";
            this.aracSec5.TabIndex = 5;
            // 
            // oncekiButton
            // 
            this.oncekiButton.Location = new Point(770, 207);
            this.oncekiButton.Name = "oncekiButton";
            this.oncekiButton.Ikon = arackiralamaotomasyonu.IkonTuru.Sol;
            this.oncekiButton.Size = new Size(110, 32);
            this.oncekiButton.Text = "Önceki";
            this.oncekiButton.FlatStyle = FlatStyle.Flat;
            this.oncekiButton.FlatAppearance.BorderColor = Color.FromArgb(220, 229, 242);
            this.oncekiButton.BackColor = Color.White;
            this.oncekiButton.ForeColor = Color.FromArgb(15, 27, 45);
            this.oncekiButton.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
            this.oncekiButton.Cursor = Cursors.Hand;
            this.oncekiButton.UseMnemonic = false;
            this.oncekiButton.UseVisualStyleBackColor = false;
            this.oncekiButton.TabIndex = 11;
            // 
            // sayfaEtiket
            // 
            this.sayfaEtiket.Location = new Point(884, 207);
            this.sayfaEtiket.Name = "sayfaEtiket";
            this.sayfaEtiket.Size = new Size(96, 32);
            this.sayfaEtiket.Text = "1 / 1";
            this.sayfaEtiket.AutoEllipsis = true;
            this.sayfaEtiket.BackColor = Color.Transparent;
            this.sayfaEtiket.ForeColor = Color.FromArgb(77, 93, 117);
            this.sayfaEtiket.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            this.sayfaEtiket.UseMnemonic = false;
            this.sayfaEtiket.TextAlign = ContentAlignment.MiddleCenter;
            this.sayfaEtiket.TabIndex = 12;
            // 
            // sonrakiButton
            // 
            this.sonrakiButton.Location = new Point(984, 207);
            this.sonrakiButton.Name = "sonrakiButton";
            this.sonrakiButton.Ikon = arackiralamaotomasyonu.IkonTuru.Sag;
            this.sonrakiButton.Size = new Size(110, 32);
            this.sonrakiButton.Text = "Sonraki";
            this.sonrakiButton.FlatStyle = FlatStyle.Flat;
            this.sonrakiButton.FlatAppearance.BorderColor = Color.FromArgb(220, 229, 242);
            this.sonrakiButton.BackColor = Color.White;
            this.sonrakiButton.ForeColor = Color.FromArgb(15, 27, 45);
            this.sonrakiButton.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
            this.sonrakiButton.Cursor = Cursors.Hand;
            this.sonrakiButton.UseMnemonic = false;
            this.sonrakiButton.UseVisualStyleBackColor = false;
            this.sonrakiButton.TabIndex = 13;
            this.kart0.Controls.Add(this.aracRozet0);
            this.kart1.Controls.Add(this.aracRozet1);
            this.kart2.Controls.Add(this.aracRozet2);
            this.kart3.Controls.Add(this.aracRozet3);
            this.kart4.Controls.Add(this.aracRozet4);
            this.kart5.Controls.Add(this.aracRozet5);
            this.Controls.Add(this.baslik);
            this.Controls.Add(this.aciklama);
            this.Controls.Add(this.geriButton);
            this.Controls.Add(this.filtrePanel);
            this.filtrePanel.Controls.Add(this.aramaTextEtiket);
            this.filtrePanel.Controls.Add(this.aramaText);
            this.filtrePanel.Controls.Add(this.sinifComboEtiket);
            this.filtrePanel.Controls.Add(this.sinifCombo);
            this.filtrePanel.Controls.Add(this.subeComboEtiket);
            this.filtrePanel.Controls.Add(this.subeCombo);
            this.filtrePanel.Controls.Add(this.alisTarihEtiket);
            this.filtrePanel.Controls.Add(this.alisTarih);
            this.filtrePanel.Controls.Add(this.iadeTarihEtiket);
            this.filtrePanel.Controls.Add(this.iadeTarih);
            this.filtrePanel.Controls.Add(this.musaitCheck);
            this.filtrePanel.Controls.Add(this.siralaEtiket);
            this.filtrePanel.Controls.Add(this.siralaCombo);
            this.filtrePanel.Controls.Add(this.filtreButton);
            this.Controls.Add(this.sonucEtiket);
            this.Controls.Add(this.kart0);
            this.kart0.Controls.Add(this.aracGorsel0);
            this.kart0.Controls.Add(this.aracAd0);
            this.kart0.Controls.Add(this.aracBilgi0);
            this.kart0.Controls.Add(this.aracUcret0);
            this.kart0.Controls.Add(this.aracSec0);
            this.Controls.Add(this.kart1);
            this.kart1.Controls.Add(this.aracGorsel1);
            this.kart1.Controls.Add(this.aracAd1);
            this.kart1.Controls.Add(this.aracBilgi1);
            this.kart1.Controls.Add(this.aracUcret1);
            this.kart1.Controls.Add(this.aracSec1);
            this.Controls.Add(this.kart2);
            this.kart2.Controls.Add(this.aracGorsel2);
            this.kart2.Controls.Add(this.aracAd2);
            this.kart2.Controls.Add(this.aracBilgi2);
            this.kart2.Controls.Add(this.aracUcret2);
            this.kart2.Controls.Add(this.aracSec2);
            this.Controls.Add(this.kart3);
            this.kart3.Controls.Add(this.aracGorsel3);
            this.kart3.Controls.Add(this.aracAd3);
            this.kart3.Controls.Add(this.aracBilgi3);
            this.kart3.Controls.Add(this.aracUcret3);
            this.kart3.Controls.Add(this.aracSec3);
            this.Controls.Add(this.kart4);
            this.kart4.Controls.Add(this.aracGorsel4);
            this.kart4.Controls.Add(this.aracAd4);
            this.kart4.Controls.Add(this.aracBilgi4);
            this.kart4.Controls.Add(this.aracUcret4);
            this.kart4.Controls.Add(this.aracSec4);
            this.Controls.Add(this.kart5);
            this.kart5.Controls.Add(this.aracGorsel5);
            this.kart5.Controls.Add(this.aracAd5);
            this.kart5.Controls.Add(this.aracBilgi5);
            this.kart5.Controls.Add(this.aracUcret5);
            this.kart5.Controls.Add(this.aracSec5);
            this.Controls.Add(this.oncekiButton);
            this.Controls.Add(this.sayfaEtiket);
            this.Controls.Add(this.sonrakiButton);
            // 
            // AracKataloguFormu
            // 
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.AutoScrollMinSize = new Size(1120, 756);
            this.BackColor = Color.FromArgb(244, 247, 252);
            this.ClientSize = new Size(1120, 794);
            this.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AracKataloguFormu";
            this.ShowInTaskbar = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "DriveFlow | Araç Kataloğu";
            this.CancelButton = this.geriButton;
            this.geriButton.Click += new EventHandler(this.geriButton_Click);
            this.aramaText.KeyDown += new KeyEventHandler(this.aramaText_KeyDown);
            this.alisTarih.ValueChanged += new EventHandler(this.alisTarih_ValueChanged);
            this.filtreButton.Click += new EventHandler(this.filtreButton_Click);
            this.aracSec0.Click += new EventHandler(this.aracSec_Click);
            this.aracSec1.Click += new EventHandler(this.aracSec_Click);
            this.aracSec2.Click += new EventHandler(this.aracSec_Click);
            this.aracSec3.Click += new EventHandler(this.aracSec_Click);
            this.aracSec4.Click += new EventHandler(this.aracSec_Click);
            this.aracSec5.Click += new EventHandler(this.aracSec_Click);
            this.oncekiButton.Click += new EventHandler(this.oncekiButton_Click);
            this.sonrakiButton.Click += new EventHandler(this.sonrakiButton_Click);
            ((ISupportInitialize)(this.aracGorsel0)).EndInit();
            ((ISupportInitialize)(this.aracGorsel1)).EndInit();
            ((ISupportInitialize)(this.aracGorsel2)).EndInit();
            ((ISupportInitialize)(this.aracGorsel3)).EndInit();
            ((ISupportInitialize)(this.aracGorsel4)).EndInit();
            ((ISupportInitialize)(this.aracGorsel5)).EndInit();
            this.kart5.ResumeLayout(false);
            this.kart5.PerformLayout();
            this.kart4.ResumeLayout(false);
            this.kart4.PerformLayout();
            this.kart3.ResumeLayout(false);
            this.kart3.PerformLayout();
            this.kart2.ResumeLayout(false);
            this.kart2.PerformLayout();
            this.kart1.ResumeLayout(false);
            this.kart1.PerformLayout();
            this.kart0.ResumeLayout(false);
            this.kart0.PerformLayout();
            this.filtrePanel.ResumeLayout(false);
            this.filtrePanel.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private Label baslik;
        private Label aciklama;
        private YuvarlakDugme geriButton;
        private YuvarlakPanel filtrePanel;
        private Label aramaTextEtiket;
        private TextBox aramaText;
        private Label sinifComboEtiket;
        private ComboBox sinifCombo;
        private Label siralaEtiket;
        private ComboBox siralaCombo;
        private Label subeComboEtiket;
        private ComboBox subeCombo;
        private Label alisTarihEtiket;
        private DateTimePicker alisTarih;
        private Label iadeTarihEtiket;
        private DateTimePicker iadeTarih;
        private TemaOnayKutusu musaitCheck;
        private YuvarlakDugme filtreButton;
        private Label sonucEtiket;
        private YuvarlakPanel kart0;
        private KapakResim aracGorsel0;
        private Label aracRozet0;
        private Label aracAd0;
        private Label aracBilgi0;
        private Label aracUcret0;
        private YuvarlakDugme aracSec0;
        private YuvarlakPanel kart1;
        private KapakResim aracGorsel1;
        private Label aracRozet1;
        private Label aracAd1;
        private Label aracBilgi1;
        private Label aracUcret1;
        private YuvarlakDugme aracSec1;
        private YuvarlakPanel kart2;
        private KapakResim aracGorsel2;
        private Label aracRozet2;
        private Label aracAd2;
        private Label aracBilgi2;
        private Label aracUcret2;
        private YuvarlakDugme aracSec2;
        private YuvarlakPanel kart3;
        private KapakResim aracGorsel3;
        private Label aracRozet3;
        private Label aracAd3;
        private Label aracBilgi3;
        private Label aracUcret3;
        private YuvarlakDugme aracSec3;
        private YuvarlakPanel kart4;
        private KapakResim aracGorsel4;
        private Label aracRozet4;
        private Label aracAd4;
        private Label aracBilgi4;
        private Label aracUcret4;
        private YuvarlakDugme aracSec4;
        private YuvarlakPanel kart5;
        private KapakResim aracGorsel5;
        private Label aracRozet5;
        private Label aracAd5;
        private Label aracBilgi5;
        private Label aracUcret5;
        private YuvarlakDugme aracSec5;
        private YuvarlakDugme oncekiButton;
        private Label sayfaEtiket;
        private YuvarlakDugme sonrakiButton;
    }
}
