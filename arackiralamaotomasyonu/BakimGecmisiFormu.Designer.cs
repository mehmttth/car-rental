using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace arackiralamaotomasyonu
{
    partial class BakimGecmisiFormu
    {
        private void InitializeComponent()
        {
            this.baslik = new Label();
            this.aciklama = new Label();
            this.gecmis = new DataGridView();
            this.zamanSutun = new DataGridViewTextBoxColumn();
            this.gorevliSutun = new DataGridViewTextBoxColumn();
            this.islemSutun = new DataGridViewTextBoxColumn();
            this.notSutun = new DataGridViewTextBoxColumn();
            this.geriButton = new YuvarlakDugme();
            ((ISupportInitialize)this.gecmis).BeginInit();
            this.SuspendLayout();
            this.baslik.Location = new Point(24, 16);
            this.baslik.Size = new Size(992, 43);
            this.baslik.Name = "baslik";
            this.baslik.Text = "Bakım geçmişi";
            this.baslik.ForeColor = Color.FromArgb(15, 27, 45);
            this.baslik.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            this.baslik.TextAlign = ContentAlignment.MiddleLeft;
            this.aciklama.Location = new Point(24, 61);
            this.aciklama.Size = new Size(992, 33);
            this.aciklama.Name = "aciklama";
            this.aciklama.Text = "Araç için kaydedilen durum değişiklikleri ve bakım notları.";
            this.aciklama.ForeColor = Color.FromArgb(77, 93, 117);
            this.aciklama.Font = new Font("Segoe UI", 9F);
            this.aciklama.TextAlign = ContentAlignment.MiddleLeft;
            this.gecmis.Location = new Point(24, 104);
            this.gecmis.Size = new Size(992, 406);
            this.gecmis.Name = "gecmis";
            this.gecmis.BackgroundColor = Color.White;
            this.gecmis.BorderStyle = BorderStyle.None;
            this.gecmis.ReadOnly = true;
            this.gecmis.RowHeadersVisible = false;
            this.gecmis.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.gecmis.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.gecmis.AllowUserToAddRows = false;
            this.gecmis.AllowUserToDeleteRows = false;
            this.gecmis.MultiSelect = false;
            this.zamanSutun.Name = "zamanSutun";
            this.zamanSutun.HeaderText = "Tarih";
            this.zamanSutun.FillWeight = 80F;
            this.zamanSutun.ReadOnly = true;
            this.gorevliSutun.Name = "gorevliSutun";
            this.gorevliSutun.HeaderText = "Görevli";
            this.gorevliSutun.FillWeight = 85F;
            this.gorevliSutun.ReadOnly = true;
            this.islemSutun.Name = "islemSutun";
            this.islemSutun.HeaderText = "Durum";
            this.islemSutun.FillWeight = 82F;
            this.islemSutun.ReadOnly = true;
            this.notSutun.Name = "notSutun";
            this.notSutun.HeaderText = "Gerekçe / bakım notu";
            this.notSutun.FillWeight = 165F;
            this.notSutun.ReadOnly = true;
            this.geriButton.Location = new Point(24, 537);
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
            this.Controls.Add(this.baslik);
            this.Controls.Add(this.aciklama);
            this.Controls.Add(this.gecmis);
            this.Controls.Add(this.geriButton);
            this.Name = "BakimGecmisiFormu";
            this.Text = "DriveFlow | Bakım Geçmişi";
            this.ClientSize = new Size(1040, 603);
            this.BackColor = Color.FromArgb(244, 247, 252);
            this.Font = new Font("Segoe UI", 10F);
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.AutoScrollMinSize = new Size(1040, 603);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.ShowInTaskbar = false;
            this.CancelButton = this.geriButton;
            this.gecmis.Columns.AddRange(new DataGridViewColumn[] { this.zamanSutun, this.gorevliSutun, this.islemSutun, this.notSutun });
            this.geriButton.Click += new EventHandler(this.geriButton_Click);
            ((ISupportInitialize)this.gecmis).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private Label baslik;
        private Label aciklama;
        private DataGridView gecmis;
        private DataGridViewTextBoxColumn zamanSutun;
        private DataGridViewTextBoxColumn gorevliSutun;
        private DataGridViewTextBoxColumn islemSutun;
        private DataGridViewTextBoxColumn notSutun;
        private YuvarlakDugme geriButton;
    }
}
