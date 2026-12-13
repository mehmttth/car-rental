using System;
using System.Drawing;
using System.Windows.Forms;

namespace arackiralamaotomasyonu
{
    internal sealed class OfisDuzenlemeFormu : Form
    {
        internal OfisDuzenlemeFormu(RentalStore depo, Guid islemYapan, WorkspacePages sayfalar, Office ofis)
        {
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(570, 415);
            AutoScroll = true;
            AutoScrollMinSize = ClientSize;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 10F);
            Text = ofis == null ? "Yeni ofis" : "Ofisi düzenle";

            Controls.Add(new Label
            {
                Text = Text, Location = new Point(24, 16), Size = new Size(516, 42),
                Font = new Font("Segoe UI", 22F, FontStyle.Bold), ForeColor = Tema.Murekkep
            });
            var ad = Alan("Ofis adı", ofis?.Name, 100, 70);
            var adres = Alan("Adres", ofis?.Address, 240, 134, true);
            var telefon = Alan("Telefon", ofis?.Phone, 40, 234);
            var saatler = Alan("Çalışma saatleri", ofis?.Hours, 100, 298);

            var geri = new YuvarlakDugme
            {
                Text = "Vazgeç", Location = new Point(24, 365), Size = new Size(128, 38),
                BackColor = Tema.BuzMavisi, ForeColor = Tema.Murekkep, Ikon = IkonTuru.Geri
            };
            var kaydet = new YuvarlakDugme
            {
                Text = "Kaydet", Location = new Point(410, 365), Size = new Size(130, 38),
                BackColor = Tema.Mavi, ForeColor = Color.White, Ikon = IkonTuru.Kaydet
            };
            geri.Click += (gonderen, e) => sayfalar.Back();
            kaydet.Click += (gonderen, e) => FormTools.Run(this, () =>
            {
                depo.SaveOffice(islemYapan, new Office
                {
                    Id = ofis?.Id ?? 0, Name = ad.Text, Address = adres.Text,
                    Phone = telefon.Text, Hours = saatler.Text
                });
                sayfalar.Back();
            });
            Controls.Add(geri);
            Controls.Add(kaydet);
            AcceptButton = kaydet;
            CancelButton = geri;
        }

        private TextBox Alan(string baslik, string deger, int sinir, int y, bool birdenCokSatir = false)
        {
            Controls.Add(new Label
            {
                Text = baslik, Location = new Point(24, y), Size = new Size(516, 20),
                ForeColor = Tema.Murekkep
            });
            var alan = new TextBox
            {
                AccessibleName = baslik, Text = deger ?? "", MaxLength = sinir, Multiline = birdenCokSatir,
                Location = new Point(24, y + 22), Size = new Size(516, birdenCokSatir ? 64 : 26)
            };
            if (birdenCokSatir) alan.ScrollBars = ScrollBars.Vertical;
            Controls.Add(alan);
            return alan;
        }
    }
}
