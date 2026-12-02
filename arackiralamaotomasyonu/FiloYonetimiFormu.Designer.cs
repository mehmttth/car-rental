using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace arackiralamaotomasyonu
{
    partial class FiloYonetimiFormu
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
            this.aracSutun = new DataGridViewTextBoxColumn();
            this.plakaSutun = new DataGridViewTextBoxColumn();
            this.sinifSutun = new DataGridViewTextBoxColumn();
            this.subeSutun = new DataGridViewTextBoxColumn();
            this.ucretSutun = new DataGridViewTextBoxColumn();
            this.durumSutun = new DataGridViewTextBoxColumn();
            this.filoGrid = new DataGridView();
            this.ekleButton = new YuvarlakDugme();
            this.duzenleButton = new YuvarlakDugme();
            this.filoNotPanel = new YuvarlakPanel();
            this.filoNotBaslik = new Label();
            this.filoNotMetin = new Label();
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
            ((ISupportInitialize)(this.filoGrid)).BeginInit();
            this.filoNotPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // baslik
            // 
            this.baslik.Location = new Point(26, 22);
            this.baslik.Name = "baslik";
            this.baslik.Size = new Size(825, 44);
            this.baslik.Text = "Filo yönetimi";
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
            this.aciklama.Text = "Araç ekleyin, fiyatları düzenleyin ve filo durumunu güncelleyin.";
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
            // aracSutun
            // 
            this.aracSutun.Name = "aracSutun";
            this.aracSutun.HeaderText = "Araç";
            this.aracSutun.FillWeight = 108F;
            this.aracSutun.MinimumWidth = 58;
            this.aracSutun.ReadOnly = true;
            this.aracSutun.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // plakaSutun
            // 
            this.plakaSutun.Name = "plakaSutun";
            this.plakaSutun.HeaderText = "Plaka";
            this.plakaSutun.FillWeight = 77F;
            this.plakaSutun.MinimumWidth = 58;
            this.plakaSutun.ReadOnly = true;
            this.plakaSutun.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // sinifSutun
            // 
            this.sinifSutun.Name = "sinifSutun";
            this.sinifSutun.HeaderText = "Sınıf";
            this.sinifSutun.FillWeight = 67F;
            this.sinifSutun.MinimumWidth = 58;
            this.sinifSutun.ReadOnly = true;
            this.sinifSutun.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // subeSutun
            // 
            this.subeSutun.Name = "subeSutun";
            this.subeSutun.HeaderText = "Şube";
            this.subeSutun.FillWeight = 123F;
            this.subeSutun.MinimumWidth = 58;
            this.subeSutun.ReadOnly = true;
            this.subeSutun.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // ucretSutun
            // 
            this.ucretSutun.Name = "ucretSutun";
            this.ucretSutun.HeaderText = "Günlük ücret";
            this.ucretSutun.FillWeight = 82F;
            this.ucretSutun.MinimumWidth = 58;
            this.ucretSutun.ReadOnly = true;
            this.ucretSutun.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // durumSutun
            // 
            this.durumSutun.Name = "durumSutun";
            this.durumSutun.HeaderText = "Durum";
            this.durumSutun.FillWeight = 94F;
            this.durumSutun.MinimumWidth = 58;
            this.durumSutun.ReadOnly = true;
            this.durumSutun.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // filoGrid
            // 
            this.filoGrid.Location = new Point(27, 108);
            this.filoGrid.Name = "filoGrid";
            this.filoGrid.Size = new Size(1066, 352);
            this.filoGrid.AllowUserToAddRows = false;
            this.filoGrid.AllowUserToDeleteRows = false;
            this.filoGrid.AllowUserToResizeRows = false;
            this.filoGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.filoGrid.BackgroundColor = Color.White;
            this.filoGrid.BorderStyle = BorderStyle.None;
            this.filoGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            this.filoGrid.Columns.AddRange(new DataGridViewColumn[] { this.aracSutun, this.plakaSutun, this.sinifSutun, this.subeSutun, this.ucretSutun, this.durumSutun });
            this.filoGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            this.filoGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.filoGrid.ColumnHeadersHeight = 39;
            this.filoGrid.EnableHeadersVisualStyles = false;
            this.filoGrid.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            this.filoGrid.GridColor = Color.FromArgb(220, 229, 242);
            this.filoGrid.MultiSelect = false;
            this.filoGrid.ReadOnly = true;
            this.filoGrid.RowHeadersVisible = false;
            this.filoGrid.RowTemplate.Height = 39;
            this.filoGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.filoGrid.ColumnHeadersDefaultCellStyle = columnHeaderStyle;
            this.filoGrid.DefaultCellStyle = rowStyle;
            this.filoGrid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(244, 247, 252);
            this.filoGrid.TabIndex = 3;
            // 
            // ekleButton
            // 
            this.ekleButton.Location = new Point(27, 480);
            this.ekleButton.Name = "ekleButton";
            this.ekleButton.Ikon = arackiralamaotomasyonu.IkonTuru.Ekle;
            this.ekleButton.Size = new Size(142, 40);
            this.ekleButton.Text = "Yeni araç ekle";
            this.ekleButton.FlatStyle = FlatStyle.Flat;
            this.ekleButton.FlatAppearance.BorderColor = Color.FromArgb(24, 89, 214);
            this.ekleButton.BackColor = Color.FromArgb(24, 89, 214);
            this.ekleButton.ForeColor = Color.White;
            this.ekleButton.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
            this.ekleButton.Cursor = Cursors.Hand;
            this.ekleButton.UseMnemonic = false;
            this.ekleButton.UseVisualStyleBackColor = false;
            this.ekleButton.TabIndex = 4;
            // 
            // duzenleButton
            // 
            this.duzenleButton.Location = new Point(181, 480);
            this.duzenleButton.Name = "duzenleButton";
            this.duzenleButton.Ikon = arackiralamaotomasyonu.IkonTuru.Duzenle;
            this.duzenleButton.Size = new Size(176, 40);
            this.duzenleButton.Text = "Seçili aracı düzenle";
            this.duzenleButton.FlatStyle = FlatStyle.Flat;
            this.duzenleButton.FlatAppearance.BorderColor = Color.FromArgb(220, 229, 242);
            this.duzenleButton.BackColor = Color.White;
            this.duzenleButton.ForeColor = Color.FromArgb(15, 27, 45);
            this.duzenleButton.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
            this.duzenleButton.Cursor = Cursors.Hand;
            this.duzenleButton.UseMnemonic = false;
            this.duzenleButton.UseVisualStyleBackColor = false;
            this.duzenleButton.TabIndex = 5;
            // 
            // filoNotPanel
            // 
            this.filoNotPanel.Location = new Point(27, 539);
            this.filoNotPanel.Name = "filoNotPanel";
            this.filoNotPanel.Size = new Size(1066, 82);
            this.filoNotPanel.BackColor = Color.White;
            this.filoNotPanel.TabIndex = 6;
            // 
            // filoNotBaslik
            // 
            this.filoNotBaslik.Location = new Point(17, 11);
            this.filoNotBaslik.Name = "filoNotBaslik";
            this.filoNotBaslik.Size = new Size(1032, 26);
            this.filoNotBaslik.Text = "Araç durumları";
            this.filoNotBaslik.AutoEllipsis = true;
            this.filoNotBaslik.BackColor = Color.Transparent;
            this.filoNotBaslik.ForeColor = Color.FromArgb(15, 27, 45);
            this.filoNotBaslik.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point);
            this.filoNotBaslik.UseMnemonic = false;
            this.filoNotBaslik.TextAlign = ContentAlignment.MiddleLeft;
            this.filoNotBaslik.TabIndex = 0;
            // 
            // filoNotMetin
            // 
            this.filoNotMetin.Location = new Point(17, 40);
            this.filoNotMetin.Name = "filoNotMetin";
            this.filoNotMetin.Size = new Size(1032, 25);
            this.filoNotMetin.Text = "Bakımdaki araçlar kiralanamaz. Arşivlenen araçlar üye kataloğundan kaldırılır.";
            this.filoNotMetin.AutoEllipsis = true;
            this.filoNotMetin.BackColor = Color.Transparent;
            this.filoNotMetin.ForeColor = Color.FromArgb(77, 93, 117);
            this.filoNotMetin.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            this.filoNotMetin.UseMnemonic = false;
            this.filoNotMetin.TextAlign = ContentAlignment.MiddleLeft;
            this.filoNotMetin.TabIndex = 1;
            this.Controls.Add(this.baslik);
            this.Controls.Add(this.aciklama);
            this.Controls.Add(this.geriButton);
            this.Controls.Add(this.filoGrid);
            this.Controls.Add(this.ekleButton);
            this.Controls.Add(this.duzenleButton);
            this.Controls.Add(this.filoNotPanel);
            this.filoNotPanel.Controls.Add(this.filoNotBaslik);
            this.filoNotPanel.Controls.Add(this.filoNotMetin);
            // 
            // FiloYonetimiFormu
            // 
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.AutoScrollMinSize = new Size(1120, 660);
            this.BackColor = Color.FromArgb(244, 247, 252);
            this.ClientSize = new Size(1120, 660);
            this.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FiloYonetimiFormu";
            this.ShowInTaskbar = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "DriveFlow | Filo Yönetimi";
            this.CancelButton = this.geriButton;
            this.geriButton.Click += new EventHandler(this.geriButton_Click);


            this.filoGrid.CellDoubleClick += new DataGridViewCellEventHandler(this.filoGrid_CellDoubleClick);
            this.ekleButton.Click += new EventHandler(this.ekleButton_Click);
            this.duzenleButton.Click += new EventHandler(this.duzenleButton_Click);
            ((ISupportInitialize)(this.filoGrid)).EndInit();
            this.filoNotPanel.ResumeLayout(false);
            this.filoNotPanel.PerformLayout();
            this.bakimButton = new YuvarlakDugme();
            this.bakimButton.Location = new Point(369, 480);
            this.bakimButton.Size = new Size(184, 40);
            this.bakimButton.Name = "bakimButton";
            this.bakimButton.Ikon = arackiralamaotomasyonu.IkonTuru.Gecmis;
            this.bakimButton.Text = "Bakım geçmişini gör";
            this.bakimButton.FlatStyle = FlatStyle.Flat;
            this.bakimButton.BackColor = Color.White;
            this.bakimButton.ForeColor = Color.FromArgb(15, 27, 45);
            this.bakimButton.FlatAppearance.BorderColor = Color.FromArgb(220, 229, 242);
            this.bakimButton.UseVisualStyleBackColor = false;
            this.bakimButton.Cursor = Cursors.Hand;
            this.Controls.Add(this.bakimButton);
            this.bakimButton.Click += new System.EventHandler(this.bakimButton_Click);
            this.filoGrid.SelectionChanged += new EventHandler(this.filoGrid_SelectionChanged);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private Label baslik;
        private Label aciklama;
        private YuvarlakDugme geriButton;
        private DataGridViewTextBoxColumn aracSutun;
        private DataGridViewTextBoxColumn plakaSutun;
        private DataGridViewTextBoxColumn sinifSutun;
        private DataGridViewTextBoxColumn subeSutun;
        private DataGridViewTextBoxColumn ucretSutun;
        private DataGridViewTextBoxColumn durumSutun;
        private DataGridView filoGrid;
        private YuvarlakDugme ekleButton;
        private YuvarlakDugme duzenleButton;
        private YuvarlakPanel filoNotPanel;
        private Label filoNotBaslik;
        private Label filoNotMetin;
        private YuvarlakDugme bakimButton;
    }
}
