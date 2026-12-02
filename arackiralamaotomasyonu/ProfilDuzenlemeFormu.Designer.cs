using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace arackiralamaotomasyonu
{
    partial class ProfilDuzenlemeFormu
    {
        private void InitializeComponent()
        {
            this.baslik = new Label();
            this.aciklama = new Label();
            this.telefonEtiket = new Label();
            this.telefon = new TextBox();
            this.geriButton = new YuvarlakDugme();
            this.kaydetButton = new YuvarlakDugme();
            this.SuspendLayout();
            this.baslik.Location = new Point(24, 16);
            this.baslik.Size = new Size(572, 43);
            this.baslik.Name = "baslik";
            this.baslik.Text = "Profil bilgilerini düzenle";
            this.baslik.ForeColor = Color.FromArgb(15, 27, 45);
            this.baslik.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            this.baslik.TextAlign = ContentAlignment.MiddleLeft;
            this.aciklama.Location = new Point(24, 61);
            this.aciklama.Size = new Size(572, 33);
            this.aciklama.Name = "aciklama";
            this.aciklama.Text = "Telefon numaranızı güncelleyin.";
            this.aciklama.ForeColor = Color.FromArgb(77, 93, 117);
            this.aciklama.Font = new Font("Segoe UI", 9F);
            this.aciklama.TextAlign = ContentAlignment.MiddleLeft;
            this.telefonEtiket.Location = new Point(24, 119);
            this.telefonEtiket.Size = new Size(572, 23);
            this.telefonEtiket.Name = "telefonEtiket";
            this.telefonEtiket.Text = "Telefon";
            this.telefonEtiket.ForeColor = Color.FromArgb(15, 27, 45);
            this.telefonEtiket.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.telefonEtiket.TextAlign = ContentAlignment.MiddleLeft;
            this.telefon.Location = new Point(24, 145);
            this.telefon.Size = new Size(572, 29);
            this.telefon.Name = "telefon";
            this.telefon.AccessibleName = "Telefon";
            this.telefon.MaxLength = 22;
            this.geriButton.Location = new Point(24, 202);
            this.geriButton.Size = new Size(130, 38);
            this.geriButton.Name = "geriButton";
            this.geriButton.Ikon = arackiralamaotomasyonu.IkonTuru.Geri;
            this.geriButton.Text = "Geri dön";
            this.geriButton.FlatStyle = FlatStyle.Flat;
            this.geriButton.BackColor = Color.White;
            this.geriButton.ForeColor = Color.FromArgb(15, 27, 45);
            this.geriButton.FlatAppearance.BorderColor = Color.FromArgb(220, 229, 242);
            this.geriButton.UseVisualStyleBackColor = false;
            this.geriButton.Cursor = Cursors.Hand;
            this.kaydetButton.Location = new Point(414, 202);
            this.kaydetButton.Size = new Size(182, 38);
            this.kaydetButton.Name = "kaydetButton";
            this.kaydetButton.Ikon = arackiralamaotomasyonu.IkonTuru.Kaydet;
            this.kaydetButton.Text = "Bilgiyi kaydet";
            this.kaydetButton.FlatStyle = FlatStyle.Flat;
            this.kaydetButton.BackColor = Color.FromArgb(24, 89, 214);
            this.kaydetButton.ForeColor = Color.White;
            this.kaydetButton.FlatAppearance.BorderColor = Color.FromArgb(220, 229, 242);
            this.kaydetButton.UseVisualStyleBackColor = false;
            this.kaydetButton.Cursor = Cursors.Hand;
            this.Controls.Add(this.baslik);
            this.Controls.Add(this.aciklama);
            this.Controls.Add(this.telefonEtiket);
            this.Controls.Add(this.telefon);
            this.Controls.Add(this.geriButton);
            this.Controls.Add(this.kaydetButton);
            this.Name = "ProfilDuzenlemeFormu";
            this.Text = "DriveFlow | Profil Bilgileri";
            this.ClientSize = new Size(620, 270);
            this.BackColor = Color.FromArgb(244, 247, 252);
            this.Font = new Font("Segoe UI", 10F);
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.AutoScrollMinSize = new Size(620, 270);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.ShowInTaskbar = false;
            this.AcceptButton = this.kaydetButton;
            this.CancelButton = this.geriButton;
            this.geriButton.Click += new EventHandler(this.geriButton_Click);
            this.kaydetButton.Click += new EventHandler(this.kaydetButton_Click);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private Label baslik;
        private Label aciklama;
        private Label telefonEtiket;
        private TextBox telefon;
        private YuvarlakDugme geriButton;
        private YuvarlakDugme kaydetButton;
    }
}
