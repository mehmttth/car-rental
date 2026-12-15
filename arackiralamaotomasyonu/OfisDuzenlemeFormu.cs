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
            ClientSize = new Size(570, 500);
            AutoScroll = true;
            AutoScrollMinSize = ClientSize;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 10F);
            Text = ofis == null ? "Yeni ofis" : "Ofisi düzenle";

            Controls.Add(new Label
            {
                Text = Text, Location = new Point(22, 14), Size = new Size(520, 46),
                Font = new Font("Segoe UI", 25F, FontStyle.Bold), ForeColor = Tema.Murekkep, UseMnemonic = false
            });
            Controls.Add(new Label
            {
                Text = "Ofisin adını ve üyelere görünen iletişim bilgilerini düzenleyin.",
                Location = new Point(25, 62), Size = new Size(516, 22),
                Font = new Font("Segoe UI", 10F), ForeColor = Tema.Soluk, UseMnemonic = false
            });
            var ad = Alan("Ofis adı", ofis?.Name, 100, 100);
            var adres = Alan("Adres", ofis?.Address, 240, 168, true);
            var telefon = Alan("Telefon", ofis?.Phone, 40, 270);
            var saatler = Alan("Çalışma saatleri", ofis?.Hours, 100, 338);

            var geri = new YuvarlakDugme
            {
                Text = "Vazgeç", Location = new Point(24, 428), Size = new Size(128, 40), Cursor = Cursors.Hand,
                BackColor = Color.White, ForeColor = Tema.Murekkep, Ikon = IkonTuru.Geri, FlatStyle = FlatStyle.Flat
            };
            var kaydet = new YuvarlakDugme
            {
                Text = ofis == null ? "Ofisi ekle" : "Kaydet", Location = new Point(396, 428), Size = new Size(150, 40), Cursor = Cursors.Hand,
                BackColor = Tema.Mavi, ForeColor = Color.White, Ikon = IkonTuru.Kaydet
            };
            geri.FlatAppearance.BorderColor = Tema.Cizgi;
            geri.Click += (gonderen, e) => sayfalar.Back();
            kaydet.Click += (gonderen, e) => FormTools.Run(this, () =>
            {
                string bilgi = depo.SaveOffice(islemYapan, new Office
                {
                    Id = ofis?.Id ?? 0, Name = ad.Text, Address = adres.Text,
                    Phone = telefon.Text, Hours = saatler.Text
                });
                if (bilgi != null) FormTools.Inform(this, bilgi); // yeni ofisin personel hesabı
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
                Text = baslik, Location = new Point(24, y), Size = new Size(522, 20),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = Tema.Murekkep, UseMnemonic = false
            });
            var alan = new TextBox
            {
                AccessibleName = baslik, Text = deger ?? "", MaxLength = sinir, Multiline = birdenCokSatir,
                Location = new Point(24, y + 24), Size = new Size(522, birdenCokSatir ? 70 : 32)
            };
            Controls.Add(alan);
            return alan;
        }
    }
}
