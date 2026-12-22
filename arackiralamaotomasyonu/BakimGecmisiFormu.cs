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
            aciklama.Text = aracKaydi.Name + " · " + aracKaydi.Plate + " · Güncel durum  " + FormTools.FleetLabel(aracKaydi.Status);
            if (kayitlar.Count == 0)
            {
                gecmis.Visible = false;
                Controls.Add(new Label
                {
                    Bounds = gecmis.Bounds,
                    BackColor = System.Drawing.Color.White,
                    ForeColor = Tema.Murekkep,
                    TextAlign = System.Drawing.ContentAlignment.MiddleCenter,
                    Text = (aracKaydi.Status == FleetStatus.Maintenance
                        ? "Araç bakımda. Bakım başlangıcı ve gerekçesi kaydedilmemiş."
                        : "Bu araç için henüz bakım kaydı yok.") +
                        "\r\n\r\nBakım notu eklemek için filoya dönüp araç düzenleme ekranındaki\r\n“Bakım / durum değişikliği gerekçesi” alanını doldurun ve kaydedin."
                });
                return;
            }
            foreach (var islem in kayitlar)
                FormTools.AddRow(gecmis, islem, FormTools.DateAndTime(islem.At), islem.Operator, islem.Action, islem.Note);
            gecmis.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            gecmis.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
        }

        private void geriButton_Click(object gonderen, EventArgs e) => sayfalar.Back();
    }
}
