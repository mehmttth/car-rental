using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace arackiralamaotomasyonu
{
    partial class AracKiralamaFormu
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
            this.aracGorsel = new PictureBox();
            this.aracAd = new Label();
            this.aracBilgi = new Label();
            this.plakaEtiket = new Label();
            this.subeEtiket = new Label();
            this.ucretEtiket = new Label();
            this.paketOnizleme = new YuvarlakPanel();
            this.paketBaslik = new Label();
            this.paketKisaBaslik = new Label();
            this.paketOrtaBaslik = new Label();
            this.paketUzunBaslik = new Label();
            this.paketKisaFiyat = new Label();
            this.paketOrtaFiyat = new Label();
            this.paketUzunFiyat = new Label();
            this.paketAvantaji = new Label();
            this.alisTarihEtiket = new Label();
            this.alisTarih = new DateTimePicker();
            this.iadeTarihEtiket = new Label();
            this.iadeTarih = new DateTimePicker();
            this.kiralamaTuruEtiket = new Label();
            this.kiralamaTuru = new ComboBox();
            this.sirketPanel = new Panel();
            this.sirketEtiket = new Label();
            this.sirketUnvani = new TextBox();
            this.vergiEtiket = new Label();
            this.vergiNumarasi = new TextBox();
            this.kurumsalTarifeEtiket = new Label();
            this.kurumsalTarife = new ComboBox();
            this.kampanyaEtiket = new Label();
            this.toplamEtiket = new Label();
            this.durumEtiket = new Label();
            this.geriButton = new YuvarlakDugme();
            this.talepButton = new YuvarlakDugme();
            ((ISupportInitialize)(this.aracGorsel)).BeginInit();
            this.SuspendLayout();
            // 
            // baslik
            // 
            this.baslik.Location = new Point(21, 10);
            this.baslik.Name = "baslik";
            this.baslik.Size = new Size(555, 44);
            this.baslik.Text = "Araç detayı ve kiralama";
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
            this.aciklama.Location = new Point(23, 57);
            this.aciklama.Name = "aciklama";
            this.aciklama.Size = new Size(555, 24);
            this.aciklama.Text = "Alış ve iade tarihini seçerek kiralama talebi oluşturun.";
            this.aciklama.AutoEllipsis = true;
            this.aciklama.BackColor = Color.Transparent;
            this.aciklama.ForeColor = Color.FromArgb(77, 93, 117);
            this.aciklama.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            this.aciklama.UseMnemonic = false;
            this.aciklama.TextAlign = ContentAlignment.MiddleLeft;
            this.aciklama.TabIndex = 1;
            // 
            // aracGorsel
            // 
            this.aracGorsel.Location = new Point(22, 96);
            this.aracGorsel.Name = "aracGorsel";
            this.aracGorsel.Size = new Size(245, 155);
            this.aracGorsel.BackColor = Color.FromArgb(244, 247, 252);
            this.aracGorsel.Image = global::arackiralamaotomasyonu.Properties.Resources.Thumb0;
            this.aracGorsel.SizeMode = PictureBoxSizeMode.Zoom;
            this.aracGorsel.TabStop = false;
            this.aracGorsel.TabIndex = 2;
            // 
            // aracAd
            // 
            this.aracAd.Location = new Point(282, 94);
            this.aracAd.Name = "aracAd";
            this.aracAd.Size = new Size(302, 33);
            this.aracAd.Text = "Renault Clio";
            this.aracAd.AutoEllipsis = true;
            this.aracAd.BackColor = Color.Transparent;
            this.aracAd.ForeColor = Color.FromArgb(15, 27, 45);
            this.aracAd.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point);
            this.aracAd.UseMnemonic = false;
            this.aracAd.TextAlign = ContentAlignment.MiddleLeft;
            this.aracAd.TabIndex = 3;
            // 
            // aracBilgi
            // 
            this.aracBilgi.Location = new Point(283, 133);
            this.aracBilgi.Name = "aracBilgi";
            this.aracBilgi.Size = new Size(300, 23);
            this.aracBilgi.Text = "Ekonomi · Manuel · Benzin · 5 koltuk";
            this.aracBilgi.AutoEllipsis = true;
            this.aracBilgi.BackColor = Color.Transparent;
            this.aracBilgi.ForeColor = Color.FromArgb(77, 93, 117);
            this.aracBilgi.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            this.aracBilgi.UseMnemonic = false;
            this.aracBilgi.TextAlign = ContentAlignment.MiddleLeft;
            this.aracBilgi.TabIndex = 4;
            // 
            // plakaEtiket
            // 
            this.plakaEtiket.Location = new Point(283, 160);
            this.plakaEtiket.Name = "plakaEtiket";
            this.plakaEtiket.Size = new Size(300, 22);
            this.plakaEtiket.Text = "Plaka  34 RT 120";
            this.plakaEtiket.AutoEllipsis = true;
            this.plakaEtiket.BackColor = Color.Transparent;
            this.plakaEtiket.ForeColor = Color.FromArgb(15, 27, 45);
            this.plakaEtiket.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            this.plakaEtiket.UseMnemonic = false;
            this.plakaEtiket.TextAlign = ContentAlignment.MiddleLeft;
            this.plakaEtiket.TabIndex = 5;
            // 
            // subeEtiket
            // 
            this.subeEtiket.Location = new Point(283, 187);
            this.subeEtiket.Name = "subeEtiket";
            this.subeEtiket.Size = new Size(300, 22);
            this.subeEtiket.Text = "İstanbul · Kadıköy";
            this.subeEtiket.AutoEllipsis = true;
            this.subeEtiket.BackColor = Color.Transparent;
            this.subeEtiket.ForeColor = Color.FromArgb(15, 27, 45);
            this.subeEtiket.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            this.subeEtiket.UseMnemonic = false;
            this.subeEtiket.TextAlign = ContentAlignment.MiddleLeft;
            this.subeEtiket.TabIndex = 6;
            // 
            // ucretEtiket
            // 
            this.ucretEtiket.Location = new Point(283, 215);
            this.ucretEtiket.Name = "ucretEtiket";
            this.ucretEtiket.Size = new Size(300, 28);
            this.ucretEtiket.Text = "₺990 / gün";
            this.ucretEtiket.AutoEllipsis = true;
            this.ucretEtiket.BackColor = Color.Transparent;
            this.ucretEtiket.ForeColor = Color.FromArgb(24, 89, 214);
            this.ucretEtiket.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            this.ucretEtiket.UseMnemonic = false;
            this.ucretEtiket.TextAlign = ContentAlignment.MiddleLeft;
            this.ucretEtiket.TabIndex = 7;
            // 
            // paketOnizleme
            //
            this.paketOnizleme.Location = new Point(22, 333);
            this.paketOnizleme.Visible = false;
            this.paketOnizleme.Size = new Size(562, 104);
            this.paketOnizleme.BackColor = Tema.BuzMavisi;
            this.paketOnizleme.Name = "paketOnizleme";
            this.paketBaslik.Location = new Point(14, 7);
            this.paketBaslik.Size = new Size(520, 21);
            this.paketBaslik.Text = "Kurumsal aylık paketler";
            this.paketBaslik.ForeColor = Tema.Murekkep;
            this.paketBaslik.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.paketOnizleme.Controls.Add(this.paketBaslik);
            this.paketKisaBaslik.Location = new Point(14, 32);
            this.paketKisaBaslik.Size = new Size(170, 17);
            this.paketKisaBaslik.Text = "1–2 ay";
            this.paketKisaBaslik.ForeColor = Tema.Soluk;
            this.paketKisaFiyat.Location = new Point(14, 49);
            this.paketKisaFiyat.Size = new Size(170, 23);
            this.paketKisaFiyat.AutoEllipsis = true;
            this.paketKisaFiyat.ForeColor = Tema.Murekkep;
            this.paketKisaFiyat.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.paketOnizleme.Controls.Add(this.paketKisaBaslik);
            this.paketOnizleme.Controls.Add(this.paketKisaFiyat);
            this.paketOrtaBaslik.Location = new Point(198, 32);
            this.paketOrtaBaslik.Size = new Size(170, 17);
            this.paketOrtaBaslik.Text = "3–4 ay";
            this.paketOrtaBaslik.ForeColor = Tema.Soluk;
            this.paketOrtaFiyat.Location = new Point(198, 49);
            this.paketOrtaFiyat.Size = new Size(170, 23);
            this.paketOrtaFiyat.AutoEllipsis = true;
            this.paketOrtaFiyat.ForeColor = Tema.Murekkep;
            this.paketOrtaFiyat.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.paketOnizleme.Controls.Add(this.paketOrtaBaslik);
            this.paketOnizleme.Controls.Add(this.paketOrtaFiyat);
            this.paketUzunBaslik.Location = new Point(382, 32);
            this.paketUzunBaslik.Size = new Size(170, 17);
            this.paketUzunBaslik.Text = "5–6 ay";
            this.paketUzunBaslik.ForeColor = Tema.Soluk;
            this.paketUzunFiyat.Location = new Point(382, 49);
            this.paketUzunFiyat.Size = new Size(170, 23);
            this.paketUzunFiyat.AutoEllipsis = true;
            this.paketUzunFiyat.ForeColor = Tema.Murekkep;
            this.paketUzunFiyat.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.paketOnizleme.Controls.Add(this.paketUzunBaslik);
            this.paketOnizleme.Controls.Add(this.paketUzunFiyat);
            this.paketAvantaji.Location = new Point(14, 76);
            this.paketAvantaji.Size = new Size(534, 20);
            this.paketAvantaji.AutoEllipsis = true;
            this.paketAvantaji.ForeColor = Tema.KoyuMavi;
            this.paketOnizleme.Controls.Add(this.paketAvantaji);
            //
            // alisTarihEtiket
            // 
            this.alisTarihEtiket.Location = new Point(22, 270);
            this.alisTarihEtiket.Name = "alisTarihEtiket";
            this.alisTarihEtiket.Size = new Size(169, 20);
            this.alisTarihEtiket.Text = "Alış tarihi";
            this.alisTarihEtiket.AutoEllipsis = true;
            this.alisTarihEtiket.BackColor = Color.Transparent;
            this.alisTarihEtiket.ForeColor = Color.FromArgb(15, 27, 45);
            this.alisTarihEtiket.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            this.alisTarihEtiket.UseMnemonic = false;
            this.alisTarihEtiket.TextAlign = ContentAlignment.MiddleLeft;
            this.alisTarihEtiket.TabIndex = 8;
            // 
            // alisTarih
            // 
            this.alisTarih.Location = new Point(22, 293);
            this.alisTarih.Name = "alisTarih";
            this.alisTarih.Size = new Size(169, 30);
            this.alisTarih.AccessibleName = "Alış tarihi";
            this.alisTarih.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
            this.alisTarih.Format = DateTimePickerFormat.Custom;
            this.alisTarih.CustomFormat = "dd.MM.yyyy";
            this.alisTarih.TabIndex = 9;
            // 
            // iadeTarihEtiket
            // 
            this.iadeTarihEtiket.Location = new Point(211, 270);
            this.iadeTarihEtiket.Name = "iadeTarihEtiket";
            this.iadeTarihEtiket.Size = new Size(169, 20);
            this.iadeTarihEtiket.Text = "İade tarihi";
            this.iadeTarihEtiket.AutoEllipsis = true;
            this.iadeTarihEtiket.BackColor = Color.Transparent;
            this.iadeTarihEtiket.ForeColor = Color.FromArgb(15, 27, 45);
            this.iadeTarihEtiket.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            this.iadeTarihEtiket.UseMnemonic = false;
            this.iadeTarihEtiket.TextAlign = ContentAlignment.MiddleLeft;
            this.iadeTarihEtiket.TabIndex = 10;
            // 
            // iadeTarih
            // 
            this.iadeTarih.Location = new Point(211, 293);
            this.iadeTarih.Name = "iadeTarih";
            this.iadeTarih.Size = new Size(169, 30);
            this.iadeTarih.AccessibleName = "İade tarihi";
            this.iadeTarih.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
            this.iadeTarih.Format = DateTimePickerFormat.Custom;
            this.iadeTarih.CustomFormat = "dd.MM.yyyy";
            this.iadeTarih.TabIndex = 11;
            // 
            // kiralamaTuru
            //
            this.kiralamaTuruEtiket.Location = new Point(400, 270);
            this.kiralamaTuruEtiket.Size = new Size(184, 20);
            this.kiralamaTuruEtiket.Text = "Kiralama türü";
            this.kiralamaTuruEtiket.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.kiralamaTuru.Location = new Point(400, 293);
            this.kiralamaTuru.Size = new Size(184, 30);
            this.kiralamaTuru.DropDownStyle = ComboBoxStyle.DropDownList;
            this.kiralamaTuru.Items.AddRange(new object[] { "Bireysel", "Kurumsal" });
            this.kiralamaTuru.AccessibleName = "Kiralama türü";
            this.kiralamaTuru.TabIndex = 12;
            this.kiralamaTuru.SelectedIndexChanged += new EventHandler(this.kiralamaTuru_SelectedIndexChanged);
            //
            // sirketPanel
            //
            this.sirketPanel.Location = new Point(22, 440);
            this.sirketPanel.Size = new Size(562, 116);
            this.sirketPanel.TabIndex = 13;
            this.sirketPanel.Visible = false;
            this.sirketEtiket.Location = new Point(0, 0);
            this.sirketEtiket.Size = new Size(358, 20);
            this.sirketEtiket.Text = "Şirket unvanı";
            this.sirketUnvani.Location = new Point(0, 23);
            this.sirketUnvani.Size = new Size(358, 26);
            this.sirketUnvani.MaxLength = 160;
            this.sirketUnvani.AccessibleName = "Şirket unvanı";
            this.sirketUnvani.TabIndex = 1;
            this.vergiEtiket.Location = new Point(378, 0);
            this.vergiEtiket.Size = new Size(184, 20);
            this.vergiEtiket.Text = "Vergi kimlik numarası";
            this.vergiNumarasi.Location = new Point(378, 23);
            this.vergiNumarasi.Size = new Size(184, 26);
            this.vergiNumarasi.MaxLength = 10;
            this.vergiNumarasi.AccessibleName = "Vergi kimlik numarası";
            this.vergiNumarasi.TabIndex = 2;
            this.sirketPanel.Controls.Add(this.sirketEtiket);
            this.sirketPanel.Controls.Add(this.sirketUnvani);
            this.sirketPanel.Controls.Add(this.vergiEtiket);
            this.kurumsalTarifeEtiket.Location = new Point(0, 55);
            this.kurumsalTarifeEtiket.Size = new Size(358, 20);
            this.kurumsalTarifeEtiket.Text = "Kurumsal tarife";
            this.kurumsalTarife.Location = new Point(0, 77);
            this.kurumsalTarife.Size = new Size(358, 30);
            this.kurumsalTarife.DropDownStyle = ComboBoxStyle.DropDownList;
            this.kurumsalTarife.AccessibleName = "Kurumsal tarife";
            this.kurumsalTarife.TabIndex = 3;
            this.kurumsalTarife.SelectedIndexChanged += new EventHandler(this.kurumsalTarife_SelectedIndexChanged);
            this.sirketPanel.Controls.Add(this.vergiNumarasi);
            this.sirketPanel.Controls.Add(this.kurumsalTarifeEtiket);
            this.sirketPanel.Controls.Add(this.kurumsalTarife);
            //
            // kampanyaEtiket
            //
            this.kampanyaEtiket.Location = new Point(22, 586);
            this.kampanyaEtiket.Size = new Size(560, 23);
            this.kampanyaEtiket.AutoEllipsis = true;
            this.kampanyaEtiket.ForeColor = Color.FromArgb(15, 68, 168);
            this.kampanyaEtiket.UseMnemonic = false;
            //
            // toplamEtiket
            // 
            this.toplamEtiket.Location = new Point(22, 557);
            this.toplamEtiket.Name = "toplamEtiket";
            this.toplamEtiket.Size = new Size(560, 26);
            this.toplamEtiket.Text = "1 gün  ·  Toplam ₺990";
            this.toplamEtiket.AutoEllipsis = true;
            this.toplamEtiket.BackColor = Color.Transparent;
            this.toplamEtiket.ForeColor = Color.FromArgb(24, 89, 214);
            this.toplamEtiket.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            this.toplamEtiket.UseMnemonic = false;
            this.toplamEtiket.TextAlign = ContentAlignment.MiddleLeft;
            this.toplamEtiket.TabIndex = 12;
            // 
            // durumEtiket
            // 
            this.durumEtiket.Location = new Point(22, 611);
            this.durumEtiket.Name = "durumEtiket";
            this.durumEtiket.Size = new Size(560, 23);
            this.durumEtiket.Text = "Seçilen tarihlerde müsait";
            this.durumEtiket.AutoEllipsis = true;
            this.durumEtiket.BackColor = Color.Transparent;
            this.durumEtiket.ForeColor = Color.FromArgb(77, 93, 117);
            this.durumEtiket.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            this.durumEtiket.UseMnemonic = false;
            this.durumEtiket.TextAlign = ContentAlignment.MiddleLeft;
            this.durumEtiket.TabIndex = 13;
            // 
            // geriButton
            // 
            this.geriButton.Location = new Point(22, 649);
            this.geriButton.Name = "geriButton";
            this.geriButton.Ikon = arackiralamaotomasyonu.IkonTuru.Iptal;
            this.geriButton.Size = new Size(110, 39);
            this.geriButton.Text = "Kapat";
            this.geriButton.FlatStyle = FlatStyle.Flat;
            this.geriButton.FlatAppearance.BorderColor = Color.FromArgb(220, 229, 242);
            this.geriButton.BackColor = Color.White;
            this.geriButton.ForeColor = Color.FromArgb(15, 27, 45);
            this.geriButton.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
            this.geriButton.Cursor = Cursors.Hand;
            this.geriButton.UseMnemonic = false;
            this.geriButton.UseVisualStyleBackColor = false;
            this.geriButton.TabIndex = 14;
            // 
            // talepButton
            // 
            this.talepButton.Location = new Point(360, 649);
            this.talepButton.Name = "talepButton";
            this.talepButton.Ikon = arackiralamaotomasyonu.IkonTuru.Takvim;
            this.talepButton.Size = new Size(224, 39);
            this.talepButton.Text = "Kiralama talebi oluştur";
            this.talepButton.FlatStyle = FlatStyle.Flat;
            this.talepButton.FlatAppearance.BorderColor = Color.FromArgb(24, 89, 214);
            this.talepButton.BackColor = Color.FromArgb(24, 89, 214);
            this.talepButton.ForeColor = Color.White;
            this.talepButton.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
            this.talepButton.Cursor = Cursors.Hand;
            this.talepButton.UseMnemonic = false;
            this.talepButton.UseVisualStyleBackColor = false;
            this.talepButton.TabIndex = 15;
            this.Controls.Add(this.baslik);
            this.Controls.Add(this.aciklama);
            this.Controls.Add(this.aracGorsel);
            this.Controls.Add(this.aracAd);
            this.Controls.Add(this.aracBilgi);
            this.Controls.Add(this.plakaEtiket);
            this.Controls.Add(this.subeEtiket);
            this.Controls.Add(this.ucretEtiket);
            this.Controls.Add(this.paketOnizleme);
            this.Controls.Add(this.alisTarihEtiket);
            this.Controls.Add(this.alisTarih);
            this.Controls.Add(this.iadeTarihEtiket);
            this.Controls.Add(this.iadeTarih);
            this.Controls.Add(this.kiralamaTuruEtiket);
            this.Controls.Add(this.kiralamaTuru);
            this.Controls.Add(this.sirketPanel);
            this.Controls.Add(this.toplamEtiket);
            this.Controls.Add(this.kampanyaEtiket);
            this.Controls.Add(this.durumEtiket);
            this.Controls.Add(this.geriButton);
            this.Controls.Add(this.talepButton);
            // 
            // AracKiralamaFormu
            // 
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.AutoScrollMinSize = new Size(607, 713);
            this.BackColor = Color.White;
            this.ClientSize = new Size(607, 713);
            this.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AracKiralamaFormu";
            this.ShowInTaskbar = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "DriveFlow | Araç Detayı ve Kiralama";
            this.CancelButton = this.geriButton;
            this.AcceptButton = this.talepButton;
            this.alisTarih.ValueChanged += new EventHandler(this.alisTarih_ValueChanged);
            this.iadeTarih.ValueChanged += new EventHandler(this.iadeTarih_ValueChanged);
            this.geriButton.Click += new EventHandler(this.geriButton_Click);
            this.talepButton.Click += new EventHandler(this.talepButton_Click);
            ((ISupportInitialize)(this.aracGorsel)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private Label baslik;
        private Label aciklama;
        private PictureBox aracGorsel;
        private Label aracAd;
        private Label aracBilgi;
        private Label plakaEtiket;
        private Label subeEtiket;
        private Label ucretEtiket;
        private YuvarlakPanel paketOnizleme;
        private Label paketBaslik;
        private Label paketKisaBaslik;
        private Label paketOrtaBaslik;
        private Label paketUzunBaslik;
        private Label paketKisaFiyat;
        private Label paketOrtaFiyat;
        private Label paketUzunFiyat;
        private Label paketAvantaji;
        private Label alisTarihEtiket;
        private DateTimePicker alisTarih;
        private Label iadeTarihEtiket;
        private DateTimePicker iadeTarih;
        private Label kiralamaTuruEtiket;
        private ComboBox kiralamaTuru;
        private Panel sirketPanel;
        private Label sirketEtiket;
        private TextBox sirketUnvani;
        private Label vergiEtiket;
        private TextBox vergiNumarasi;
        private Label kurumsalTarifeEtiket;
        private ComboBox kurumsalTarife;
        private Label kampanyaEtiket;
        private Label toplamEtiket;
        private Label durumEtiket;
        private YuvarlakDugme geriButton;
        private YuvarlakDugme talepButton;
    }
}
