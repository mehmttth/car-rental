using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace arackiralamaotomasyonu
{
    public partial class BakimGecmisiFormu : Form
    {
        private readonly WorkspacePages sayfalar;

        public BakimGecmisiFormu() { InitializeComponent(); }

        internal BakimGecmisiFormu(Vehicle aracKaydi, List<OperationEvent> kayitlar, WorkspacePages sayfalar) : this()
        {
            this.sayfalar = sayfalar;
            aciklama.Text = aracKaydi.Name + " · " + aracKaydi.Plate + (kayitlar.Count == 0 ? " · Henüz bakım kaydı yok." : "");
            foreach (var islem in kayitlar)
                FormTools.AddRow(gecmis, islem, FormTools.DateAndTime(islem.At), islem.Operator, islem.Action, islem.Note);
            gecmis.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            gecmis.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
        }

        private void geriButton_Click(object gonderen, EventArgs e) => sayfalar.Back();
    }
}
