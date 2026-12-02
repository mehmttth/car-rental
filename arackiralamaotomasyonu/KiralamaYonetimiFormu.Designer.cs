using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace arackiralamaotomasyonu
{
    partial class KiralamaYonetimiFormu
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
            this.durumPanel = new YuvarlakPanel();
            this.durumEtiket = new Label();
            this.durumCombo = new ComboBox();
            this.kodSutun = new DataGridViewTextBoxColumn();
            this.uyeSutun = new DataGridViewTextBoxColumn();
            this.aracSutun = new DataGridViewTextBoxColumn();
            this.alisSutun = new DataGridViewTextBoxColumn();
            this.iadeSutun = new DataGridViewTextBoxColumn();
            this.tutarSutun = new DataGridViewTextBoxColumn();
            this.durumSutun = new DataGridViewTextBoxColumn();
            this.kiralamaGrid = new DataGridView();
            this.sayacEtiket = new Label();
            this.detayButton = new YuvarlakDugme();
            this.onayButton = new YuvarlakDugme();
            this.retButton = new YuvarlakDugme();
            this.teslimButton = new YuvarlakDugme();
            this.iadeButton = new YuvarlakDugme();
            this.iptalButton = new YuvarlakDugme();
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
            ((ISupportInitialize)(this.kiralamaGrid)).BeginInit();
            this.durumPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // baslik
            // 
            this.baslik.Location = new Point(26, 22);
            this.baslik.Name = "baslik";
            this.baslik.Size = new Size(825, 44);
            this.baslik.Text = "Kiralama yönetimi";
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
            this.aciklama.Text = "Talepleri onaylayın, teslimleri ve iadeleri kaydedin.";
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
            // durumPanel
            // 
            this.durumPanel.Location = new Point(27, 111);
            this.durumPanel.Name = "durumPanel";
            this.durumPanel.Size = new Size(1066, 64);
            this.durumPanel.BackColor = Color.White;
            this.durumPanel.TabIndex = 3;
            // 
            // durumEtiket
            // 
            this.durumEtiket.Location = new Point(15, 17);
            this.durumEtiket.Name = "durumEtiket";
            this.durumEtiket.Size = new Size(111, 30);
            this.durumEtiket.Text = "Durum filtresi";
            this.durumEtiket.AutoEllipsis = true;
            this.durumEtiket.BackColor = Color.Transparent;
            this.durumEtiket.ForeColor = Color.FromArgb(15, 27, 45);
            this.durumEtiket.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            this.durumEtiket.UseMnemonic = false;
            this.durumEtiket.TextAlign = ContentAlignment.MiddleLeft;
            this.durumEtiket.TabIndex = 0;
            // 
            // durumCombo
            // 
            this.durumCombo.Location = new Point(122, 18);
            this.durumCombo.Name = "durumCombo";
            this.durumCombo.Size = new Size(209, 30);
            this.durumCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            this.durumCombo.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            this.durumCombo.TabIndex = 1;
            // 
            // kodSutun
            // 
            this.kodSutun.Name = "kodSutun";
            this.kodSutun.HeaderText = "Kod";
            this.kodSutun.FillWeight = 81F;
            this.kodSutun.MinimumWidth = 58;
            this.kodSutun.ReadOnly = true;
            this.kodSutun.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // uyeSutun
            // 
            this.uyeSutun.Name = "uyeSutun";
            this.uyeSutun.HeaderText = "Üye";
            this.uyeSutun.FillWeight = 118F;
            this.uyeSutun.MinimumWidth = 58;
            this.uyeSutun.ReadOnly = true;
            this.uyeSutun.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // aracSutun
            // 
            this.aracSutun.Name = "aracSutun";
            this.aracSutun.HeaderText = "Araç";
            this.aracSutun.FillWeight = 113F;
            this.aracSutun.MinimumWidth = 58;
            this.aracSutun.ReadOnly = true;
            this.aracSutun.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // alisSutun
            // 
            this.alisSutun.Name = "alisSutun";
            this.alisSutun.HeaderText = "Alış";
            this.alisSutun.FillWeight = 77F;
            this.alisSutun.MinimumWidth = 58;
            this.alisSutun.ReadOnly = true;
            this.alisSutun.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // iadeSutun
            // 
            this.iadeSutun.Name = "iadeSutun";
            this.iadeSutun.HeaderText = "İade";
            this.iadeSutun.FillWeight = 77F;
            this.iadeSutun.MinimumWidth = 58;
            this.iadeSutun.ReadOnly = true;
            this.iadeSutun.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // tutarSutun
            // 
            this.tutarSutun.Name = "tutarSutun";
            this.tutarSutun.HeaderText = "Tutar";
            this.tutarSutun.FillWeight = 70F;
            this.tutarSutun.MinimumWidth = 58;
            this.tutarSutun.ReadOnly = true;
            this.tutarSutun.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // durumSutun
            // 
            this.durumSutun.Name = "durumSutun";
            this.durumSutun.HeaderText = "Durum";
            this.durumSutun.FillWeight = 112F;
            this.durumSutun.MinimumWidth = 58;
            this.durumSutun.ReadOnly = true;
            this.durumSutun.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // kiralamaGrid
            // 
            this.kiralamaGrid.Location = new Point(27, 192);
            this.kiralamaGrid.Name = "kiralamaGrid";
            this.kiralamaGrid.Size = new Size(1066, 338);
            this.kiralamaGrid.AllowUserToAddRows = false;
            this.kiralamaGrid.AllowUserToDeleteRows = false;
            this.kiralamaGrid.AllowUserToResizeRows = false;
            this.kiralamaGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.kiralamaGrid.BackgroundColor = Color.White;
            this.kiralamaGrid.BorderStyle = BorderStyle.None;
            this.kiralamaGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            this.kiralamaGrid.Columns.AddRange(new DataGridViewColumn[] { this.kodSutun, this.uyeSutun, this.aracSutun, this.alisSutun, this.iadeSutun, this.tutarSutun, this.durumSutun });
            this.kiralamaGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            this.kiralamaGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.kiralamaGrid.ColumnHeadersHeight = 39;
            this.kiralamaGrid.EnableHeadersVisualStyles = false;
            this.kiralamaGrid.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            this.kiralamaGrid.GridColor = Color.FromArgb(220, 229, 242);
            this.kiralamaGrid.MultiSelect = false;
            this.kiralamaGrid.ReadOnly = true;
            this.kiralamaGrid.RowHeadersVisible = false;
            this.kiralamaGrid.RowTemplate.Height = 39;
            this.kiralamaGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.kiralamaGrid.ColumnHeadersDefaultCellStyle = columnHeaderStyle;
            this.kiralamaGrid.DefaultCellStyle = rowStyle;
            this.kiralamaGrid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(244, 247, 252);
            this.kiralamaGrid.TabIndex = 4;
            // 
            // sayacEtiket
            // 
            this.sayacEtiket.Location = new Point(29, 537);
            this.sayacEtiket.Name = "sayacEtiket";
            this.sayacEtiket.Size = new Size(1045, 25);
            this.sayacEtiket.Text = "0 kiralama kaydı";
            this.sayacEtiket.AutoEllipsis = true;
            this.sayacEtiket.BackColor = Color.Transparent;
            this.sayacEtiket.ForeColor = Color.FromArgb(77, 93, 117);
            this.sayacEtiket.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            this.sayacEtiket.UseMnemonic = false;
            this.sayacEtiket.TextAlign = ContentAlignment.MiddleLeft;
            this.sayacEtiket.TabIndex = 5;
            // 
            // detayButton
            // 
            this.detayButton.Location = new Point(27, 580);
            this.detayButton.Name = "detayButton";
            this.detayButton.Ikon = arackiralamaotomasyonu.IkonTuru.Goz;
            this.detayButton.Size = new Size(135, 40);
            this.detayButton.Text = "Detayları gör";
            this.detayButton.FlatStyle = FlatStyle.Flat;
            this.detayButton.FlatAppearance.BorderColor = Color.FromArgb(220, 229, 242);
            this.detayButton.BackColor = Color.White;
            this.detayButton.ForeColor = Color.FromArgb(15, 27, 45);
            this.detayButton.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
            this.detayButton.Cursor = Cursors.Hand;
            this.detayButton.UseMnemonic = false;
            this.detayButton.UseVisualStyleBackColor = false;
            this.detayButton.TabIndex = 6;
            // 
            // onayButton
            // 
            this.onayButton.Location = new Point(175, 580);
            this.onayButton.Name = "onayButton";
            this.onayButton.Ikon = arackiralamaotomasyonu.IkonTuru.Onay;
            this.onayButton.Size = new Size(94, 40);
            this.onayButton.Text = "Onayla";
            this.onayButton.FlatStyle = FlatStyle.Flat;
            this.onayButton.FlatAppearance.BorderColor = Color.FromArgb(24, 89, 214);
            this.onayButton.BackColor = Color.FromArgb(24, 89, 214);
            this.onayButton.ForeColor = Color.White;
            this.onayButton.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
            this.onayButton.Cursor = Cursors.Hand;
            this.onayButton.UseMnemonic = false;
            this.onayButton.UseVisualStyleBackColor = false;
            this.onayButton.TabIndex = 7;
            // 
            // retButton
            // 
            this.retButton.Location = new Point(282, 580);
            this.retButton.Name = "retButton";
            this.retButton.Ikon = arackiralamaotomasyonu.IkonTuru.Iptal;
            this.retButton.Size = new Size(94, 40);
            this.retButton.Text = "Reddet";
            this.retButton.FlatStyle = FlatStyle.Flat;
            this.retButton.FlatAppearance.BorderColor = Color.FromArgb(220, 229, 242);
            this.retButton.BackColor = Color.White;
            this.retButton.ForeColor = Color.FromArgb(15, 27, 45);
            this.retButton.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
            this.retButton.Cursor = Cursors.Hand;
            this.retButton.UseMnemonic = false;
            this.retButton.UseVisualStyleBackColor = false;
            this.retButton.TabIndex = 8;
            // 
            // teslimButton
            // 
            this.teslimButton.Location = new Point(389, 580);
            this.teslimButton.Name = "teslimButton";
            this.teslimButton.Ikon = arackiralamaotomasyonu.IkonTuru.Teslim;
            this.teslimButton.Size = new Size(112, 40);
            this.teslimButton.Text = "Teslim et";
            this.teslimButton.FlatStyle = FlatStyle.Flat;
            this.teslimButton.FlatAppearance.BorderColor = Color.FromArgb(24, 89, 214);
            this.teslimButton.BackColor = Color.FromArgb(24, 89, 214);
            this.teslimButton.ForeColor = Color.White;
            this.teslimButton.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
            this.teslimButton.Cursor = Cursors.Hand;
            this.teslimButton.UseMnemonic = false;
            this.teslimButton.UseVisualStyleBackColor = false;
            this.teslimButton.TabIndex = 9;
            // 
            // iadeButton
            // 
            this.iadeButton.Location = new Point(514, 580);
            this.iadeButton.Name = "iadeButton";
            this.iadeButton.Ikon = arackiralamaotomasyonu.IkonTuru.IadeAl;
            this.iadeButton.Size = new Size(94, 40);
            this.iadeButton.Text = "İade al";
            this.iadeButton.FlatStyle = FlatStyle.Flat;
            this.iadeButton.FlatAppearance.BorderColor = Color.FromArgb(24, 89, 214);
            this.iadeButton.BackColor = Color.FromArgb(24, 89, 214);
            this.iadeButton.ForeColor = Color.White;
            this.iadeButton.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
            this.iadeButton.Cursor = Cursors.Hand;
            this.iadeButton.UseMnemonic = false;
            this.iadeButton.UseVisualStyleBackColor = false;
            this.iadeButton.TabIndex = 10;
            // 
            // iptalButton
            // 
            this.iptalButton.Location = new Point(621, 580);
            this.iptalButton.Name = "iptalButton";
            this.iptalButton.Ikon = arackiralamaotomasyonu.IkonTuru.Iptal;
            this.iptalButton.Size = new Size(94, 40);
            this.iptalButton.Text = "İptal et";
            this.iptalButton.FlatStyle = FlatStyle.Flat;
            this.iptalButton.FlatAppearance.BorderColor = Color.FromArgb(220, 229, 242);
            this.iptalButton.BackColor = Color.White;
            this.iptalButton.ForeColor = Color.FromArgb(15, 27, 45);
            this.iptalButton.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
            this.iptalButton.Cursor = Cursors.Hand;
            this.iptalButton.UseMnemonic = false;
            this.iptalButton.UseVisualStyleBackColor = false;
            this.iptalButton.TabIndex = 11;
            this.Controls.Add(this.baslik);
            this.Controls.Add(this.aciklama);
            this.Controls.Add(this.geriButton);
            this.Controls.Add(this.durumPanel);
            this.durumPanel.Controls.Add(this.durumEtiket);
            this.durumPanel.Controls.Add(this.durumCombo);
            this.Controls.Add(this.kiralamaGrid);
            this.Controls.Add(this.sayacEtiket);
            this.Controls.Add(this.detayButton);
            this.Controls.Add(this.onayButton);
            this.Controls.Add(this.retButton);
            this.Controls.Add(this.teslimButton);
            this.Controls.Add(this.iadeButton);
            this.Controls.Add(this.iptalButton);
            // 
            // KiralamaYonetimiFormu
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
            this.Name = "KiralamaYonetimiFormu";
            this.ShowInTaskbar = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "DriveFlow | Kiralama yönetimi";
            this.CancelButton = this.geriButton;
            this.geriButton.Click += new EventHandler(this.geriButton_Click);
            this.durumCombo.SelectedIndexChanged += new EventHandler(this.durumCombo_SelectedIndexChanged);


            this.kiralamaGrid.CellDoubleClick += new DataGridViewCellEventHandler(this.kiralamaGrid_CellDoubleClick);
            this.detayButton.Click += new EventHandler(this.detayButton_Click);
            this.onayButton.Click += new EventHandler(this.onayButton_Click);
            this.retButton.Click += new EventHandler(this.retButton_Click);
            this.teslimButton.Click += new EventHandler(this.teslimButton_Click);
            this.iadeButton.Click += new EventHandler(this.iadeButton_Click);
            this.iptalButton.Click += new EventHandler(this.iptalButton_Click);
            ((ISupportInitialize)(this.kiralamaGrid)).EndInit();
            this.durumPanel.ResumeLayout(false);
            this.durumPanel.PerformLayout();
            this.aramaEtiket = new Label();
            this.aramaEtiket.Location = new Point(351, 1);
            this.aramaEtiket.Size = new Size(251, 21);
            this.aramaEtiket.Name = "aramaEtiket";
            this.aramaEtiket.Text = "Üye / araç / plaka / kod";
            this.aramaEtiket.ForeColor = Color.FromArgb(15, 27, 45);
            this.aramaEtiket.Font = new Font("Segoe UI", 9F);
            this.aramaEtiket.TextAlign = ContentAlignment.MiddleLeft;
            this.durumPanel.Controls.Add(this.aramaEtiket);
            this.arama = new TextBox();
            this.arama.Location = new Point(351, 24);
            this.arama.Size = new Size(254, 29);
            this.arama.Name = "arama";
            this.arama.AccessibleName = "Arama";
            this.arama.Font = new Font("Segoe UI", 10F);
            this.durumPanel.Controls.Add(this.arama);
            this.arama.TextChanged += new System.EventHandler(this.filtre_Changed);
            this.gecikenCheck = new arackiralamaotomasyonu.TemaOnayKutusu();
            this.gecikenCheck.Location = new Point(632, 22);
            this.gecikenCheck.Size = new Size(200, 29);
            this.gecikenCheck.Name = "gecikenCheck";
            this.gecikenCheck.Text = "Yalnızca gecikenler";
            this.durumPanel.Controls.Add(this.gecikenCheck);
            this.gecikenCheck.CheckedChanged += new System.EventHandler(this.filtre_Changed);
            this.odemeButton = new YuvarlakDugme();
            this.odemeButton.Location = new Point(728, 580);
            this.odemeButton.Size = new Size(164, 40);
            this.odemeButton.Name = "odemeButton";
            this.odemeButton.Ikon = arackiralamaotomasyonu.IkonTuru.Odeme;
            this.odemeButton.Text = "Ödeme / depozito";
            this.odemeButton.FlatStyle = FlatStyle.Flat;
            this.odemeButton.BackColor = Color.White;
            this.odemeButton.ForeColor = Color.FromArgb(15, 27, 45);
            this.odemeButton.FlatAppearance.BorderColor = Color.FromArgb(220, 229, 242);
            this.odemeButton.UseVisualStyleBackColor = false;
            this.odemeButton.Cursor = Cursors.Hand;
            this.Controls.Add(this.odemeButton);
            this.odemeButton.Click += new System.EventHandler(this.odemeButton_Click);
            this.kiralamaGrid.SelectionChanged += new EventHandler(this.kiralamaGrid_SelectionChanged);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private Label baslik;
        private Label aciklama;
        private YuvarlakDugme geriButton;
        private YuvarlakPanel durumPanel;
        private Label durumEtiket;
        private ComboBox durumCombo;
        private DataGridViewTextBoxColumn kodSutun;
        private DataGridViewTextBoxColumn uyeSutun;
        private DataGridViewTextBoxColumn aracSutun;
        private DataGridViewTextBoxColumn alisSutun;
        private DataGridViewTextBoxColumn iadeSutun;
        private DataGridViewTextBoxColumn tutarSutun;
        private DataGridViewTextBoxColumn durumSutun;
        private DataGridView kiralamaGrid;
        private Label sayacEtiket;
        private YuvarlakDugme detayButton;
        private YuvarlakDugme onayButton;
        private YuvarlakDugme retButton;
        private YuvarlakDugme teslimButton;
        private YuvarlakDugme iadeButton;
        private YuvarlakDugme iptalButton;
        private Label aramaEtiket;
        private TextBox arama;
        private TemaOnayKutusu gecikenCheck;
        private YuvarlakDugme odemeButton;
    }
}
