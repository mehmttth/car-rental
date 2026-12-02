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
            Fill(subeCombo, RentalStore.Branches, aracKaydi?.Branch);
            Fill(vitesCombo, new[] { "Manuel", "Otomatik" }, aracKaydi?.Transmission);
            Fill(yakitCombo, new[] { "Benzin", "Dizel", "Hibrit", "Elektrik" }, aracKaydi?.Fuel);
            Fill(gorselCombo, new[] { "Görsel yok" }.Concat(RentalStore.PhotoNames).ToArray(), null);
            gorselCombo.SelectedIndex = (aracKaydi?.Photo ?? -1) + 1;
            Fill(durumCombo, Enum.GetValues(typeof(FleetStatus)).Cast<FleetStatus>().Select(FormTools.FleetLabel).ToArray(),
                FormTools.FleetLabel(aracKaydi?.Status ?? FleetStatus.Available));
            koltukSayi.Value = aracKaydi?.Seats ?? 5;
            gunlukUcret.Value = aracKaydi?.DailyRate ?? 1000;
            if (aracKaydi != null && depo.VehiclePhoto(aracKaydi.Id) != null) fotoDurum.Text = "Yüklenen fotoğraf kayıtlı.";
        }

        private static void Fill(ComboBox acilirKutu, string[] secenekler, string secili)
        {
            acilirKutu.Items.AddRange(secenekler);
            acilirKutu.SelectedIndex = Math.Max(0, Array.IndexOf(secenekler, secili));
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
