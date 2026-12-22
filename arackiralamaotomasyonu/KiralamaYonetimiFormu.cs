using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace arackiralamaotomasyonu
{
    public partial class KiralamaYonetimiFormu : Form
    {
        private readonly RentalStore depo;
        private readonly Member yonetici;
        private readonly WorkspacePages sayfalar;
        private Dictionary<Guid, string> uyeAdlari;

        public KiralamaYonetimiFormu()
        {
            InitializeComponent();
        }

        internal KiralamaYonetimiFormu(RentalStore depo, Member yonetici, WorkspacePages sayfalar) : this()
        {
            this.depo = depo;
            this.yonetici = yonetici;
            this.sayfalar = sayfalar;
            durumCombo.Items.Add("Tüm durumlar");
            foreach (RentalStatus durum in Enum.GetValues(typeof(RentalStatus)))
                durumCombo.Items.Add(FormTools.RentalLabel(durum));
            durumCombo.SelectedIndexChanged -= durumCombo_SelectedIndexChanged;
            durumCombo.SelectedIndex = 0;
            durumCombo.SelectedIndexChanged += durumCombo_SelectedIndexChanged;
        }

        private string MemberName(Guid kimlik) => uyeAdlari.TryGetValue(kimlik, out string ad) ? ad : "—";

        internal void ShowOverdue() => Filtrele(0, true);
        internal void ShowPending() => Filtrele((int)RentalStatus.Pending + 1, false);

        private void Filtrele(int durumSirasi, bool geciken)
        {
            durumCombo.SelectedIndexChanged -= durumCombo_SelectedIndexChanged;
            gecikenCheck.CheckedChanged -= filtre_Changed;
            arama.TextChanged -= filtre_Changed;
            durumCombo.SelectedIndex = durumSirasi;
            gecikenCheck.Checked = geciken;
            arama.Clear();
            arama.TextChanged += filtre_Changed;
            gecikenCheck.CheckedChanged += filtre_Changed;
            durumCombo.SelectedIndexChanged += durumCombo_SelectedIndexChanged;
        }

        internal void RefreshPage()
        {
            FormTools.Run(this, () =>
            {
                var veri = depo.View(yonetici.Id);
                // Yenilemeden sonra seçili kiralama ve kaydırma konumu korunur.
                var secili = FormTools.Selected<Rental>(kiralamaGrid)?.Id;
                int ilkSatir = kiralamaGrid.FirstDisplayedScrollingRowIndex;
                uyeAdlari = veri.Members.ToDictionary(m => m.Id, m => m.Name);
                kiralamaGrid.Rows.Clear();
                foreach (var r in veri.Rentals.OrderBy(r => r.Status == RentalStatus.Pending ? 0 : 1)
                    .ThenByDescending(r => r.Start).ThenBy(r => r.VehicleName))
                {
                    if (durumCombo.SelectedIndex > 0 && (int)r.Status != durumCombo.SelectedIndex - 1) continue;
                    int gecikmeli = r.Status == RentalStatus.Active ? RentalStore.LateDays(r.End, DateTime.Today) : 0;
                    if (gecikenCheck.Checked && gecikmeli == 0) continue;
                    if (!FormTools.Matches(arama.Text, r.Code, r.Plate, r.VehicleName, MemberName(r.MemberId))) continue;
                    FormTools.AddRow(kiralamaGrid, r, r.Code, MemberName(r.MemberId), r.VehicleName,
                        r.Start.ToString("dd.MM.yyyy"), r.End.ToString("dd.MM.yyyy"),
                        FormTools.Money(r.Total + RentalStore.EstimatedLateFee(r)),
                        gecikmeli > 0 ? gecikmeli + " gün gecikti" : FormTools.RentalLabel(r.Status));
                }
                foreach (DataGridViewRow satir in kiralamaGrid.Rows)
                    if (secili != null && ((Rental)satir.Tag).Id == secili)
                    {
                        kiralamaGrid.CurrentCell = satir.Cells[0];
                        if (ilkSatir >= 0 && ilkSatir < kiralamaGrid.Rows.Count) kiralamaGrid.FirstDisplayedScrollingRowIndex = ilkSatir;
                        break;
                    }
                sayacEtiket.Text = kiralamaGrid.Rows.Count == 0 ? "Bu görünümde kiralama kaydı yok."
                    : kiralamaGrid.Rows.Count + " kiralama kaydı";
                UpdateActions();
            });
        }

        private void UpdateActions()
        {
            var kiralama = FormTools.Selected<Rental>(kiralamaGrid);
            bool bekleyen = kiralama?.Status == RentalStatus.Pending;
            bool onaylanan = kiralama?.Status == RentalStatus.Approved;
            detayButton.Enabled = kiralama != null;
            onayButton.Enabled = bekleyen && kiralama.End > DateTime.Today;
            retButton.Enabled = bekleyen;
            teslimButton.Enabled = onaylanan && kiralama.Start <= DateTime.Today && kiralama.End > DateTime.Today;
            iadeButton.Enabled = kiralama?.Status == RentalStatus.Active;
            iptalButton.Enabled = bekleyen || onaylanan;
            odemeButton.Enabled = kiralama != null;
        }

        private void detayButton_Click(object gonderen, EventArgs e)
        {
            var kiralama = FormTools.Selected<Rental>(kiralamaGrid);
            if (kiralama == null) return;
            FormTools.Run(this, () => sayfalar.OpenDetail(new KiralamaDetayFormu(depo.GetDetails(yonetici.Id, kiralama.Id), sayfalar)));
        }

        private void onayButton_Click(object gonderen, EventArgs e)
        {
            var kiralama = FormTools.Selected<Rental>(kiralamaGrid);
            if (kiralama == null || !FormTools.Confirm(this, kiralama.Code + " · " + kiralama.VehicleName + "\n" +
                MemberName(kiralama.MemberId) + " için bu talep onaylansın mı?")) return;
            FormTools.Run(this, () =>
            {
                depo.ChangeRental(yonetici.Id, kiralama.Id, RentalStatus.Approved);
                RefreshPage();
                sayfalar.NotifyRefreshed();
            });
        }
        private void retButton_Click(object gonderen, EventArgs e) => OpenReason(RentalStatus.Rejected);
        private void teslimButton_Click(object gonderen, EventArgs e) => OpenInspection(false);
        private void iadeButton_Click(object gonderen, EventArgs e) => OpenInspection(true);
        private void iptalButton_Click(object gonderen, EventArgs e) => OpenReason(RentalStatus.Cancelled);

        private void OpenReason(RentalStatus durum)
        {
            var kiralama = FormTools.Selected<Rental>(kiralamaGrid);
            if (kiralama != null) sayfalar.OpenDetail(new KiralamaGerekceFormu(depo, yonetici.Id, kiralama, durum, sayfalar));
        }

        private void OpenInspection(bool iadeMi)
        {
            var kiralama = FormTools.Selected<Rental>(kiralamaGrid);
            if (kiralama != null) FormTools.Run(this, () => sayfalar.OpenDetail(
                new AracKontrolFormu(depo, yonetici.Id, depo.GetDetails(yonetici.Id, kiralama.Id), iadeMi, sayfalar)));
        }

        private void odemeButton_Click(object gonderen, EventArgs e)
        {
            var kiralama = FormTools.Selected<Rental>(kiralamaGrid);
            if (kiralama != null) sayfalar.OpenDetail(new OdemeFormu(depo, yonetici.Id, kiralama, sayfalar));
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
