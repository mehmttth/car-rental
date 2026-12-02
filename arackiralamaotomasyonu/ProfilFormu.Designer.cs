using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace arackiralamaotomasyonu
{
    partial class ProfilFormu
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
            this.profilPanel = new YuvarlakPanel();
            this.adDeger = new Label();
            this.epostaEtiket = new Label();
            this.epostaDeger = new Label();
            this.telefonEtiket = new Label();
            this.telefonDeger = new Label();
            this.dogumEtiket = new Label();
            this.dogumDeger = new Label();
            this.ehliyetEtiket = new Label();
            this.ehliyetDeger = new Label();
            this.geriButton = new YuvarlakDugme();
            this.profilResmi = new arackiralamaotomasyonu.ProfilResmi();
            this.kameraButton = new arackiralamaotomasyonu.YuvarlakDugme();
            this.kaldirButton = new arackiralamaotomasyonu.YuvarlakDugme();
            this.profilPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // baslik
            // 
            this.baslik.Location = new Point(25, 14);
            this.baslik.Name = "baslik";
            this.baslik.Size = new Size(450, 44);
            this.baslik.Text = "Profilim";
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
            this.aciklama.Location = new Point(27, 61);
            this.aciklama.Name = "aciklama";
            this.aciklama.Size = new Size(450, 24);
            this.aciklama.Text = "Üyelik ve sürücü bilgileriniz.";
            this.aciklama.AutoEllipsis = true;
            this.aciklama.BackColor = Color.Transparent;
            this.aciklama.ForeColor = Color.FromArgb(77, 93, 117);
            this.aciklama.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            this.aciklama.UseMnemonic = false;
            this.aciklama.TextAlign = ContentAlignment.MiddleLeft;
            this.aciklama.TabIndex = 1;
            // 
            // profilPanel
            // 
            this.profilPanel.Location = new Point(26, 106);
            this.profilPanel.Name = "profilPanel";
            this.profilPanel.Size = new Size(728, 200);
            this.profilPanel.BackColor = Color.White;
            this.profilPanel.TabIndex = 2;
            // 
            // adDeger
            // 
            this.adDeger.Location = new Point(176, 20);
            this.adDeger.Name = "adDeger";
            this.adDeger.Size = new Size(528, 39);
            this.adDeger.Text = "Ad ve soyad";
            this.adDeger.AutoEllipsis = true;
            this.adDeger.BackColor = Color.Transparent;
            this.adDeger.ForeColor = Color.FromArgb(15, 27, 45);
            this.adDeger.Font = new Font("Segoe UI", 17F, FontStyle.Bold, GraphicsUnit.Point);
            this.adDeger.UseMnemonic = false;
            this.adDeger.TextAlign = ContentAlignment.MiddleLeft;
            this.adDeger.TabIndex = 0;
            // 
            // epostaEtiket
            // 
            this.epostaEtiket.Location = new Point(176, 76);
            this.epostaEtiket.Name = "epostaEtiket";
            this.epostaEtiket.Size = new Size(290, 20);
            this.epostaEtiket.Text = "E-posta adresi";
            this.epostaEtiket.AutoEllipsis = true;
            this.epostaEtiket.BackColor = Color.Transparent;
            this.epostaEtiket.ForeColor = Color.FromArgb(77, 93, 117);
            this.epostaEtiket.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            this.epostaEtiket.UseMnemonic = false;
            this.epostaEtiket.TextAlign = ContentAlignment.MiddleLeft;
            this.epostaEtiket.TabIndex = 1;
            // 
            // epostaDeger
            // 
            this.epostaDeger.Location = new Point(176, 96);
            this.epostaDeger.Name = "epostaDeger";
            this.epostaDeger.Size = new Size(290, 25);
            this.epostaDeger.Text = "—";
            this.epostaDeger.AutoEllipsis = true;
            this.epostaDeger.BackColor = Color.Transparent;
            this.epostaDeger.ForeColor = Color.FromArgb(15, 27, 45);
            this.epostaDeger.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            this.epostaDeger.UseMnemonic = false;
            this.epostaDeger.TextAlign = ContentAlignment.MiddleLeft;
            this.epostaDeger.TabIndex = 2;
            // 
            // telefonEtiket
            // 
            this.telefonEtiket.Location = new Point(176, 134);
            this.telefonEtiket.Name = "telefonEtiket";
            this.telefonEtiket.Size = new Size(290, 20);
            this.telefonEtiket.Text = "Telefon";
            this.telefonEtiket.AutoEllipsis = true;
            this.telefonEtiket.BackColor = Color.Transparent;
            this.telefonEtiket.ForeColor = Color.FromArgb(77, 93, 117);
            this.telefonEtiket.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            this.telefonEtiket.UseMnemonic = false;
            this.telefonEtiket.TextAlign = ContentAlignment.MiddleLeft;
            this.telefonEtiket.TabIndex = 3;
            // 
            // telefonDeger
            // 
            this.telefonDeger.Location = new Point(176, 154);
            this.telefonDeger.Name = "telefonDeger";
            this.telefonDeger.Size = new Size(290, 25);
            this.telefonDeger.Text = "—";
            this.telefonDeger.AutoEllipsis = true;
            this.telefonDeger.BackColor = Color.Transparent;
            this.telefonDeger.ForeColor = Color.FromArgb(15, 27, 45);
            this.telefonDeger.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            this.telefonDeger.UseMnemonic = false;
            this.telefonDeger.TextAlign = ContentAlignment.MiddleLeft;
            this.telefonDeger.TabIndex = 4;
            // 
            // dogumEtiket
            // 
            this.dogumEtiket.Location = new Point(480, 76);
            this.dogumEtiket.Name = "dogumEtiket";
            this.dogumEtiket.Size = new Size(224, 20);
            this.dogumEtiket.Text = "Doğum tarihi";
            this.dogumEtiket.AutoEllipsis = true;
            this.dogumEtiket.BackColor = Color.Transparent;
            this.dogumEtiket.ForeColor = Color.FromArgb(77, 93, 117);
            this.dogumEtiket.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            this.dogumEtiket.UseMnemonic = false;
            this.dogumEtiket.TextAlign = ContentAlignment.MiddleLeft;
            this.dogumEtiket.TabIndex = 5;
            // 
            // dogumDeger
            // 
            this.dogumDeger.Location = new Point(480, 96);
            this.dogumDeger.Name = "dogumDeger";
            this.dogumDeger.Size = new Size(224, 25);
            this.dogumDeger.Text = "—";
            this.dogumDeger.AutoEllipsis = true;
            this.dogumDeger.BackColor = Color.Transparent;
            this.dogumDeger.ForeColor = Color.FromArgb(15, 27, 45);
            this.dogumDeger.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            this.dogumDeger.UseMnemonic = false;
            this.dogumDeger.TextAlign = ContentAlignment.MiddleLeft;
            this.dogumDeger.TabIndex = 6;
            // 
            // ehliyetEtiket
            // 
            this.ehliyetEtiket.Location = new Point(480, 134);
            this.ehliyetEtiket.Name = "ehliyetEtiket";
            this.ehliyetEtiket.Size = new Size(224, 20);
            this.ehliyetEtiket.Text = "Ehliyet alış tarihi";
            this.ehliyetEtiket.AutoEllipsis = true;
            this.ehliyetEtiket.BackColor = Color.Transparent;
            this.ehliyetEtiket.ForeColor = Color.FromArgb(77, 93, 117);
            this.ehliyetEtiket.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            this.ehliyetEtiket.UseMnemonic = false;
            this.ehliyetEtiket.TextAlign = ContentAlignment.MiddleLeft;
            this.ehliyetEtiket.TabIndex = 7;
            // 
            // ehliyetDeger
            // 
            this.ehliyetDeger.Location = new Point(480, 154);
            this.ehliyetDeger.Name = "ehliyetDeger";
            this.ehliyetDeger.Size = new Size(224, 25);
            this.ehliyetDeger.Text = "—";
            this.ehliyetDeger.AutoEllipsis = true;
            this.ehliyetDeger.BackColor = Color.Transparent;
            this.ehliyetDeger.ForeColor = Color.FromArgb(15, 27, 45);
            this.ehliyetDeger.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            this.ehliyetDeger.UseMnemonic = false;
            this.ehliyetDeger.TextAlign = ContentAlignment.MiddleLeft;
            this.ehliyetDeger.TabIndex = 8;
            // 
            // geriButton
            // 
            this.geriButton.Location = new Point(623, 325);
            this.geriButton.Name = "geriButton";
            this.geriButton.Ikon = arackiralamaotomasyonu.IkonTuru.Iptal;
            this.geriButton.Size = new Size(131, 40);
            this.geriButton.Text = "Kapat";
            this.geriButton.FlatStyle = FlatStyle.Flat;
            this.geriButton.FlatAppearance.BorderColor = Color.FromArgb(220, 229, 242);
            this.geriButton.BackColor = Color.White;
            this.geriButton.ForeColor = Color.FromArgb(15, 27, 45);
            this.geriButton.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
            this.geriButton.Cursor = Cursors.Hand;
            this.geriButton.UseMnemonic = false;
            this.geriButton.UseVisualStyleBackColor = false;
            this.geriButton.TabIndex = 3;
            //
            // profilResmi
            //
            this.profilResmi.BasHarfler = "DK";
            this.profilResmi.Location = new Point(24, 24);
            this.profilResmi.Name = "profilResmi";
            this.profilResmi.Size = new Size(120, 120);
            this.profilResmi.TabIndex = 9;
            //
            // kameraButton
            //
            this.kameraButton.AccessibleName = "Profil fotoğrafını değiştir";
            this.kameraButton.BackColor = Color.FromArgb(24, 89, 214);
            this.kameraButton.Font = new Font("Segoe UI", 9F);
            this.kameraButton.ForeColor = Color.White;
            this.kameraButton.Ikon = arackiralamaotomasyonu.IkonTuru.Fotograf;
            this.kameraButton.Location = new Point(108, 108);
            this.kameraButton.Name = "kameraButton";
            this.kameraButton.SadeceIkon = true;
            this.kameraButton.Size = new Size(38, 38);
            this.kameraButton.TabIndex = 10;
            this.kameraButton.Text = "Fotoğraf değiştir";
            this.kameraButton.UseVisualStyleBackColor = false;
            this.kameraButton.Yaricap = 19;
            this.kameraButton.DaireKesimi = true;
            this.kameraButton.Click += new EventHandler(this.kameraButton_Click);
            //
            // kaldirButton
            //
            this.kaldirButton.BackColor = Color.White;
            this.kaldirButton.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.kaldirButton.ForeColor = Color.FromArgb(77, 93, 117);
            this.kaldirButton.Ikon = arackiralamaotomasyonu.IkonTuru.Sil;
            this.kaldirButton.Location = new Point(14, 154);
            this.kaldirButton.Name = "kaldirButton";
            this.kaldirButton.Size = new Size(140, 30);
            this.kaldirButton.TabIndex = 11;
            this.kaldirButton.Text = "Fotoğrafı kaldır";
            this.kaldirButton.UseMnemonic = false;
            this.kaldirButton.UseVisualStyleBackColor = false;
            this.kaldirButton.Click += new EventHandler(this.kaldirButton_Click);
            this.Controls.Add(this.baslik);
            this.Controls.Add(this.aciklama);
            this.Controls.Add(this.profilPanel);
            this.profilPanel.Controls.Add(this.kameraButton);
            this.profilPanel.Controls.Add(this.profilResmi);
            this.profilPanel.Controls.Add(this.kaldirButton);
            this.profilPanel.Controls.Add(this.adDeger);
            this.profilPanel.Controls.Add(this.epostaEtiket);
            this.profilPanel.Controls.Add(this.epostaDeger);
            this.profilPanel.Controls.Add(this.telefonEtiket);
            this.profilPanel.Controls.Add(this.telefonDeger);
            this.profilPanel.Controls.Add(this.dogumEtiket);
            this.profilPanel.Controls.Add(this.dogumDeger);
            this.profilPanel.Controls.Add(this.ehliyetEtiket);
            this.profilPanel.Controls.Add(this.ehliyetDeger);
            this.Controls.Add(this.geriButton);
            // 
            // ProfilFormu
            // 
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.AutoScrollMinSize = new Size(780, 394);
            this.BackColor = Color.FromArgb(244, 247, 252);
            this.ClientSize = new Size(780, 394);
            this.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ProfilFormu";
            this.ShowInTaskbar = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "DriveFlow | Profilim";
            this.CancelButton = this.geriButton;
            this.geriButton.Click += new EventHandler(this.geriButton_Click);
            this.profilPanel.ResumeLayout(false);
            this.profilPanel.PerformLayout();
            this.duzenleButton = new YuvarlakDugme();
            this.duzenleButton.Location = new Point(26, 325);
            this.duzenleButton.Size = new Size(157, 40);
            this.duzenleButton.Name = "duzenleButton";
            this.duzenleButton.Ikon = arackiralamaotomasyonu.IkonTuru.Duzenle;
            this.duzenleButton.Text = "Telefonu düzenle";
            this.duzenleButton.FlatStyle = FlatStyle.Flat;
            this.duzenleButton.BackColor = Color.FromArgb(24, 89, 214);
            this.duzenleButton.ForeColor = Color.White;
            this.duzenleButton.FlatAppearance.BorderColor = Color.FromArgb(220, 229, 242);
            this.duzenleButton.UseVisualStyleBackColor = false;
            this.duzenleButton.Cursor = Cursors.Hand;
            this.Controls.Add(this.duzenleButton);
            this.duzenleButton.Click += new System.EventHandler(this.duzenleButton_Click);
            this.parolaButton = new YuvarlakDugme();
            this.parolaButton.Location = new Point(194, 325);
            this.parolaButton.Size = new Size(154, 40);
            this.parolaButton.Name = "parolaButton";
            this.parolaButton.Ikon = arackiralamaotomasyonu.IkonTuru.Anahtar;
            this.parolaButton.Text = "Parola değiştir";
            this.parolaButton.FlatStyle = FlatStyle.Flat;
            this.parolaButton.BackColor = Color.White;
            this.parolaButton.ForeColor = Color.FromArgb(15, 27, 45);
            this.parolaButton.FlatAppearance.BorderColor = Color.FromArgb(220, 229, 242);
            this.parolaButton.UseVisualStyleBackColor = false;
            this.parolaButton.Cursor = Cursors.Hand;
            this.Controls.Add(this.parolaButton);
            this.parolaButton.Click += new System.EventHandler(this.parolaButton_Click);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private Label baslik;
        private Label aciklama;
        private YuvarlakPanel profilPanel;
        private Label adDeger;
        private Label epostaEtiket;
        private Label epostaDeger;
        private Label telefonEtiket;
        private Label telefonDeger;
        private Label dogumEtiket;
        private Label dogumDeger;
        private Label ehliyetEtiket;
        private Label ehliyetDeger;
        private YuvarlakDugme geriButton;
        private YuvarlakDugme duzenleButton;
        private YuvarlakDugme parolaButton;
        private ProfilResmi profilResmi;
        private YuvarlakDugme kameraButton;
        private YuvarlakDugme kaldirButton;
    }
}
