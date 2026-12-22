using System;
using System.Linq;
using System.Windows.Forms;

namespace arackiralamaotomasyonu
{
    public partial class FiloYonetimiFormu : Form
    {
        private readonly RentalStore depo;
        private readonly Member yonetici;
        private readonly WorkspacePages sayfalar;

        public FiloYonetimiFormu()
        {
            InitializeComponent();
        }

        internal FiloYonetimiFormu(RentalStore depo, Member yonetici, WorkspacePages sayfalar) : this()
        {
            this.depo = depo;
            this.yonetici = yonetici;
            this.sayfalar = sayfalar;
            // Personel araç ekleyemez; mevcut araçların yalnız durumunu ve bakım notunu değiştirir.
            ekleButton.Visible = !yonetici.IsStaff;
            if (yonetici.IsStaff)
            {
                duzenleButton.Text = "Durumu değiştir";
                aciklama.Text = "Ofisinizdeki araçları bakıma alın veya yeniden kiralamaya açın.";
                duzenleButton.Left = ekleButton.Left;
                bakimButton.Left = duzenleButton.Right + 12;
            }
        }

        internal void RefreshPage()
        {
            FormTools.Run(this, () =>
            {
                var veri = depo.View(yonetici.Id);
                var seciliId = FormTools.Selected<Vehicle>(filoGrid)?.Id;
                int ilkSatir = filoGrid.FirstDisplayedScrollingRowIndex;
                filoGrid.Rows.Clear();
                foreach (var otomobil in veri.Vehicles.OrderBy(v => v.Status).ThenBy(v => v.Name))
                {
                    FormTools.AddRow(filoGrid, otomobil, otomobil.Name, otomobil.Plate, otomobil.Category, otomobil.Branch,
                        FormTools.Money(otomobil.DailyRate), FormTools.FleetLabel(otomobil.Status));
                }
                var secili = filoGrid.Rows.Cast<DataGridViewRow>()
                    .FirstOrDefault(satir => ((Vehicle)satir.Tag).Id == seciliId);
                if (secili != null)
                {
                    if (ilkSatir >= 0 && ilkSatir < filoGrid.Rows.Count)
                        filoGrid.FirstDisplayedScrollingRowIndex = ilkSatir;
                    // Durum değişince araç farklı bir satıra sıralanabilir.
                    filoGrid.CurrentCell = secili.Cells[0];
                }
                UpdateActions();
            });
        }

        private void EditVehicle(Vehicle aracKaydi)
        {
            FormTools.Run(this, () => sayfalar.OpenDetail(new AracDuzenlemeFormu(depo, yonetici, aracKaydi, sayfalar)));
        }

        private void ekleButton_Click(object gonderen, EventArgs e) => EditVehicle(null);

        private void duzenleButton_Click(object gonderen, EventArgs e)
        {
            var aracKaydi = FormTools.Selected<Vehicle>(filoGrid);
            if (aracKaydi != null) EditVehicle(aracKaydi);
        }

        private void filoGrid_SelectionChanged(object gonderen, EventArgs e)
        {
            UpdateActions();
        }

        private void UpdateActions() => bakimButton.Enabled = duzenleButton.Enabled = FormTools.Selected<Vehicle>(filoGrid) != null;

        private void bakimButton_Click(object gonderen, EventArgs e)
        {
            var aracKaydi = FormTools.Selected<Vehicle>(filoGrid);
            if (aracKaydi != null) FormTools.Run(this, () => sayfalar.OpenDetail(new BakimGecmisiFormu(aracKaydi,
                depo.GetMaintenance(yonetici.Id, aracKaydi.Id), sayfalar)));
        }

        private void filoGrid_CellDoubleClick(object gonderen, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) duzenleButton.PerformClick();
        }

        private void geriButton_Click(object gonderen, EventArgs e) => sayfalar.Back();
    }
}
