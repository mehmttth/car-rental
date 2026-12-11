using System;
using System.Linq;
using System.Windows.Forms;

namespace arackiralamaotomasyonu
{
    public partial class KiralamalarimFormu : Form
    {
        private readonly RentalStore depo;
        private readonly Member uye;
        private readonly WorkspacePages sayfalar;

        public KiralamalarimFormu()
        {
            InitializeComponent();
        }

        internal KiralamalarimFormu(RentalStore depo, Member uye, WorkspacePages sayfalar) : this()
        {
            this.depo = depo;
            this.uye = uye;
            this.sayfalar = sayfalar;
            durumCombo.Items.Add("Tüm durumlar");
            foreach (RentalStatus durum in Enum.GetValues(typeof(RentalStatus)))
                durumCombo.Items.Add(FormTools.RentalLabel(durum));
            durumCombo.SelectedIndexChanged -= durumCombo_SelectedIndexChanged;
            durumCombo.SelectedIndex = 0;
            durumCombo.SelectedIndexChanged += durumCombo_SelectedIndexChanged;
        }

        internal void RefreshPage()
        {
            FormTools.Run(this, () =>
            {
                var veri = depo.View(uye.Id);
                kiralamaGrid.Rows.Clear();
                foreach (var r in veri.Rentals.Where(r => r.MemberId == uye.Id).OrderByDescending(r => r.Start).ThenBy(r => r.VehicleName))
                {
                    if (durumCombo.SelectedIndex > 0 && (int)r.Status != durumCombo.SelectedIndex - 1) continue;
                    if (!FormTools.Matches(arama.Text, r.Code, r.Plate, r.VehicleName)) continue;
                    int gecikmeli = r.Status == RentalStatus.Active ? RentalStore.LateDays(r.End, DateTime.Today) : 0;
                    FormTools.AddRow(kiralamaGrid, r, r.Code, r.VehicleName + (r.IsCorporate ? " · Kurumsal" : ""), r.Start.ToString("dd.MM.yyyy"),
                        r.End.ToString("dd.MM.yyyy"), FormTools.Money(r.Total + RentalStore.EstimatedLateFee(r)),
                        gecikmeli > 0 ? gecikmeli + " gün gecikti" : FormTools.RentalLabel(r.Status));
                }
                sayacEtiket.Text = kiralamaGrid.Rows.Count == 0 ? "Bu görünümde kiralama kaydı yok."
                    : kiralamaGrid.Rows.Count + " kiralama kaydı";
                UpdateActions();
            });
        }

        private void UpdateActions()
        {
            var kiralama = FormTools.Selected<Rental>(kiralamaGrid);
            detayButton.Enabled = kiralama != null;
            iptalButton.Enabled = kiralama != null && (kiralama.Status == RentalStatus.Pending || kiralama.Status == RentalStatus.Approved);
            tarihButton.Enabled = kiralama != null && RentalStore.BlocksDates(kiralama.Status);
            tarihButton.Text = kiralama?.Status == RentalStatus.Active ? "Süreyi uzat" : "Tarihleri değiştir";
        }

        private void detayButton_Click(object gonderen, EventArgs e)
        {
            var kiralama = FormTools.Selected<Rental>(kiralamaGrid);
            if (kiralama == null) return;
            FormTools.Run(this, () => sayfalar.OpenDetail(new KiralamaDetayFormu(depo.GetDetails(uye.Id, kiralama.Id), sayfalar)));
        }

        private void iptalButton_Click(object gonderen, EventArgs e)
        {
            var kiralama = FormTools.Selected<Rental>(kiralamaGrid);
            if (kiralama != null) sayfalar.OpenDetail(new KiralamaGerekceFormu(depo, uye.Id, kiralama, RentalStatus.Cancelled, sayfalar));
        }

        private void tarihButton_Click(object gonderen, EventArgs e)
        {
            var kiralama = FormTools.Selected<Rental>(kiralamaGrid);
            if (kiralama != null) sayfalar.OpenDetail(new KiralamaTarihFormu(depo, uye.Id, kiralama, sayfalar));
        }
        private void filtre_Changed(object gonderen, EventArgs e) => RefreshPage();
        private void durumCombo_SelectedIndexChanged(object gonderen, EventArgs e) => RefreshPage();
        private void kiralamaGrid_SelectionChanged(object gonderen, EventArgs e) => UpdateActions();
        private void kiralamaGrid_CellDoubleClick(object gonderen, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) detayButton.PerformClick();
        }
        private void geriButton_Click(object gonderen, EventArgs e) => sayfalar.Back();
    }
}
