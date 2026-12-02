using System;
using System.Windows.Forms;

namespace arackiralamaotomasyonu
{
    public partial class KiralamaDetayFormu : Form
    {
        private readonly RentalDetails detaylar;
        private readonly WorkspacePages sayfalar;

        public KiralamaDetayFormu() { InitializeComponent(); }

        internal KiralamaDetayFormu(RentalDetails detaylar, WorkspacePages sayfalar) : this()
        {
            this.detaylar = detaylar;
            this.sayfalar = sayfalar;
            aciklama.Text = detaylar.Rental.Code + " · " + detaylar.Rental.VehicleName;
            ozet.Text = RentalDocuments.Summary(detaylar);
            foreach (var islem in detaylar.Events)
                FormTools.AddRow(gecmis, islem, FormTools.DateAndTime(islem.At), islem.Operator, islem.Action, islem.Note);
            gecmis.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            gecmis.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
        }

        private void yazdirButton_Click(object gonderen, EventArgs e) => FormTools.Run(this, () => RentalDocuments.Print(this, detaylar));
        private void geriButton_Click(object gonderen, EventArgs e) => sayfalar.Back();
    }
}
