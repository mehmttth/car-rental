using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace arackiralamaotomasyonu
{
    internal static class RentalDocuments
    {
        internal static string Summary(RentalDetails detaylar)
        {
            var r = detaylar.Rental;
            var satirlar = new List<string>
            {
                "REZERVASYON ÖZETİ  ·  " + r.Code, "",
                "Üye: " + detaylar.Member,
                "Kiralama türü: " + (r.IsCorporate ? "Kurumsal" : "Bireysel"),
                "Araç: " + r.VehicleName + " · " + r.Plate,
                "Şube: " + r.Branch,
                "Planlanan alış: " + FormTools.Date(r.Start),
                "Planlanan iade: " + FormTools.Date(r.End),
                "Durum: " + FormTools.RentalLabel(r.Status),
                "Fiilî teslim: " + FormTools.DateAndTime(r.PickedUpAt),
                "Fiilî iade: " + FormTools.DateAndTime(r.ReturnedAt),
                "Kiralama bedeli: " + FormTools.Money(r.Total),
                "Gecikme bedeli: " + FormTools.Money(RentalStore.EstimatedLateFee(r)),
                "Ödeme: " + RentalStore.PaymentLabel(r.Payment) + " · " + FormTools.Money(r.Collected),
                "Depozito: " + RentalStore.PaymentLabel(r.DepositState, true) + " · " + FormTools.Money(r.Deposit)
            };
            if (r.IsCorporate)
            {
                satirlar.Insert(4, "Şirket: " + detaylar.CompanyName);
                satirlar.Insert(5, "Vergi kimlik numarası: " + detaylar.TaxNumber);
            }
            if (r.PackageMonths > 0)
                satirlar.Add("Kurumsal paket: " + r.PackageMonths + " ay · " + FormTools.Money(r.PackageMonthlyRate) + " / ay");
            var indirim = Rental.DiscountFor(r.Start, r.End, r.DailyRate, r.WeekendDiscountPercent);
            if (indirim > 0) satirlar.Add("Kiralama bedeline uygulanan hafta sonu indirimi: " + FormTools.Money(indirim));

            foreach (var i in detaylar.Inspections)
            {
                satirlar.Add("");
                satirlar.Add(i.Returning ? "İADE TUTANAĞI" : "TESLİM TUTANAĞI");
                satirlar.Add(i.Odometer.ToString("N0", FormTools.Turkish) + " km · Yakıt %" + i.Fuel);
                satirlar.Add("Hasar: " + i.Damage);
                if (i.Note.Length > 0) satirlar.Add("Not: " + i.Note);
                satirlar.Add("Görevli: " + i.Operator + " · " + FormTools.DateAndTime(i.At));
            }
            return string.Join(Environment.NewLine, satirlar);
        }

        internal static void Print(Form sahip, RentalDetails detaylar)
        {
            using (var belge = new PrintDocument())
            using (var yaziTipi = new Font("Segoe UI", 10))
            using (var baslikYaziTipi = new Font("Segoe UI", 16, FontStyle.Bold))
            using (var iletisimKutusu = new PrintDialog { Document = belge, UseEXDialog = true })
            {
                belge.DocumentName = "DriveFlow - " + detaylar.Rental.Code;
                string remaining = Summary(detaylar);
                belge.BeginPrint += (gonderen, e) => remaining = Summary(detaylar);
                belge.PrintPage += (gonderen, e) =>
                {
                    var alan = e.MarginBounds;
                    if (alan.Width < 32 || alan.Height < 90) throw new InvalidOperationException("Yazdırma kenar boşluklarını küçültün.");
                    e.Graphics.DrawString("DriveFlow", baslikYaziTipi, Brushes.Black, alan.Left, alan.Top);
                    var govde = new RectangleF(alan.Left, alan.Top + 42, alan.Width, alan.Height - 42);
                    using (var bicim = new StringFormat { Trimming = StringTrimming.Word })
                    {
                        e.Graphics.MeasureString(remaining, yaziTipi, govde.Size, bicim, out int karakterler, out _);
                        if (karakterler == 0) throw new InvalidOperationException("Yazdırılabilir sayfa alanı yetersiz.");
                        e.Graphics.DrawString(remaining.Substring(0, karakterler), yaziTipi, Brushes.Black, govde, bicim);
                        remaining = remaining.Substring(karakterler).TrimStart('\r', '\n');
                        e.HasMorePages = remaining.Length > 0;
                    }
                };
                if (iletisimKutusu.ShowDialog(sahip) == DialogResult.OK) belge.Print();
            }
        }

        internal static void SaveCsv(Form sahip, string dosyaAdi, IEnumerable<string[]> tabloSatirlari)
        {
            using (var iletisimKutusu = new SaveFileDialog { Filter = "CSV tablosu|*.csv", FileName = dosyaAdi })
            {
                if (iletisimKutusu.ShowDialog(sahip) != DialogResult.OK) return;
                File.WriteAllLines(iletisimKutusu.FileName, tabloSatirlari.Select(satir => string.Join(";", satir.Select(CsvCell))), new UTF8Encoding(true));
            }
        }

        private static string CsvCell(string metin)
        {
            metin = metin ?? "";
            string ilk = metin.TrimStart();
            if (ilk.Length > 0 && "=+-@".IndexOf(ilk[0]) >= 0) metin = "'" + metin;
            return "\"" + metin.Replace("\"", "\"\"") + "\"";
        }
    }
}
