using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace arackiralamaotomasyonu
{
    partial class AracDuzenlemeFormu
    {
        private IContainer components = null;
        private Label tarifeIpucu, aylik1Etiket, aylik3Etiket, aylik5Etiket;
        private NumericUpDown aylik1, aylik3, aylik5;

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
            this.adTextEtiket = new Label();
            this.adText = new TextBox();
            this.plakaTextEtiket = new Label();
            this.plakaText = new TextBox();
            this.sinifComboEtiket = new Label();
            this.sinifCombo = new ComboBox();
            this.subeComboEtiket = new Label();
            this.subeCombo = new ComboBox();
            this.vitesComboEtiket = new Label();
            this.vitesCombo = new ComboBox();
            this.yakitComboEtiket = new Label();
            this.yakitCombo = new ComboBox();
            this.koltukSayiEtiket = new Label();
            this.koltukSayi = new NumericUpDown();
            this.gunlukUcretEtiket = new Label();
            this.gunlukUcret = new NumericUpDown();
            this.gorselComboEtiket = new Label();
            this.gorselCombo = new ComboBox();
            this.durumComboEtiket = new Label();
            this.durumCombo = new ComboBox();
            this.durumNot = new Label();
            this.geriButton = new YuvarlakDugme();
            this.kaydetButton = new YuvarlakDugme();
            ((ISupportInitialize)(this.koltukSayi)).BeginInit();
            ((ISupportInitialize)(this.gunlukUcret)).BeginInit();
            this.SuspendLayout();
            // 
            // baslik
            // 
            this.baslik.Location = new Point(21, 10);
            this.baslik.Name = "baslik";
            this.baslik.Size = new Size(548, 44);
            this.baslik.Text = "Araç bilgileri";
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
            this.aciklama.Size = new Size(834, 24);
            this.aciklama.Text = "Aracın katalog ve filo bilgilerini düzenleyin.";
            this.aciklama.AutoEllipsis = true;
            this.aciklama.BackColor = Color.Transparent;
            this.aciklama.ForeColor = Color.FromArgb(77, 93, 117);
            this.aciklama.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            this.aciklama.UseMnemonic = false;
            this.aciklama.TextAlign = ContentAlignment.MiddleLeft;
            this.aciklama.TabIndex = 1;
            // 
            // adTextEtiket
            // 
            this.adTextEtiket.Location = new Point(22, 100);
            this.adTextEtiket.Name = "adTextEtiket";
            this.adTextEtiket.Size = new Size(264, 20);
            this.adTextEtiket.Text = "Araç adı";
            this.adTextEtiket.AutoEllipsis = true;
            this.adTextEtiket.BackColor = Color.Transparent;
            this.adTextEtiket.ForeColor = Color.FromArgb(15, 27, 45);
            this.adTextEtiket.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            this.adTextEtiket.UseMnemonic = false;
            this.adTextEtiket.TextAlign = ContentAlignment.MiddleLeft;
            this.adTextEtiket.TabIndex = 2;
            // 
            // adText
            // 
            this.adText.Location = new Point(22, 123);
            this.adText.Name = "adText";
            this.adText.Size = new Size(264, 30);
            this.adText.AccessibleName = "Araç adı";
            this.adText.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
            this.adText.BorderStyle = BorderStyle.FixedSingle;
            this.adText.MaxLength = 48;
            this.adText.TabIndex = 3;
            // 
            // plakaTextEtiket
            // 
            this.plakaTextEtiket.Location = new Point(307, 100);
            this.plakaTextEtiket.Name = "plakaTextEtiket";
            this.plakaTextEtiket.Size = new Size(264, 20);
            this.plakaTextEtiket.Text = "Plaka";
            this.plakaTextEtiket.AutoEllipsis = true;
            this.plakaTextEtiket.BackColor = Color.Transparent;
            this.plakaTextEtiket.ForeColor = Color.FromArgb(15, 27, 45);
            this.plakaTextEtiket.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            this.plakaTextEtiket.UseMnemonic = false;
            this.plakaTextEtiket.TextAlign = ContentAlignment.MiddleLeft;
            this.plakaTextEtiket.TabIndex = 4;
            // 
            // plakaText
            // 
            this.plakaText.Location = new Point(307, 123);
            this.plakaText.Name = "plakaText";
            this.plakaText.Size = new Size(264, 30);
            this.plakaText.AccessibleName = "Plaka";
            this.plakaText.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
            this.plakaText.BorderStyle = BorderStyle.FixedSingle;
            this.plakaText.MaxLength = 10;
            this.plakaText.TabIndex = 5;
            // 
            // sinifComboEtiket
            // 
            this.sinifComboEtiket.Location = new Point(592, 100);
            this.sinifComboEtiket.Name = "sinifComboEtiket";
            this.sinifComboEtiket.Size = new Size(264, 20);
            this.sinifComboEtiket.Text = "Araç sınıfı";
            this.sinifComboEtiket.AutoEllipsis = true;
            this.sinifComboEtiket.BackColor = Color.Transparent;
            this.sinifComboEtiket.ForeColor = Color.FromArgb(15, 27, 45);
            this.sinifComboEtiket.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            this.sinifComboEtiket.UseMnemonic = false;
            this.sinifComboEtiket.TextAlign = ContentAlignment.MiddleLeft;
            this.sinifComboEtiket.TabIndex = 6;
            // 
            // sinifCombo
            // 
            this.sinifCombo.Location = new Point(592, 123);
            this.sinifCombo.Name = "sinifCombo";
            this.sinifCombo.Size = new Size(264, 30);
            this.sinifCombo.AccessibleName = "Araç sınıfı";
            this.sinifCombo.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
            this.sinifCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            this.sinifCombo.TabIndex = 7;
            // 
            // subeComboEtiket
            // 
            this.subeComboEtiket.Location = new Point(22, 164);
            this.subeComboEtiket.Name = "subeComboEtiket";
            this.subeComboEtiket.Size = new Size(264, 20);
            this.subeComboEtiket.Text = "Şube";
            this.subeComboEtiket.AutoEllipsis = true;
            this.subeComboEtiket.BackColor = Color.Transparent;
            this.subeComboEtiket.ForeColor = Color.FromArgb(15, 27, 45);
            this.subeComboEtiket.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            this.subeComboEtiket.UseMnemonic = false;
            this.subeComboEtiket.TextAlign = ContentAlignment.MiddleLeft;
            this.subeComboEtiket.TabIndex = 8;
            // 
            // subeCombo
            // 
            this.subeCombo.Location = new Point(22, 187);
            this.subeCombo.Name = "subeCombo";
            this.subeCombo.Size = new Size(264, 30);
            this.subeCombo.AccessibleName = "Şube";
            this.subeCombo.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
            this.subeCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            this.subeCombo.TabIndex = 9;
            // 
            // vitesComboEtiket
            // 
            this.vitesComboEtiket.Location = new Point(307, 164);
            this.vitesComboEtiket.Name = "vitesComboEtiket";
            this.vitesComboEtiket.Size = new Size(264, 20);
            this.vitesComboEtiket.Text = "Vites";
            this.vitesComboEtiket.AutoEllipsis = true;
            this.vitesComboEtiket.BackColor = Color.Transparent;
            this.vitesComboEtiket.ForeColor = Color.FromArgb(15, 27, 45);
            this.vitesComboEtiket.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            this.vitesComboEtiket.UseMnemonic = false;
            this.vitesComboEtiket.TextAlign = ContentAlignment.MiddleLeft;
            this.vitesComboEtiket.TabIndex = 10;
            // 
            // vitesCombo
            // 
            this.vitesCombo.Location = new Point(307, 187);
            this.vitesCombo.Name = "vitesCombo";
            this.vitesCombo.Size = new Size(264, 30);
            this.vitesCombo.AccessibleName = "Vites";
            this.vitesCombo.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
            this.vitesCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            this.vitesCombo.TabIndex = 11;
            // 
            // yakitComboEtiket
            // 
            this.yakitComboEtiket.Location = new Point(592, 164);
            this.yakitComboEtiket.Name = "yakitComboEtiket";
            this.yakitComboEtiket.Size = new Size(264, 20);
            this.yakitComboEtiket.Text = "Yakıt";
            this.yakitComboEtiket.AutoEllipsis = true;
            this.yakitComboEtiket.BackColor = Color.Transparent;
            this.yakitComboEtiket.ForeColor = Color.FromArgb(15, 27, 45);
            this.yakitComboEtiket.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            this.yakitComboEtiket.UseMnemonic = false;
            this.yakitComboEtiket.TextAlign = ContentAlignment.MiddleLeft;
            this.yakitComboEtiket.TabIndex = 12;
            // 
            // yakitCombo
            // 
            this.yakitCombo.Location = new Point(592, 187);
            this.yakitCombo.Name = "yakitCombo";
            this.yakitCombo.Size = new Size(264, 30);
            this.yakitCombo.AccessibleName = "Yakıt";
            this.yakitCombo.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
            this.yakitCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            this.yakitCombo.TabIndex = 13;
            // 
            // koltukSayiEtiket
            // 
            this.koltukSayiEtiket.Location = new Point(22, 228);
            this.koltukSayiEtiket.Name = "koltukSayiEtiket";
            this.koltukSayiEtiket.Size = new Size(264, 20);
            this.koltukSayiEtiket.Text = "Koltuk sayısı";
            this.koltukSayiEtiket.AutoEllipsis = true;
            this.koltukSayiEtiket.BackColor = Color.Transparent;
            this.koltukSayiEtiket.ForeColor = Color.FromArgb(15, 27, 45);
            this.koltukSayiEtiket.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            this.koltukSayiEtiket.UseMnemonic = false;
            this.koltukSayiEtiket.TextAlign = ContentAlignment.MiddleLeft;
            this.koltukSayiEtiket.TabIndex = 14;
            // 
            // koltukSayi
            // 
            this.koltukSayi.Location = new Point(22, 251);
            this.koltukSayi.Name = "koltukSayi";
            this.koltukSayi.Size = new Size(264, 30);
            this.koltukSayi.AccessibleName = "Koltuk sayısı";
            this.koltukSayi.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
            this.koltukSayi.ThousandsSeparator = true;
            this.koltukSayi.Minimum = 2M;
            this.koltukSayi.Maximum = 9M;
            this.koltukSayi.Value = 5M;
            this.koltukSayi.TabIndex = 15;
            // 
            // gunlukUcretEtiket
            // 
            this.gunlukUcretEtiket.Location = new Point(307, 228);
            this.gunlukUcretEtiket.Name = "gunlukUcretEtiket";
            this.gunlukUcretEtiket.Size = new Size(264, 20);
            this.gunlukUcretEtiket.Text = "Günlük ücret (₺)";
            this.gunlukUcretEtiket.AutoEllipsis = true;
            this.gunlukUcretEtiket.BackColor = Color.Transparent;
            this.gunlukUcretEtiket.ForeColor = Color.FromArgb(15, 27, 45);
            this.gunlukUcretEtiket.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            this.gunlukUcretEtiket.UseMnemonic = false;
            this.gunlukUcretEtiket.TextAlign = ContentAlignment.MiddleLeft;
            this.gunlukUcretEtiket.TabIndex = 16;
            // 
            // gunlukUcret
            // 
            this.gunlukUcret.Location = new Point(307, 251);
            this.gunlukUcret.Name = "gunlukUcret";
            this.gunlukUcret.Size = new Size(264, 30);
            this.gunlukUcret.AccessibleName = "Günlük ücret (₺)";
            this.gunlukUcret.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
            this.gunlukUcret.ThousandsSeparator = true;
            this.gunlukUcret.Minimum = 1M;
            this.gunlukUcret.Maximum = 100000M;
            this.gunlukUcret.DecimalPlaces = 2;
            this.gunlukUcret.Value = 1000M;
            this.gunlukUcret.TabIndex = 17;
            // 
            // gorselComboEtiket
            // 
            this.gorselComboEtiket.Location = new Point(22, 318);
            this.gorselComboEtiket.Name = "gorselComboEtiket";
            this.gorselComboEtiket.Size = new Size(264, 20);
            this.gorselComboEtiket.Text = "Katalog görseli";
            this.gorselComboEtiket.AutoEllipsis = true;
            this.gorselComboEtiket.BackColor = Color.Transparent;
            this.gorselComboEtiket.ForeColor = Color.FromArgb(15, 27, 45);
            this.gorselComboEtiket.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            this.gorselComboEtiket.UseMnemonic = false;
            this.gorselComboEtiket.TextAlign = ContentAlignment.MiddleLeft;
            this.gorselComboEtiket.TabIndex = 18;
            // 
            // gorselCombo
            // 
            this.gorselCombo.Location = new Point(22, 343);
            this.gorselCombo.Name = "gorselCombo";
            this.gorselCombo.Size = new Size(264, 30);
            this.gorselCombo.AccessibleName = "Katalog görseli";
            this.gorselCombo.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
            this.gorselCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            this.gorselCombo.TabIndex = 19;
            // 
            // durumComboEtiket
            // 
            this.durumComboEtiket.Location = new Point(592, 228);
            this.durumComboEtiket.Name = "durumComboEtiket";
            this.durumComboEtiket.Size = new Size(264, 20);
            this.durumComboEtiket.Text = "Durum";
            this.durumComboEtiket.AutoEllipsis = true;
            this.durumComboEtiket.BackColor = Color.Transparent;
            this.durumComboEtiket.ForeColor = Color.FromArgb(15, 27, 45);
            this.durumComboEtiket.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            this.durumComboEtiket.UseMnemonic = false;
            this.durumComboEtiket.TextAlign = ContentAlignment.MiddleLeft;
            this.durumComboEtiket.TabIndex = 20;
            // 
            // durumCombo
            // 
            this.durumCombo.Location = new Point(592, 251);
            this.durumCombo.Name = "durumCombo";
            this.durumCombo.Size = new Size(264, 30);
            this.durumCombo.AccessibleName = "Durum";
            this.durumCombo.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
            this.durumCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            this.durumCombo.TabIndex = 18;
            // 
            // durumNot
            // 
            this.durumNot.Location = new Point(592, 288);
            this.durumNot.Name = "durumNot";
            this.durumNot.Size = new Size(264, 25);
            this.durumNot.Text = "Arşivdeki araçlar katalogda görünmez.";
            this.durumNot.AutoEllipsis = true;
            this.durumNot.BackColor = Color.Transparent;
            this.durumNot.ForeColor = Color.FromArgb(77, 93, 117);
            this.durumNot.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            this.durumNot.UseMnemonic = false;
            this.durumNot.TextAlign = ContentAlignment.MiddleLeft;
            this.durumNot.TabIndex = 22;
            // 
            // geriButton
            // 
            this.geriButton.Location = new Point(22, 606);
            this.geriButton.Name = "geriButton";
            this.geriButton.Ikon = arackiralamaotomasyonu.IkonTuru.Iptal;
            this.geriButton.Size = new Size(125, 39);
            this.geriButton.Text = "Vazgeç";
            this.geriButton.FlatStyle = FlatStyle.Flat;
            this.geriButton.FlatAppearance.BorderColor = Color.FromArgb(220, 229, 242);
            this.geriButton.BackColor = Color.White;
            this.geriButton.ForeColor = Color.FromArgb(15, 27, 45);
            this.geriButton.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
            this.geriButton.Cursor = Cursors.Hand;
            this.geriButton.UseMnemonic = false;
            this.geriButton.UseVisualStyleBackColor = false;
            this.geriButton.TabIndex = 28;
            // 
            // kaydetButton
            // 
            this.kaydetButton.Location = new Point(699, 606);
            this.kaydetButton.Name = "kaydetButton";
            this.kaydetButton.Ikon = arackiralamaotomasyonu.IkonTuru.Kaydet;
            this.kaydetButton.Size = new Size(157, 39);
            this.kaydetButton.Text = "Aracı kaydet";
            this.kaydetButton.FlatStyle = FlatStyle.Flat;
            this.kaydetButton.FlatAppearance.BorderColor = Color.FromArgb(24, 89, 214);
            this.kaydetButton.BackColor = Color.FromArgb(24, 89, 214);
            this.kaydetButton.ForeColor = Color.White;
            this.kaydetButton.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
            this.kaydetButton.Cursor = Cursors.Hand;
            this.kaydetButton.UseMnemonic = false;
            this.kaydetButton.UseVisualStyleBackColor = false;
            this.kaydetButton.TabIndex = 29;
            this.Controls.Add(this.baslik);
            this.Controls.Add(this.aciklama);
            this.Controls.Add(this.adTextEtiket);
            this.Controls.Add(this.adText);
            this.Controls.Add(this.plakaTextEtiket);
            this.Controls.Add(this.plakaText);
            this.Controls.Add(this.sinifComboEtiket);
            this.Controls.Add(this.sinifCombo);
            this.Controls.Add(this.subeComboEtiket);
            this.Controls.Add(this.subeCombo);
            this.Controls.Add(this.vitesComboEtiket);
            this.Controls.Add(this.vitesCombo);
            this.Controls.Add(this.yakitComboEtiket);
            this.Controls.Add(this.yakitCombo);
            this.Controls.Add(this.koltukSayiEtiket);
            this.Controls.Add(this.koltukSayi);
            this.Controls.Add(this.gunlukUcretEtiket);
            this.Controls.Add(this.gunlukUcret);
            this.Controls.Add(this.gorselComboEtiket);
            this.Controls.Add(this.gorselCombo);
            this.Controls.Add(this.durumComboEtiket);
            this.Controls.Add(this.durumCombo);
            this.Controls.Add(this.durumNot);
            this.Controls.Add(new Label
            {
                Location = new Point(22, 486), Size = new Size(834, 23), Text = "Aylık paket tarifeleri",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = Tema.Murekkep
            });
            this.aylik1Etiket = new Label { Location = new Point(22, 512), Size = new Size(264, 21), Text = "1–2 ay · TL / ay", Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = Tema.Murekkep };
            this.aylik1 = new NumericUpDown
            {
                Location = new Point(22, 534), Size = new Size(264, 26), Maximum = RentalStore.MaxMonthlyRate,
                DecimalPlaces = 2, ThousandsSeparator = true, AccessibleName = "1–2 aylık paketin aylık ücreti", TabIndex = 23
            };
            this.Controls.Add(this.aylik1Etiket);
            this.Controls.Add(this.aylik1);
            this.aylik3Etiket = new Label { Location = new Point(307, 512), Size = new Size(264, 21), Text = "3–4 ay · TL / ay", Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = Tema.Murekkep };
            this.aylik3 = new NumericUpDown
            {
                Location = new Point(307, 534), Size = new Size(264, 26), Maximum = RentalStore.MaxMonthlyRate,
                DecimalPlaces = 2, ThousandsSeparator = true, AccessibleName = "3–4 aylık paketin aylık ücreti", TabIndex = 24
            };
            this.Controls.Add(this.aylik3Etiket);
            this.Controls.Add(this.aylik3);
            this.aylik5Etiket = new Label { Location = new Point(592, 512), Size = new Size(264, 21), Text = "5–6 ay · TL / ay", Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = Tema.Murekkep };
            this.aylik5 = new NumericUpDown
            {
                Location = new Point(592, 534), Size = new Size(264, 26), Maximum = RentalStore.MaxMonthlyRate,
                DecimalPlaces = 2, ThousandsSeparator = true, AccessibleName = "5–6 aylık paketin aylık ücreti", TabIndex = 25
            };
            this.Controls.Add(this.aylik5Etiket);
            this.Controls.Add(this.aylik5);
            this.tarifeIpucu = new Label
            {
                Location = new Point(22, 570), Size = new Size(834, 23), ForeColor = Tema.Soluk
            };
            this.Controls.Add(this.tarifeIpucu);
            this.Controls.Add(this.geriButton);
            this.Controls.Add(this.kaydetButton);
            // 
            // AracDuzenlemeFormu
            // 
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.AutoScrollMinSize = new Size(878, 664);
            this.BackColor = Color.White;
            this.ClientSize = new Size(878, 664);
            this.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AracDuzenlemeFormu";
            this.ShowInTaskbar = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "DriveFlow | Araç Bilgileri";
            this.CancelButton = this.geriButton;
            this.AcceptButton = this.kaydetButton;
            this.geriButton.Click += new EventHandler(this.geriButton_Click);
            this.kaydetButton.Click += new EventHandler(this.kaydetButton_Click);
            ((ISupportInitialize)(this.koltukSayi)).EndInit();
            ((ISupportInitialize)(this.gunlukUcret)).EndInit();
            this.fotoEtiket = new Label();
            this.fotoEtiket.Location = new Point(307, 318);
            this.fotoEtiket.Size = new Size(252, 20);
            this.fotoEtiket.Name = "fotoEtiket";
            this.fotoEtiket.Text = "Araç fotoğrafı";
            this.fotoEtiket.ForeColor = Color.FromArgb(15, 27, 45);
            this.fotoEtiket.Font = new Font("Segoe UI", 9F);
            this.fotoEtiket.TextAlign = ContentAlignment.MiddleLeft;
            this.Controls.Add(this.fotoEtiket);
            this.fotoSecButton = new YuvarlakDugme();
            this.fotoSecButton.Location = new Point(307, 340);
            this.fotoSecButton.Size = new Size(128, 38);
            this.fotoSecButton.TabIndex = 20;
            this.fotoSecButton.Name = "fotoSecButton";
            this.fotoSecButton.Ikon = arackiralamaotomasyonu.IkonTuru.Fotograf;
            this.fotoSecButton.Text = "Fotoğraf seç";
            this.fotoSecButton.FlatStyle = FlatStyle.Flat;
            this.fotoSecButton.BackColor = Color.White;
            this.fotoSecButton.ForeColor = Color.FromArgb(15, 27, 45);
            this.fotoSecButton.FlatAppearance.BorderColor = Color.FromArgb(220, 229, 242);
            this.fotoSecButton.UseVisualStyleBackColor = false;
            this.fotoSecButton.Cursor = Cursors.Hand;
            this.Controls.Add(this.fotoSecButton);
            this.fotoSecButton.Click += new System.EventHandler(this.fotoSecButton_Click);
            this.fotoKaldirButton = new YuvarlakDugme();
            this.fotoKaldirButton.Location = new Point(440, 340);
            this.fotoKaldirButton.Size = new Size(142, 38);
            this.fotoKaldirButton.TabIndex = 21;
            this.fotoKaldirButton.Name = "fotoKaldirButton";
            this.fotoKaldirButton.Ikon = arackiralamaotomasyonu.IkonTuru.Sil;
            this.fotoKaldirButton.Text = "Yüklemeyi kaldır";
            this.fotoKaldirButton.FlatStyle = FlatStyle.Flat;
            this.fotoKaldirButton.BackColor = Color.White;
            this.fotoKaldirButton.ForeColor = Color.FromArgb(15, 27, 45);
            this.fotoKaldirButton.FlatAppearance.BorderColor = Color.FromArgb(220, 229, 242);
            this.fotoKaldirButton.UseVisualStyleBackColor = false;
            this.fotoKaldirButton.Cursor = Cursors.Hand;
            this.Controls.Add(this.fotoKaldirButton);
            this.fotoKaldirButton.Click += new System.EventHandler(this.fotoKaldirButton_Click);
            this.fotoDurum = new Label();
            this.fotoDurum.Location = new Point(592, 340);
            this.fotoDurum.Size = new Size(264, 38);
            this.fotoDurum.Name = "fotoDurum";
            this.fotoDurum.Text = "Hazır katalog görseli kullanılıyor.";
            this.fotoDurum.ForeColor = Color.FromArgb(15, 27, 45);
            this.fotoDurum.Font = new Font("Segoe UI", 9F);
            this.fotoDurum.TextAlign = ContentAlignment.MiddleLeft;
            this.Controls.Add(this.fotoDurum);
            this.bakimEtiket = new Label();
            this.bakimEtiket.Location = new Point(22, 388);
            this.bakimEtiket.Size = new Size(834, 24);
            this.bakimEtiket.Name = "bakimEtiket";
            this.bakimEtiket.Text = "Bakım / durum değişikliği gerekçesi";
            this.bakimEtiket.ForeColor = Color.FromArgb(15, 27, 45);
            this.bakimEtiket.Font = new Font("Segoe UI", 9F);
            this.bakimEtiket.TextAlign = ContentAlignment.MiddleLeft;
            this.Controls.Add(this.bakimEtiket);
            this.bakimNot = new TextBox();
            this.bakimNot.Location = new Point(22, 414);
            this.bakimNot.Size = new Size(834, 60);
            this.bakimNot.TabIndex = 22;
            this.bakimNot.Name = "bakimNot";
            this.bakimNot.Multiline = true;
            this.bakimNot.MaxLength = 500;
            this.bakimNot.ScrollBars = ScrollBars.Vertical;
            this.Controls.Add(this.bakimNot);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private Label baslik;
        private Label aciklama;
        private Label adTextEtiket;
        private TextBox adText;
        private Label plakaTextEtiket;
        private TextBox plakaText;
        private Label sinifComboEtiket;
        private ComboBox sinifCombo;
        private Label subeComboEtiket;
        private ComboBox subeCombo;
        private Label vitesComboEtiket;
        private ComboBox vitesCombo;
        private Label yakitComboEtiket;
        private ComboBox yakitCombo;
        private Label koltukSayiEtiket;
        private NumericUpDown koltukSayi;
        private Label gunlukUcretEtiket;
        private NumericUpDown gunlukUcret;
        private Label gorselComboEtiket;
        private ComboBox gorselCombo;
        private Label durumComboEtiket;
        private ComboBox durumCombo;
        private Label durumNot;
        private YuvarlakDugme geriButton;
        private YuvarlakDugme kaydetButton;
        private Label fotoEtiket;
        private YuvarlakDugme fotoSecButton;
        private YuvarlakDugme fotoKaldirButton;
        private Label fotoDurum;
        private Label bakimEtiket;
        private TextBox bakimNot;
    }
}
