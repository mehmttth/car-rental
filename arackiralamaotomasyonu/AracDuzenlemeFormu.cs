using System;
using System.Linq;
using System.Windows.Forms;

namespace arackiralamaotomasyonu
{
    public partial class AracDuzenlemeFormu : Form
    {
        private readonly RentalStore depo;
        private readonly Member yonetici;
        private readonly Vehicle aracKaydi;
        private readonly WorkspacePages sayfalar;
        private byte[] fotograf;
        private bool fotografiDegistir;

        public AracDuzenlemeFormu()
        {
            InitializeComponent();
            // Kaydırırken düğmelerin yarım çizilmesini önlemek için form kaydırıldıkça yeniden boyanır.
            Tema.CiftTamponla(this);
            Scroll += (gonderen, e) => Invalidate(true);
            MouseWheel += (gonderen, e) => Invalidate(true);
        }

        internal AracDuzenlemeFormu(RentalStore depo, Member yonetici, Vehicle aracKaydi, WorkspacePages sayfalar) : this()
        {
            this.depo = depo;
            this.yonetici = yonetici;
            this.aracKaydi = aracKaydi;
            this.sayfalar = sayfalar;
            baslik.Text = aracKaydi == null ? "Yeni araç ekle" : "Aracı düzenle";
            adText.Text = aracKaydi?.Name ?? "";
            plakaText.Text = aracKaydi?.Plate ?? "";
            Fill(sinifCombo, RentalStore.Categories, aracKaydi?.Category);
            var ofisAdlari = depo.Offices(yonetici.Id).Select(o => o.Name).ToArray();
            Fill(subeCombo, ofisAdlari, aracKaydi?.Branch);
            if (aracKaydi != null && !ofisAdlari.Contains(aracKaydi.Branch)) subeCombo.SelectedIndex = -1;
            if (ofisAdlari.Length == 0)
            {
                aciklama.Text = "Araç kaydetmek için önce Ofislerimiz ekranından bir ofis ekleyin.";
                kaydetButton.Enabled = false;
            }
            Fill(vitesCombo, new[] { "Manuel", "Otomatik" }, aracKaydi?.Transmission);
            Fill(yakitCombo, new[] { "Benzin", "Dizel", "Hibrit", "Elektrik" }, aracKaydi?.Fuel);
            Fill(gorselCombo, new[] { "Görsel yok" }.Concat(RentalStore.PhotoNames).ToArray(), null);
            gorselCombo.SelectedIndex = (aracKaydi?.Photo ?? -1) + 1;
            Fill(durumCombo, Enum.GetValues(typeof(FleetStatus)).Cast<FleetStatus>().Select(FormTools.FleetLabel).ToArray(),
                FormTools.FleetLabel(aracKaydi?.Status ?? FleetStatus.Available));
            koltukSayi.Value = aracKaydi?.Seats ?? 5;
            gunlukUcret.Value = aracKaydi?.DailyRate ?? 1000;
            aylik1.Value = aracKaydi?.MonthlyRate1To2 ?? 0;
            aylik3.Value = aracKaydi?.MonthlyRate3To4 ?? 0;
            aylik5.Value = aracKaydi?.MonthlyRate5To6 ?? 0;
            gunlukUcret.ValueChanged += (gonderen, e) => UpdateRateHint();
            UpdateRateHint();
            if (aracKaydi != null && depo.VehiclePhoto(aracKaydi.Id) != null) fotoDurum.Text = "Yüklenen fotoğraf kayıtlı.";
            if (yonetici.IsStaff) PersonelIcinKisitla();
        }

        /// <summary>
        /// Personel yalnız aracı bakıma alabilir veya kiralamaya açabilir; diğer alanlar salt okunur gösterilir.
        /// Aynı kural RentalStore.SaveVehicle içinde de uygulanır.
        /// </summary>
        private void PersonelIcinKisitla()
        {
            baslik.Text = "Araç durumunu değiştir";
            aciklama.Text = "Aracı bakıma alın veya kiralamaya açın. Diğer bilgileri yönetici değiştirir.";
            foreach (Control alan in new Control[] { adText, plakaText, sinifCombo, subeCombo, vitesCombo, yakitCombo, koltukSayi,
                gunlukUcret, aylik1, aylik3, aylik5, gorselCombo })
                alan.Enabled = false;
            fotoSecButton.Visible = fotoKaldirButton.Visible = false;
            // Arşiv seçeneği yöneticiye ait.
            while (durumCombo.Items.Count > 2) durumCombo.Items.RemoveAt(durumCombo.Items.Count - 1);
        }

        private void UpdateRateHint()
        {
            var gunluk = gunlukUcret.Value;
            tarifeIpucu.Text = "0 ise otomatik: " + string.Join(" · ",
                new[] { 1, 3, 5 }.Select(ay => (ay == 1 ? "1–2 ay " : ay == 3 ? "3–4 ay " : "5–6 ay ")
                    + FormTools.Money(Vehicle.SuggestedMonthlyRate(gunluk, ay))));
        }

        private static decimal? CustomRate(NumericUpDown input) => input.Value == 0 ? (decimal?)null : input.Value;

        private static void Fill(ComboBox acilirKutu, string[] secenekler, string secili)
        {
            acilirKutu.Items.AddRange(secenekler);
            acilirKutu.SelectedIndex = secenekler.Length == 0 ? -1 : Math.Max(0, Array.IndexOf(secenekler, secili));
        }

        private void kaydetButton_Click(object gonderen, EventArgs e)
        {
            FormTools.Run(this, () =>
            {
                depo.SaveVehicle(yonetici.Id, new Vehicle
                {
                    Id = aracKaydi?.Id ?? Guid.Empty, Name = adText.Text, Plate = plakaText.Text,
                    Category = sinifCombo.Text, Branch = subeCombo.Text, Transmission = vitesCombo.Text, Fuel = yakitCombo.Text,
                    Seats = (int)koltukSayi.Value, DailyRate = gunlukUcret.Value,
                    MonthlyRate1To2 = CustomRate(aylik1), MonthlyRate3To4 = CustomRate(aylik3), MonthlyRate5To6 = CustomRate(aylik5),
                    Photo = gorselCombo.SelectedIndex - 1, Status = (FleetStatus)durumCombo.SelectedIndex
                }, bakimNot.Text, fotograf, fotografiDegistir);
                sayfalar.Back();
            });
        }

        private void geriButton_Click(object gonderen, EventArgs e) => sayfalar.Back();

        private void fotoSecButton_Click(object gonderen, EventArgs e) => FormTools.Run(this, () =>
        {
            using (var iletisimKutusu = new OpenFileDialog { Filter = "Araç fotoğrafı|*.jpg;*.jpeg;*.png" })
            {
                if (iletisimKutusu.ShowDialog(this) != DialogResult.OK) return;
                fotograf = VehiclePhotos.ReadUpload(iletisimKutusu.FileName);
                fotografiDegistir = true;
                fotoDurum.Text = System.IO.Path.GetFileName(iletisimKutusu.FileName);
            }
        });

        private void fotoKaldirButton_Click(object gonderen, EventArgs e)
        {
            fotograf = null;
            fotografiDegistir = true;
            fotoDurum.Text = "Hazır katalog görseli kullanılacak.";
        }
    }
}
