using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace arackiralamaotomasyonu
{
    partial class KayitFormu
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
            this.gorselPanel = new arackiralamaotomasyonu.KapakPanel();
            this.markaSimgesi = new PictureBox();
            this.gorselBaslik = new Label();
            this.gorselAciklama = new Label();
            this.subeler = new Label();
            this.sureEtiket = new Label();
            this.kayitKarti = new arackiralamaotomasyonu.YuvarlakPanel();
            this.baslik = new Label();
            this.aciklama = new Label();
            this.adTextEtiket = new Label();
            this.adKutu = new arackiralamaotomasyonu.YuvarlakPanel();
            this.adText = new TextBox();
            this.epostaTextEtiket = new Label();
            this.epostaKutu = new arackiralamaotomasyonu.YuvarlakPanel();
            this.epostaText = new TextBox();
            this.telefonTextEtiket = new Label();
            this.telefonKutu = new arackiralamaotomasyonu.YuvarlakPanel();
            this.telefonText = new TextBox();
            this.dogumTarihEtiket = new Label();
            this.dogumTarih = new DateTimePicker();
            this.ehliyetTarihEtiket = new Label();
            this.ehliyetTarih = new DateTimePicker();
            this.parolaTextEtiket = new Label();
            this.parolaKutu = new arackiralamaotomasyonu.YuvarlakPanel();
            this.parolaText = new TextBox();
            this.tekrarTextEtiket = new Label();
            this.tekrarKutu = new arackiralamaotomasyonu.YuvarlakPanel();
            this.tekrarText = new TextBox();
            this.kayitButton = new arackiralamaotomasyonu.YuvarlakDugme();
            this.geriButton = new arackiralamaotomasyonu.YuvarlakDugme();
            this.gorselPanel.SuspendLayout();
            this.kayitKarti.SuspendLayout();
            this.adKutu.SuspendLayout();
            this.epostaKutu.SuspendLayout();
            this.telefonKutu.SuspendLayout();
            this.parolaKutu.SuspendLayout();
            this.tekrarKutu.SuspendLayout();
            this.SuspendLayout();
            // 
            // gorselPanel
            // 
            this.gorselPanel.BackColor = Color.FromArgb(10, 37, 64);
            this.gorselPanel.BackgroundImage = global::arackiralamaotomasyonu.Properties.Resources.Hero;
            this.gorselPanel.Controls.Add(this.markaSimgesi);
            this.gorselPanel.Controls.Add(this.gorselBaslik);
            this.gorselPanel.Controls.Add(this.gorselAciklama);
            this.gorselPanel.Controls.Add(this.subeler);
            this.gorselPanel.Controls.Add(this.sureEtiket);
            this.gorselPanel.Location = new Point(0, 0);
            this.gorselPanel.Name = "gorselPanel";
            this.gorselPanel.Size = new Size(560, 700);
            this.gorselPanel.TabIndex = 0;
            // 
            // markaSimgesi
            // 
            this.markaSimgesi.BackColor = Color.Transparent;
            this.markaSimgesi.Image = global::arackiralamaotomasyonu.Properties.Resources.Logo;
            this.markaSimgesi.Location = new Point(46, 40);
            this.markaSimgesi.Name = "markaSimgesi";
            this.markaSimgesi.Size = new Size(116, 56);
            this.markaSimgesi.SizeMode = PictureBoxSizeMode.Zoom;
            this.markaSimgesi.TabStop = false;
            // 
            // gorselBaslik
            // 
            this.gorselBaslik.BackColor = Color.Transparent;
            this.gorselBaslik.Font = new Font("Segoe UI", 34F, FontStyle.Bold);
            this.gorselBaslik.ForeColor = Color.White;
            this.gorselBaslik.Location = new Point(42, 124);
            this.gorselBaslik.Name = "gorselBaslik";
            this.gorselBaslik.Size = new Size(470, 130);
            this.gorselBaslik.Text = "Yolculuk burada\nbaşlar.";
            this.gorselBaslik.UseMnemonic = false;
            this.gorselBaslik.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // gorselAciklama
            // 
            this.gorselAciklama.BackColor = Color.Transparent;
            this.gorselAciklama.Font = new Font("Segoe UI", 12F);
            this.gorselAciklama.ForeColor = Color.FromArgb(211, 224, 242);
            this.gorselAciklama.Location = new Point(48, 260);
            this.gorselAciklama.Name = "gorselAciklama";
            this.gorselAciklama.Size = new Size(440, 52);
            this.gorselAciklama.Text = "Aracını seç, tarihlerini belirle ve kiralamanı tek ekrandan yönet.";
            this.gorselAciklama.UseMnemonic = false;
            // 
            // subeler
            // 
            this.subeler.BackColor = Color.FromArgb(10, 37, 64);
            this.subeler.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.subeler.ForeColor = Color.White;
            this.subeler.Location = new Point(48, 624);
            this.subeler.Name = "subeler";
            this.subeler.Size = new Size(150, 36);
            this.subeler.Text = "İstanbul · Ankara";
            this.subeler.UseMnemonic = false;
            this.subeler.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // sureEtiket
            // 
            this.sureEtiket.BackColor = Color.FromArgb(10, 37, 64);
            this.sureEtiket.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.sureEtiket.ForeColor = Color.White;
            this.sureEtiket.Location = new Point(208, 624);
            this.sureEtiket.Name = "sureEtiket";
            this.sureEtiket.Size = new Size(160, 36);
            this.sureEtiket.Text = "1–60 gün kiralama";
            this.sureEtiket.UseMnemonic = false;
            this.sureEtiket.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // kayitKarti
            // 
            this.kayitKarti.BackColor = Color.White;
            this.kayitKarti.Controls.Add(this.baslik);
            this.kayitKarti.Controls.Add(this.aciklama);
            this.kayitKarti.Controls.Add(this.adTextEtiket);
            this.kayitKarti.Controls.Add(this.adKutu);
            this.kayitKarti.Controls.Add(this.epostaTextEtiket);
            this.kayitKarti.Controls.Add(this.epostaKutu);
            this.kayitKarti.Controls.Add(this.telefonTextEtiket);
            this.kayitKarti.Controls.Add(this.telefonKutu);
            this.kayitKarti.Controls.Add(this.dogumTarihEtiket);
            this.kayitKarti.Controls.Add(this.dogumTarih);
            this.kayitKarti.Controls.Add(this.ehliyetTarihEtiket);
            this.kayitKarti.Controls.Add(this.ehliyetTarih);
            this.kayitKarti.Controls.Add(this.parolaTextEtiket);
            this.kayitKarti.Controls.Add(this.parolaKutu);
            this.kayitKarti.Controls.Add(this.tekrarTextEtiket);
            this.kayitKarti.Controls.Add(this.tekrarKutu);
            this.kayitKarti.Controls.Add(this.kayitButton);
            this.kayitKarti.Controls.Add(this.geriButton);
            this.kayitKarti.Location = new Point(600, 40);
            this.kayitKarti.Name = "kayitKarti";
            this.kayitKarti.Size = new Size(480, 620);
            this.kayitKarti.TabIndex = 1;
            this.kayitKarti.Yaricap = 20;
            // 
            // baslik
            // 
            this.baslik.BackColor = Color.Transparent;
            this.baslik.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            this.baslik.ForeColor = Color.FromArgb(10, 37, 64);
            this.baslik.Location = new Point(32, 24);
            this.baslik.Name = "baslik";
            this.baslik.Size = new Size(416, 46);
            this.baslik.Text = "Hesap oluştur";
            this.baslik.UseMnemonic = false;
            this.baslik.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // aciklama
            // 
            this.aciklama.BackColor = Color.Transparent;
            this.aciklama.Font = new Font("Segoe UI", 10F);
            this.aciklama.ForeColor = Color.FromArgb(77, 93, 117);
            this.aciklama.Location = new Point(36, 70);
            this.aciklama.Name = "aciklama";
            this.aciklama.Size = new Size(408, 22);
            this.aciklama.Text = "Üyelik için 21 yaş ve en az 2 yıllık ehliyet gerekir.";
            this.aciklama.UseMnemonic = false;
            // 
            // adTextEtiket
            // 
            this.adTextEtiket.BackColor = Color.Transparent;
            this.adTextEtiket.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.adTextEtiket.ForeColor = Color.FromArgb(15, 27, 45);
            this.adTextEtiket.Location = new Point(36, 106);
            this.adTextEtiket.Name = "adTextEtiket";
            this.adTextEtiket.Size = new Size(408, 20);
            this.adTextEtiket.Text = "Ad ve soyad";
            this.adTextEtiket.UseMnemonic = false;
            // 
            // adKutu
            // 
            this.adKutu.BackColor = Color.White;
            this.adKutu.Controls.Add(this.adText);
            this.adKutu.KenarRengi = Color.FromArgb(196, 211, 234);
            this.adKutu.Location = new Point(36, 128);
            this.adKutu.Name = "adKutu";
            this.adKutu.Size = new Size(408, 42);
            this.adKutu.TabIndex = 2;
            this.adKutu.Yaricap = 10;
            // 
            // adText
            // 
            this.adText.AccessibleName = "Ad ve soyad";
            this.adText.BorderStyle = BorderStyle.None;
            this.adText.Font = new Font("Segoe UI", 10.5F);
            this.adText.ForeColor = Color.FromArgb(15, 27, 45);
            this.adText.Location = new Point(12, 11);
            this.adText.MaxLength = 120;
            this.adText.Name = "adText";
            this.adText.Size = new Size(384, 20);
            this.adText.TabIndex = 0;
            // 
            // epostaTextEtiket
            // 
            this.epostaTextEtiket.BackColor = Color.Transparent;
            this.epostaTextEtiket.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.epostaTextEtiket.ForeColor = Color.FromArgb(15, 27, 45);
            this.epostaTextEtiket.Location = new Point(36, 180);
            this.epostaTextEtiket.Name = "epostaTextEtiket";
            this.epostaTextEtiket.Size = new Size(408, 20);
            this.epostaTextEtiket.Text = "E-posta adresi";
            this.epostaTextEtiket.UseMnemonic = false;
            // 
            // epostaKutu
            // 
            this.epostaKutu.BackColor = Color.White;
            this.epostaKutu.Controls.Add(this.epostaText);
            this.epostaKutu.KenarRengi = Color.FromArgb(196, 211, 234);
            this.epostaKutu.Location = new Point(36, 202);
            this.epostaKutu.Name = "epostaKutu";
            this.epostaKutu.Size = new Size(408, 42);
            this.epostaKutu.TabIndex = 4;
            this.epostaKutu.Yaricap = 10;
            // 
            // epostaText
            // 
            this.epostaText.AccessibleName = "E-posta adresi";
            this.epostaText.BorderStyle = BorderStyle.None;
            this.epostaText.Font = new Font("Segoe UI", 10.5F);
            this.epostaText.ForeColor = Color.FromArgb(15, 27, 45);
            this.epostaText.Location = new Point(12, 11);
            this.epostaText.MaxLength = 120;
            this.epostaText.Name = "epostaText";
            this.epostaText.Size = new Size(384, 20);
            this.epostaText.TabIndex = 0;
            // 
            // telefonTextEtiket
            // 
            this.telefonTextEtiket.BackColor = Color.Transparent;
            this.telefonTextEtiket.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.telefonTextEtiket.ForeColor = Color.FromArgb(15, 27, 45);
            this.telefonTextEtiket.Location = new Point(36, 254);
            this.telefonTextEtiket.Name = "telefonTextEtiket";
            this.telefonTextEtiket.Size = new Size(408, 20);
            this.telefonTextEtiket.Text = "Telefon";
            this.telefonTextEtiket.UseMnemonic = false;
            // 
            // telefonKutu
            // 
            this.telefonKutu.BackColor = Color.White;
            this.telefonKutu.Controls.Add(this.telefonText);
            this.telefonKutu.KenarRengi = Color.FromArgb(196, 211, 234);
            this.telefonKutu.Location = new Point(36, 276);
            this.telefonKutu.Name = "telefonKutu";
            this.telefonKutu.Size = new Size(408, 42);
            this.telefonKutu.TabIndex = 6;
            this.telefonKutu.Yaricap = 10;
            // 
            // telefonText
            // 
            this.telefonText.AccessibleName = "Telefon";
            this.telefonText.BorderStyle = BorderStyle.None;
            this.telefonText.Font = new Font("Segoe UI", 10.5F);
            this.telefonText.ForeColor = Color.FromArgb(15, 27, 45);
            this.telefonText.Location = new Point(12, 11);
            this.telefonText.MaxLength = 22;
            this.telefonText.Name = "telefonText";
            this.telefonText.Size = new Size(384, 20);
            this.telefonText.TabIndex = 0;
            // 
            // dogumTarihEtiket
            // 
            this.dogumTarihEtiket.BackColor = Color.Transparent;
            this.dogumTarihEtiket.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.dogumTarihEtiket.ForeColor = Color.FromArgb(15, 27, 45);
            this.dogumTarihEtiket.Location = new Point(36, 328);
            this.dogumTarihEtiket.Name = "dogumTarihEtiket";
            this.dogumTarihEtiket.Size = new Size(198, 20);
            this.dogumTarihEtiket.Text = "Doğum tarihi";
            this.dogumTarihEtiket.UseMnemonic = false;
            // 
            // dogumTarih
            // 
            this.dogumTarih.AccessibleName = "Doğum tarihi";
            this.dogumTarih.CustomFormat = "dd.MM.yyyy";
            this.dogumTarih.Font = new Font("Segoe UI", 10.5F);
            this.dogumTarih.Format = DateTimePickerFormat.Custom;
            this.dogumTarih.Location = new Point(36, 350);
            this.dogumTarih.Name = "dogumTarih";
            this.dogumTarih.Size = new Size(198, 30);
            this.dogumTarih.TabIndex = 8;
            // 
            // ehliyetTarihEtiket
            // 
            this.ehliyetTarihEtiket.BackColor = Color.Transparent;
            this.ehliyetTarihEtiket.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.ehliyetTarihEtiket.ForeColor = Color.FromArgb(15, 27, 45);
            this.ehliyetTarihEtiket.Location = new Point(246, 328);
            this.ehliyetTarihEtiket.Name = "ehliyetTarihEtiket";
            this.ehliyetTarihEtiket.Size = new Size(198, 20);
            this.ehliyetTarihEtiket.Text = "Ehliyet alış tarihi";
            this.ehliyetTarihEtiket.UseMnemonic = false;
            // 
            // ehliyetTarih
            // 
            this.ehliyetTarih.AccessibleName = "Ehliyet alış tarihi";
            this.ehliyetTarih.CustomFormat = "dd.MM.yyyy";
            this.ehliyetTarih.Font = new Font("Segoe UI", 10.5F);
            this.ehliyetTarih.Format = DateTimePickerFormat.Custom;
            this.ehliyetTarih.Location = new Point(246, 350);
            this.ehliyetTarih.Name = "ehliyetTarih";
            this.ehliyetTarih.Size = new Size(198, 30);
            this.ehliyetTarih.TabIndex = 10;
            // 
            // parolaTextEtiket
            // 
            this.parolaTextEtiket.BackColor = Color.Transparent;
            this.parolaTextEtiket.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.parolaTextEtiket.ForeColor = Color.FromArgb(15, 27, 45);
            this.parolaTextEtiket.Location = new Point(36, 396);
            this.parolaTextEtiket.Name = "parolaTextEtiket";
            this.parolaTextEtiket.Size = new Size(198, 20);
            this.parolaTextEtiket.Text = "Parola (en az 8 karakter)";
            this.parolaTextEtiket.UseMnemonic = false;
            // 
            // parolaKutu
            // 
            this.parolaKutu.BackColor = Color.White;
            this.parolaKutu.Controls.Add(this.parolaText);
            this.parolaKutu.KenarRengi = Color.FromArgb(196, 211, 234);
            this.parolaKutu.Location = new Point(36, 418);
            this.parolaKutu.Name = "parolaKutu";
            this.parolaKutu.Size = new Size(198, 42);
            this.parolaKutu.TabIndex = 12;
            this.parolaKutu.Yaricap = 10;
            // 
            // parolaText
            // 
            this.parolaText.AccessibleName = "Parola";
            this.parolaText.BorderStyle = BorderStyle.None;
            this.parolaText.Font = new Font("Segoe UI", 10.5F);
            this.parolaText.ForeColor = Color.FromArgb(15, 27, 45);
            this.parolaText.Location = new Point(12, 11);
            this.parolaText.MaxLength = 120;
            this.parolaText.Name = "parolaText";
            this.parolaText.Size = new Size(174, 20);
            this.parolaText.TabIndex = 0;
            this.parolaText.UseSystemPasswordChar = true;
            // 
            // tekrarTextEtiket
            // 
            this.tekrarTextEtiket.BackColor = Color.Transparent;
            this.tekrarTextEtiket.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.tekrarTextEtiket.ForeColor = Color.FromArgb(15, 27, 45);
            this.tekrarTextEtiket.Location = new Point(246, 396);
            this.tekrarTextEtiket.Name = "tekrarTextEtiket";
            this.tekrarTextEtiket.Size = new Size(198, 20);
            this.tekrarTextEtiket.Text = "Parola tekrar";
            this.tekrarTextEtiket.UseMnemonic = false;
            // 
            // tekrarKutu
            // 
            this.tekrarKutu.BackColor = Color.White;
            this.tekrarKutu.Controls.Add(this.tekrarText);
            this.tekrarKutu.KenarRengi = Color.FromArgb(196, 211, 234);
            this.tekrarKutu.Location = new Point(246, 418);
            this.tekrarKutu.Name = "tekrarKutu";
            this.tekrarKutu.Size = new Size(198, 42);
            this.tekrarKutu.TabIndex = 14;
            this.tekrarKutu.Yaricap = 10;
            // 
            // tekrarText
            // 
            this.tekrarText.AccessibleName = "Parola tekrar";
            this.tekrarText.BorderStyle = BorderStyle.None;
            this.tekrarText.Font = new Font("Segoe UI", 10.5F);
            this.tekrarText.ForeColor = Color.FromArgb(15, 27, 45);
            this.tekrarText.Location = new Point(12, 11);
            this.tekrarText.MaxLength = 120;
            this.tekrarText.Name = "tekrarText";
            this.tekrarText.Size = new Size(174, 20);
            this.tekrarText.TabIndex = 0;
            this.tekrarText.UseSystemPasswordChar = true;
            // 
            // kayitButton
            // 
            this.kayitButton.BackColor = Color.FromArgb(24, 89, 214);
            this.kayitButton.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            this.kayitButton.ForeColor = Color.White;
            this.kayitButton.Ikon = arackiralamaotomasyonu.IkonTuru.KisiEkle;
            this.kayitButton.Location = new Point(36, 484);
            this.kayitButton.Name = "kayitButton";
            this.kayitButton.Size = new Size(408, 50);
            this.kayitButton.TabIndex = 16;
            this.kayitButton.Text = "Kayıt ol";
            this.kayitButton.UseMnemonic = false;
            this.kayitButton.UseVisualStyleBackColor = false;
            this.kayitButton.Click += new EventHandler(this.kayitButton_Click);
            // 
            // geriButton
            // 
            this.geriButton.BackColor = Color.White;
            this.geriButton.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            this.geriButton.ForeColor = Color.FromArgb(10, 37, 64);
            this.geriButton.Ikon = arackiralamaotomasyonu.IkonTuru.Geri;
            this.geriButton.Location = new Point(36, 544);
            this.geriButton.Name = "geriButton";
            this.geriButton.Size = new Size(408, 46);
            this.geriButton.TabIndex = 17;
            this.geriButton.Text = "Giriş ekranına dön";
            this.geriButton.UseMnemonic = false;
            this.geriButton.UseVisualStyleBackColor = false;
            this.geriButton.Click += new EventHandler(this.geriButton_Click);
            this.geriButton.FlatAppearance.BorderColor = Color.FromArgb(196, 211, 234);
            // 
            // KayitFormu
            // 
            this.AcceptButton = this.kayitButton;
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.BackColor = Color.FromArgb(244, 247, 252);
            this.CancelButton = this.geriButton;
            this.ClientSize = new Size(1120, 700);
            this.Controls.Add(this.gorselPanel);
            this.Controls.Add(this.kayitKarti);
            this.Font = new Font("Segoe UI", 9F);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "KayitFormu";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "DriveFlow | Kayıt Ol";
            this.tekrarKutu.ResumeLayout(false);
            this.parolaKutu.ResumeLayout(false);
            this.telefonKutu.ResumeLayout(false);
            this.epostaKutu.ResumeLayout(false);
            this.adKutu.ResumeLayout(false);
            this.kayitKarti.ResumeLayout(false);
            this.gorselPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private KapakPanel gorselPanel;
        private PictureBox markaSimgesi;
        private Label gorselBaslik;
        private Label gorselAciklama;
        private Label subeler;
        private Label sureEtiket;
        private YuvarlakPanel kayitKarti;
        private Label baslik;
        private Label aciklama;
        private Label adTextEtiket;
        private YuvarlakPanel adKutu;
        private TextBox adText;
        private Label epostaTextEtiket;
        private YuvarlakPanel epostaKutu;
        private TextBox epostaText;
        private Label telefonTextEtiket;
        private YuvarlakPanel telefonKutu;
        private TextBox telefonText;
        private Label dogumTarihEtiket;
        private DateTimePicker dogumTarih;
        private Label ehliyetTarihEtiket;
        private DateTimePicker ehliyetTarih;
        private Label parolaTextEtiket;
        private YuvarlakPanel parolaKutu;
        private TextBox parolaText;
        private Label tekrarTextEtiket;
        private YuvarlakPanel tekrarKutu;
        private TextBox tekrarText;
        private YuvarlakDugme kayitButton;
        private YuvarlakDugme geriButton;
    }
}
