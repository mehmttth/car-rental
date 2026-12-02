using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace arackiralamaotomasyonu
{
    partial class UyeYonetimiFormu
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
            this.adSutun = new DataGridViewTextBoxColumn();
            this.epostaSutun = new DataGridViewTextBoxColumn();
            this.telefonSutun = new DataGridViewTextBoxColumn();
            this.ehliyetSutun = new DataGridViewTextBoxColumn();
            this.durumSutun = new DataGridViewTextBoxColumn();
            this.uyeGrid = new DataGridView();
            this.durumButton = new YuvarlakDugme();
            DataGridViewCellStyle columnHeaderStyle = new DataGridViewCellStyle();
            columnHeaderStyle.BackColor = Color.FromArgb(10, 37, 64);
            columnHeaderStyle.ForeColor = Color.White;
            columnHeaderStyle.SelectionBackColor = Color.FromArgb(10, 37, 64);
            columnHeaderStyle.SelectionForeColor = Color.White;
            columnHeaderStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
            columnHeaderStyle.Padding = new Padding(6, 0, 3, 0);
            DataGridViewCellStyle rowStyle = new DataGridViewCellStyle();
            rowStyle.BackColor = Color.White;
            rowStyle.ForeColor = Color.FromArgb(15, 27, 45);
            rowStyle.SelectionBackColor = Color.FromArgb(220, 233, 253);
            rowStyle.SelectionForeColor = Color.FromArgb(15, 27, 45);
            rowStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            rowStyle.Padding = new Padding(6, 0, 3, 0);
            ((ISupportInitialize)(this.uyeGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // baslik
            // 
            this.baslik.Location = new Point(26, 22);
            this.baslik.Name = "baslik";
            this.baslik.Size = new Size(825, 44);
            this.baslik.Text = "Üye yönetimi";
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
            this.aciklama.Location = new Point(28, 69);
            this.aciklama.Name = "aciklama";
            this.aciklama.Size = new Size(825, 24);
            this.aciklama.Text = "Üye bilgilerini inceleyin ve hesapların giriş durumunu yönetin.";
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
            this.geriButton.Location = new Point(966, 27);
            this.geriButton.Name = "geriButton";
            this.geriButton.Ikon = arackiralamaotomasyonu.IkonTuru.Geri;
            this.geriButton.Size = new Size(126, 36);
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
            // adSutun
            // 
            this.adSutun.Name = "adSutun";
            this.adSutun.HeaderText = "Ad ve soyad";
            this.adSutun.FillWeight = 115F;
            this.adSutun.MinimumWidth = 58;
            this.adSutun.ReadOnly = true;
            this.adSutun.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // epostaSutun
            // 
            this.epostaSutun.Name = "epostaSutun";
            this.epostaSutun.HeaderText = "E-posta";
            this.epostaSutun.FillWeight = 165F;
            this.epostaSutun.MinimumWidth = 58;
            this.epostaSutun.ReadOnly = true;
            this.epostaSutun.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // telefonSutun
            // 
            this.telefonSutun.Name = "telefonSutun";
            this.telefonSutun.HeaderText = "Telefon";
            this.telefonSutun.FillWeight = 105F;
            this.telefonSutun.MinimumWidth = 58;
            this.telefonSutun.ReadOnly = true;
            this.telefonSutun.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // ehliyetSutun
            // 
            this.ehliyetSutun.Name = "ehliyetSutun";
            this.ehliyetSutun.HeaderText = "Ehliyet tarihi";
            this.ehliyetSutun.FillWeight = 86F;
            this.ehliyetSutun.MinimumWidth = 58;
            this.ehliyetSutun.ReadOnly = true;
            this.ehliyetSutun.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // durumSutun
            // 
            this.durumSutun.Name = "durumSutun";
            this.durumSutun.HeaderText = "Durum";
            this.durumSutun.FillWeight = 83F;
            this.durumSutun.MinimumWidth = 58;
            this.durumSutun.ReadOnly = true;
            this.durumSutun.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // uyeGrid
            // 
            this.uyeGrid.Location = new Point(27, 144);
            this.uyeGrid.Name = "uyeGrid";
            this.uyeGrid.Size = new Size(1066, 348);
            this.uyeGrid.AllowUserToAddRows = false;
            this.uyeGrid.AllowUserToDeleteRows = false;
            this.uyeGrid.AllowUserToResizeRows = false;
            this.uyeGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.uyeGrid.BackgroundColor = Color.White;
            this.uyeGrid.BorderStyle = BorderStyle.None;
            this.uyeGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            this.uyeGrid.Columns.AddRange(new DataGridViewColumn[] { this.adSutun, this.epostaSutun, this.telefonSutun, this.ehliyetSutun, this.durumSutun });
            this.uyeGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            this.uyeGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.uyeGrid.ColumnHeadersHeight = 39;
            this.uyeGrid.EnableHeadersVisualStyles = false;
            this.uyeGrid.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            this.uyeGrid.GridColor = Color.FromArgb(220, 229, 242);
            this.uyeGrid.MultiSelect = false;
            this.uyeGrid.ReadOnly = true;
            this.uyeGrid.RowHeadersVisible = false;
            this.uyeGrid.RowTemplate.Height = 39;
            this.uyeGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.uyeGrid.ColumnHeadersDefaultCellStyle = columnHeaderStyle;
            this.uyeGrid.DefaultCellStyle = rowStyle;
            this.uyeGrid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(244, 247, 252);
            this.uyeGrid.TabIndex = 3;
            // 
            // durumButton
            // 
            this.durumButton.Location = new Point(27, 514);
            this.durumButton.Name = "durumButton";
            this.durumButton.Ikon = arackiralamaotomasyonu.IkonTuru.Kilit;
            this.durumButton.Size = new Size(177, 40);
            this.durumButton.Text = "Hesabı askıya al";
            this.durumButton.FlatStyle = FlatStyle.Flat;
            this.durumButton.FlatAppearance.BorderColor = Color.FromArgb(220, 229, 242);
            this.durumButton.BackColor = Color.White;
            this.durumButton.ForeColor = Color.FromArgb(15, 27, 45);
            this.durumButton.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
            this.durumButton.Cursor = Cursors.Hand;
            this.durumButton.UseMnemonic = false;
            this.durumButton.UseVisualStyleBackColor = false;
            this.durumButton.TabIndex = 4;
            this.Controls.Add(this.baslik);
            this.Controls.Add(this.aciklama);
            this.Controls.Add(this.geriButton);
            this.Controls.Add(this.uyeGrid);
            this.Controls.Add(this.durumButton);
            // 
            // UyeYonetimiFormu
            // 
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.AutoScrollMinSize = new Size(1120, 605);
            this.BackColor = Color.FromArgb(244, 247, 252);
            this.ClientSize = new Size(1120, 605);
            this.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "UyeYonetimiFormu";
            this.ShowInTaskbar = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "DriveFlow | Üye Yönetimi";
            this.CancelButton = this.geriButton;
            this.geriButton.Click += new EventHandler(this.geriButton_Click);


            this.durumButton.Click += new EventHandler(this.durumButton_Click);
            ((ISupportInitialize)(this.uyeGrid)).EndInit();
            this.aramaEtiket = new Label();
            this.aramaEtiket.Location = new Point(27, 103);
            this.aramaEtiket.Size = new Size(231, 25);
            this.aramaEtiket.Name = "aramaEtiket";
            this.aramaEtiket.Text = "Ad, e-posta veya telefon";
            this.aramaEtiket.ForeColor = Color.FromArgb(15, 27, 45);
            this.aramaEtiket.Font = new Font("Segoe UI", 9F);
            this.aramaEtiket.TextAlign = ContentAlignment.MiddleLeft;
            this.Controls.Add(this.aramaEtiket);
            this.arama = new TextBox();
            this.arama.Location = new Point(271, 103);
            this.arama.Size = new Size(299, 29);
            this.arama.Name = "arama";
            this.arama.AccessibleName = "Arama";
            this.arama.Font = new Font("Segoe UI", 10F);
            this.Controls.Add(this.arama);
            this.arama.TextChanged += new System.EventHandler(this.arama_TextChanged);
            this.kodButton = new YuvarlakDugme();
            this.kodButton.Location = new Point(219, 514);
            this.kodButton.Size = new Size(201, 40);
            this.kodButton.Name = "kodButton";
            this.kodButton.Ikon = arackiralamaotomasyonu.IkonTuru.Anahtar;
            this.kodButton.Text = "Sıfırlama kodu oluştur";
            this.kodButton.FlatStyle = FlatStyle.Flat;
            this.kodButton.BackColor = Color.White;
            this.kodButton.ForeColor = Color.FromArgb(15, 27, 45);
            this.kodButton.FlatAppearance.BorderColor = Color.FromArgb(220, 229, 242);
            this.kodButton.UseVisualStyleBackColor = false;
            this.kodButton.Cursor = Cursors.Hand;
            this.Controls.Add(this.kodButton);
            this.kodButton.Click += new System.EventHandler(this.kodButton_Click);
            this.uyeGrid.SelectionChanged += new EventHandler(this.uyeGrid_SelectionChanged);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private Label baslik;
        private Label aciklama;
        private YuvarlakDugme geriButton;
        private DataGridViewTextBoxColumn adSutun;
        private DataGridViewTextBoxColumn epostaSutun;
        private DataGridViewTextBoxColumn telefonSutun;
        private DataGridViewTextBoxColumn ehliyetSutun;
        private DataGridViewTextBoxColumn durumSutun;
        private DataGridView uyeGrid;
        private YuvarlakDugme durumButton;
        private Label aramaEtiket;
        private TextBox arama;
        private YuvarlakDugme kodButton;
    }
}
