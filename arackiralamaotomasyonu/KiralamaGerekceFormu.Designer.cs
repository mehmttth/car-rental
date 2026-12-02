using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace arackiralamaotomasyonu
{
    partial class KiralamaGerekceFormu
    {
        private void InitializeComponent()
        {
            this.baslik = new Label();
            this.aciklama = new Label();
            this.gerekceEtiket = new Label();
            this.gerekce = new TextBox();
            this.geriButton = new YuvarlakDugme();
            this.kaydetButton = new YuvarlakDugme();
            this.SuspendLayout();
            this.baslik.Location = new Point(24, 16);
            this.baslik.Size = new Size(572, 43);
            this.baslik.Name = "baslik";
            this.baslik.Text = "İşlem gerekçesi";
            this.baslik.ForeColor = Color.FromArgb(15, 27, 45);
            this.baslik.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            this.baslik.TextAlign = ContentAlignment.MiddleLeft;
            this.aciklama.Location = new Point(24, 61);
            this.aciklama.Size = new Size(572, 33);
            this.aciklama.Name = "aciklama";
            this.aciklama.Text = "Gerekçe kiralamanın işlem geçmişine kaydedilir.";
            this.aciklama.ForeColor = Color.FromArgb(77, 93, 117);
            this.aciklama.Font = new Font("Segoe UI", 9F);
            this.aciklama.TextAlign = ContentAlignment.MiddleLeft;
            this.gerekceEtiket.Location = new Point(24, 118);
            this.gerekceEtiket.Size = new Size(572, 23);
            this.gerekceEtiket.Name = "gerekceEtiket";
            this.gerekceEtiket.Text = "Gerekçe";
            this.gerekceEtiket.ForeColor = Color.FromArgb(15, 27, 45);
            this.gerekceEtiket.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.gerekceEtiket.TextAlign = ContentAlignment.MiddleLeft;
            this.gerekce.Location = new Point(24, 144);
            this.gerekce.Size = new Size(572, 90);
            this.gerekce.Name = "gerekce";
            this.gerekce.AccessibleName = "Gerekçe";
            this.gerekce.Multiline = true;
            this.gerekce.MaxLength = 500;
            this.gerekce.ScrollBars = ScrollBars.Vertical;
            this.geriButton.Location = new Point(24, 261);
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
            this.kaydetButton.Location = new Point(414, 261);
            this.kaydetButton.Size = new Size(182, 38);
            this.kaydetButton.Name = "kaydetButton";
            this.kaydetButton.Ikon = arackiralamaotomasyonu.IkonTuru.Tamam;
            this.kaydetButton.Text = "İşlemi tamamla";
            this.kaydetButton.FlatStyle = FlatStyle.Flat;
            this.kaydetButton.BackColor = Color.FromArgb(24, 89, 214);
            this.kaydetButton.ForeColor = Color.White;
            this.kaydetButton.FlatAppearance.BorderColor = Color.FromArgb(220, 229, 242);
            this.kaydetButton.UseVisualStyleBackColor = false;
            this.kaydetButton.Cursor = Cursors.Hand;
            this.Controls.Add(this.baslik);
            this.Controls.Add(this.aciklama);
            this.Controls.Add(this.gerekceEtiket);
            this.Controls.Add(this.gerekce);
            this.Controls.Add(this.geriButton);
            this.Controls.Add(this.kaydetButton);
            this.Name = "KiralamaGerekceFormu";
            this.Text = "DriveFlow | İşlem Gerekçesi";
            this.ClientSize = new Size(620, 331);
            this.BackColor = Color.FromArgb(244, 247, 252);
            this.Font = new Font("Segoe UI", 10F);
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.AutoScrollMinSize = new Size(620, 331);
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
        private Label gerekceEtiket;
        private TextBox gerekce;
        private YuvarlakDugme geriButton;
        private YuvarlakDugme kaydetButton;
    }
}
