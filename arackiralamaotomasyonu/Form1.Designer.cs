using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace arackiralamaotomasyonu
{
    partial class Form1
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
            this.markaSimgesi = new System.Windows.Forms.PictureBox();
            this.gorselBaslik = new System.Windows.Forms.Label();
            this.gorselAciklama = new System.Windows.Forms.Label();
            this.subeler = new System.Windows.Forms.Label();
            this.sureEtiket = new System.Windows.Forms.Label();
            this.girisKarti = new arackiralamaotomasyonu.YuvarlakPanel();
            this.baslik = new System.Windows.Forms.Label();
            this.aciklama = new System.Windows.Forms.Label();
            this.epostaTextEtiket = new System.Windows.Forms.Label();
            this.epostaKutu = new arackiralamaotomasyonu.YuvarlakPanel();
            this.epostaText = new System.Windows.Forms.TextBox();
            this.parolaTextEtiket = new System.Windows.Forms.Label();
            this.parolaSifirlaButton = new arackiralamaotomasyonu.YuvarlakDugme();
            this.parolaKutu = new arackiralamaotomasyonu.YuvarlakPanel();
            this.parolaText = new System.Windows.Forms.TextBox();
            this.parolaGoster = new arackiralamaotomasyonu.TemaOnayKutusu();
            this.girisButton = new arackiralamaotomasyonu.YuvarlakDugme();
            this.kayitButton = new arackiralamaotomasyonu.YuvarlakDugme();
            this.ayracCizgi = new System.Windows.Forms.Label();
            this.demoEtiket = new System.Windows.Forms.Label();
            this.uyeDemoButton = new arackiralamaotomasyonu.YuvarlakDugme();
            this.adminDemoButton = new arackiralamaotomasyonu.YuvarlakDugme();
            this.gorselPanel.SuspendLayout();
            this.girisKarti.SuspendLayout();
            this.epostaKutu.SuspendLayout();
            this.parolaKutu.SuspendLayout();
            this.SuspendLayout();
            //
            // gorselPanel
            //
            this.gorselPanel.BackColor = System.Drawing.Color.FromArgb(10, 37, 64);
            this.gorselPanel.BackgroundImage = global::arackiralamaotomasyonu.Properties.Resources.Hero;
            this.gorselPanel.Controls.Add(this.markaSimgesi);
            this.gorselPanel.Controls.Add(this.gorselBaslik);
            this.gorselPanel.Controls.Add(this.gorselAciklama);
            this.gorselPanel.Controls.Add(this.subeler);
            this.gorselPanel.Controls.Add(this.sureEtiket);
            this.gorselPanel.Location = new System.Drawing.Point(0, 0);
            this.gorselPanel.Name = "gorselPanel";
            this.gorselPanel.Size = new System.Drawing.Size(560, 700);
            this.gorselPanel.TabIndex = 0;
            //
            // markaSimgesi
            //
            this.markaSimgesi.BackColor = System.Drawing.Color.Transparent;
            this.markaSimgesi.Image = global::arackiralamaotomasyonu.Properties.Resources.Logo;
            this.markaSimgesi.Location = new System.Drawing.Point(46, 40);
            this.markaSimgesi.Name = "markaSimgesi";
            this.markaSimgesi.Size = new System.Drawing.Size(116, 56);
            this.markaSimgesi.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.markaSimgesi.TabStop = false;
            //
            //
            //
            // gorselBaslik
            //
            this.gorselBaslik.BackColor = System.Drawing.Color.Transparent;
            this.gorselBaslik.Font = new System.Drawing.Font("Segoe UI", 34F, System.Drawing.FontStyle.Bold);
            this.gorselBaslik.ForeColor = System.Drawing.Color.White;
            this.gorselBaslik.Location = new System.Drawing.Point(42, 124);
            this.gorselBaslik.Name = "gorselBaslik";
            this.gorselBaslik.Size = new System.Drawing.Size(470, 130);
            this.gorselBaslik.TabIndex = 2;
            this.gorselBaslik.Text = "Yolculuk burada\nbaşlar.";
            this.gorselBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.gorselBaslik.UseMnemonic = false;
            //
            // gorselAciklama
            //
            this.gorselAciklama.BackColor = System.Drawing.Color.Transparent;
            this.gorselAciklama.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.gorselAciklama.ForeColor = System.Drawing.Color.FromArgb(211, 224, 242);
            this.gorselAciklama.Location = new System.Drawing.Point(48, 260);
            this.gorselAciklama.Name = "gorselAciklama";
            this.gorselAciklama.Size = new System.Drawing.Size(440, 52);
            this.gorselAciklama.TabIndex = 3;
            this.gorselAciklama.Text = "Aracını seç, tarihlerini belirle ve kiralamanı tek ekrandan yönet.";
            this.gorselAciklama.UseMnemonic = false;
            //
            // subeler
            //
            this.subeler.BackColor = System.Drawing.Color.FromArgb(10, 37, 64);
            this.subeler.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.subeler.ForeColor = System.Drawing.Color.White;
            this.subeler.Location = new System.Drawing.Point(48, 624);
            this.subeler.Name = "subeler";
            this.subeler.Size = new System.Drawing.Size(150, 36);
            this.subeler.TabIndex = 4;
            this.subeler.Text = "İstanbul · Ankara";
            this.subeler.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.subeler.UseMnemonic = false;
            //
            // sureEtiket
            //
            this.sureEtiket.BackColor = System.Drawing.Color.FromArgb(10, 37, 64);
            this.sureEtiket.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.sureEtiket.ForeColor = System.Drawing.Color.White;
            this.sureEtiket.Location = new System.Drawing.Point(208, 624);
            this.sureEtiket.Name = "sureEtiket";
            this.sureEtiket.Size = new System.Drawing.Size(160, 36);
            this.sureEtiket.TabIndex = 5;
            this.sureEtiket.Text = "1–60 gün kiralama";
            this.sureEtiket.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.sureEtiket.UseMnemonic = false;
            //
            // girisKarti
            //
            this.girisKarti.BackColor = System.Drawing.Color.White;
            this.girisKarti.Controls.Add(this.baslik);
            this.girisKarti.Controls.Add(this.aciklama);
            this.girisKarti.Controls.Add(this.epostaTextEtiket);
            this.girisKarti.Controls.Add(this.epostaKutu);
            this.girisKarti.Controls.Add(this.parolaTextEtiket);
            this.girisKarti.Controls.Add(this.parolaSifirlaButton);
            this.girisKarti.Controls.Add(this.parolaKutu);
            this.girisKarti.Controls.Add(this.parolaGoster);
            this.girisKarti.Controls.Add(this.girisButton);
            this.girisKarti.Controls.Add(this.kayitButton);
            this.girisKarti.Controls.Add(this.ayracCizgi);
            this.girisKarti.Controls.Add(this.demoEtiket);
            this.girisKarti.Controls.Add(this.uyeDemoButton);
            this.girisKarti.Controls.Add(this.adminDemoButton);
            this.girisKarti.Location = new System.Drawing.Point(620, 64);
            this.girisKarti.Name = "girisKarti";
            this.girisKarti.Size = new System.Drawing.Size(440, 572);
            this.girisKarti.TabIndex = 1;
            this.girisKarti.Yaricap = 20;
            //
            // baslik
            //
            this.baslik.BackColor = System.Drawing.Color.Transparent;
            this.baslik.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.baslik.ForeColor = System.Drawing.Color.FromArgb(10, 37, 64);
            this.baslik.Location = new System.Drawing.Point(36, 32);
            this.baslik.Name = "baslik";
            this.baslik.Size = new System.Drawing.Size(364, 46);
            this.baslik.TabIndex = 0;
            this.baslik.Text = "Hoş geldiniz";
            this.baslik.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.baslik.UseMnemonic = false;
            //
            // aciklama
            //
            this.aciklama.BackColor = System.Drawing.Color.Transparent;
            this.aciklama.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.aciklama.ForeColor = System.Drawing.Color.FromArgb(77, 93, 117);
            this.aciklama.Location = new System.Drawing.Point(40, 78);
            this.aciklama.Name = "aciklama";
            this.aciklama.Size = new System.Drawing.Size(360, 22);
            this.aciklama.TabIndex = 1;
            this.aciklama.Text = "Kiralama işlemlerinize devam etmek için giriş yapın.";
            this.aciklama.UseMnemonic = false;
            //
            // epostaTextEtiket
            //
            this.epostaTextEtiket.BackColor = System.Drawing.Color.Transparent;
            this.epostaTextEtiket.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.epostaTextEtiket.ForeColor = System.Drawing.Color.FromArgb(15, 27, 45);
            this.epostaTextEtiket.Location = new System.Drawing.Point(40, 120);
            this.epostaTextEtiket.Name = "epostaTextEtiket";
            this.epostaTextEtiket.Size = new System.Drawing.Size(200, 22);
            this.epostaTextEtiket.TabIndex = 2;
            this.epostaTextEtiket.Text = "E-posta adresi";
            this.epostaTextEtiket.UseMnemonic = false;
            //
            // epostaKutu
            //
            this.epostaKutu.BackColor = System.Drawing.Color.White;
            this.epostaKutu.Controls.Add(this.epostaText);
            this.epostaKutu.KenarRengi = System.Drawing.Color.FromArgb(196, 211, 234);
            this.epostaKutu.Location = new System.Drawing.Point(40, 144);
            this.epostaKutu.Name = "epostaKutu";
            this.epostaKutu.Size = new System.Drawing.Size(360, 46);
            this.epostaKutu.TabIndex = 3;
            this.epostaKutu.Yaricap = 10;
            //
            // epostaText
            //
            this.epostaText.AccessibleName = "E-posta adresi";
            this.epostaText.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.epostaText.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.epostaText.ForeColor = System.Drawing.Color.FromArgb(15, 27, 45);
            this.epostaText.Location = new System.Drawing.Point(14, 12);
            this.epostaText.MaxLength = 120;
            this.epostaText.Name = "epostaText";
            this.epostaText.Size = new System.Drawing.Size(332, 20);
            this.epostaText.TabIndex = 0;
            //
            // parolaTextEtiket
            //
            this.parolaTextEtiket.BackColor = System.Drawing.Color.Transparent;
            this.parolaTextEtiket.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.parolaTextEtiket.ForeColor = System.Drawing.Color.FromArgb(15, 27, 45);
            this.parolaTextEtiket.Location = new System.Drawing.Point(40, 204);
            this.parolaTextEtiket.Name = "parolaTextEtiket";
            this.parolaTextEtiket.Size = new System.Drawing.Size(160, 22);
            this.parolaTextEtiket.TabIndex = 4;
            this.parolaTextEtiket.Text = "Parola";
            this.parolaTextEtiket.UseMnemonic = false;
            //
            // parolaSifirlaButton
            //
            this.parolaSifirlaButton.BackColor = System.Drawing.Color.White;
            this.parolaSifirlaButton.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.parolaSifirlaButton.ForeColor = System.Drawing.Color.FromArgb(24, 89, 214);
            this.parolaSifirlaButton.Location = new System.Drawing.Point(236, 200);
            this.parolaSifirlaButton.Name = "parolaSifirlaButton";
            this.parolaSifirlaButton.Size = new System.Drawing.Size(168, 26);
            this.parolaSifirlaButton.TabIndex = 9;
            this.parolaSifirlaButton.Text = "Parolamı unuttum";
            this.parolaSifirlaButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.parolaSifirlaButton.UseMnemonic = false;
            this.parolaSifirlaButton.UseVisualStyleBackColor = false;
            this.parolaSifirlaButton.Click += new System.EventHandler(this.parolaSifirlaButton_Click);
            //
            // parolaKutu
            //
            this.parolaKutu.BackColor = System.Drawing.Color.White;
            this.parolaKutu.Controls.Add(this.parolaText);
            this.parolaKutu.KenarRengi = System.Drawing.Color.FromArgb(196, 211, 234);
            this.parolaKutu.Location = new System.Drawing.Point(40, 228);
            this.parolaKutu.Name = "parolaKutu";
            this.parolaKutu.Size = new System.Drawing.Size(360, 46);
            this.parolaKutu.TabIndex = 5;
            this.parolaKutu.Yaricap = 10;
            //
            // parolaText
            //
            this.parolaText.AccessibleName = "Parola";
            this.parolaText.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.parolaText.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.parolaText.ForeColor = System.Drawing.Color.FromArgb(15, 27, 45);
            this.parolaText.Location = new System.Drawing.Point(14, 12);
            this.parolaText.MaxLength = 120;
            this.parolaText.Name = "parolaText";
            this.parolaText.Size = new System.Drawing.Size(332, 20);
            this.parolaText.TabIndex = 0;
            this.parolaText.UseSystemPasswordChar = true;
            //
            // parolaGoster
            //
            this.parolaGoster.BackColor = System.Drawing.Color.Transparent;
            this.parolaGoster.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.parolaGoster.ForeColor = System.Drawing.Color.FromArgb(77, 93, 117);
            this.parolaGoster.Location = new System.Drawing.Point(40, 282);
            this.parolaGoster.Name = "parolaGoster";
            this.parolaGoster.Size = new System.Drawing.Size(200, 26);
            this.parolaGoster.TabIndex = 6;
            this.parolaGoster.Text = "Parolayı göster";
            this.parolaGoster.UseVisualStyleBackColor = false;
            this.parolaGoster.CheckedChanged += new System.EventHandler(this.parolaGoster_CheckedChanged);
            //
            // girisButton
            //
            this.girisButton.BackColor = System.Drawing.Color.FromArgb(24, 89, 214);
            this.girisButton.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.girisButton.ForeColor = System.Drawing.Color.White;
            this.girisButton.Location = new System.Drawing.Point(40, 320);
            this.girisButton.Name = "girisButton";
            this.girisButton.Ikon = arackiralamaotomasyonu.IkonTuru.Giris;
            this.girisButton.Size = new System.Drawing.Size(360, 50);
            this.girisButton.TabIndex = 7;
            this.girisButton.Text = "Giriş yap";
            this.girisButton.UseMnemonic = false;
            this.girisButton.UseVisualStyleBackColor = false;
            this.girisButton.Click += new System.EventHandler(this.girisButton_Click);
            //
            // kayitButton
            //
            this.kayitButton.BackColor = System.Drawing.Color.White;
            this.kayitButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(196, 211, 234);
            this.kayitButton.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.kayitButton.ForeColor = System.Drawing.Color.FromArgb(10, 37, 64);
            this.kayitButton.Location = new System.Drawing.Point(40, 380);
            this.kayitButton.Name = "kayitButton";
            this.kayitButton.Ikon = arackiralamaotomasyonu.IkonTuru.KisiEkle;
            this.kayitButton.Size = new System.Drawing.Size(360, 50);
            this.kayitButton.TabIndex = 8;
            this.kayitButton.Text = "Yeni hesap oluştur";
            this.kayitButton.UseMnemonic = false;
            this.kayitButton.UseVisualStyleBackColor = false;
            this.kayitButton.Click += new System.EventHandler(this.kayitButton_Click);
            //
            // ayracCizgi
            //
            this.ayracCizgi.BackColor = System.Drawing.Color.FromArgb(227, 235, 247);
            this.ayracCizgi.Location = new System.Drawing.Point(40, 452);
            this.ayracCizgi.Name = "ayracCizgi";
            this.ayracCizgi.Size = new System.Drawing.Size(360, 1);
            this.ayracCizgi.TabIndex = 10;
            //
            // demoEtiket
            //
            this.demoEtiket.BackColor = System.Drawing.Color.Transparent;
            this.demoEtiket.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.demoEtiket.ForeColor = System.Drawing.Color.FromArgb(77, 93, 117);
            this.demoEtiket.Location = new System.Drawing.Point(40, 466);
            this.demoEtiket.Name = "demoEtiket";
            this.demoEtiket.Size = new System.Drawing.Size(360, 22);
            this.demoEtiket.TabIndex = 11;
            this.demoEtiket.Text = "ÖRNEK HESAPLARLA DENE";
            this.demoEtiket.UseMnemonic = false;
            //
            // uyeDemoButton
            //
            this.uyeDemoButton.BackColor = System.Drawing.Color.FromArgb(238, 244, 253);
            this.uyeDemoButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.uyeDemoButton.ForeColor = System.Drawing.Color.FromArgb(15, 68, 168);
            this.uyeDemoButton.Location = new System.Drawing.Point(40, 494);
            this.uyeDemoButton.Name = "uyeDemoButton";
            this.uyeDemoButton.Ikon = arackiralamaotomasyonu.IkonTuru.Kisi;
            this.uyeDemoButton.Size = new System.Drawing.Size(174, 46);
            this.uyeDemoButton.TabIndex = 12;
            this.uyeDemoButton.Text = "Üye demosu";
            this.uyeDemoButton.UseMnemonic = false;
            this.uyeDemoButton.UseVisualStyleBackColor = false;
            this.uyeDemoButton.Click += new System.EventHandler(this.uyeDemoButton_Click);
            //
            // adminDemoButton
            //
            this.adminDemoButton.BackColor = System.Drawing.Color.FromArgb(238, 244, 253);
            this.adminDemoButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.adminDemoButton.ForeColor = System.Drawing.Color.FromArgb(15, 68, 168);
            this.adminDemoButton.Location = new System.Drawing.Point(226, 494);
            this.adminDemoButton.Name = "adminDemoButton";
            this.adminDemoButton.Ikon = arackiralamaotomasyonu.IkonTuru.Pano;
            this.adminDemoButton.Size = new System.Drawing.Size(174, 46);
            this.adminDemoButton.TabIndex = 13;
            this.adminDemoButton.Text = "Yönetici demosu";
            this.adminDemoButton.UseMnemonic = false;
            this.adminDemoButton.UseVisualStyleBackColor = false;
            this.adminDemoButton.Click += new System.EventHandler(this.adminDemoButton_Click);
            //
            // Form1
            //
            this.AcceptButton = this.girisButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.AutoScrollMinSize = new System.Drawing.Size(1120, 700);
            this.BackColor = System.Drawing.Color.FromArgb(244, 247, 252);
            this.ClientSize = new System.Drawing.Size(1120, 700);
            this.Controls.Add(this.gorselPanel);
            this.Controls.Add(this.girisKarti);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "DriveFlow";
            this.gorselPanel.ResumeLayout(false);
            this.epostaKutu.ResumeLayout(false);
            this.epostaKutu.PerformLayout();
            this.parolaKutu.ResumeLayout(false);
            this.parolaKutu.PerformLayout();
            this.girisKarti.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private KapakPanel gorselPanel;
        private PictureBox markaSimgesi;
        private Label gorselBaslik;
        private Label gorselAciklama;
        private Label subeler;
        private Label sureEtiket;
        private YuvarlakPanel girisKarti;
        private Label baslik;
        private Label aciklama;
        private Label epostaTextEtiket;
        private YuvarlakPanel epostaKutu;
        private TextBox epostaText;
        private Label parolaTextEtiket;
        private YuvarlakDugme parolaSifirlaButton;
        private YuvarlakPanel parolaKutu;
        private TextBox parolaText;
        private TemaOnayKutusu parolaGoster;
        private YuvarlakDugme girisButton;
        private YuvarlakDugme kayitButton;
        private Label ayracCizgi;
        private Label demoEtiket;
        private YuvarlakDugme uyeDemoButton;
        private YuvarlakDugme adminDemoButton;
    }
}
