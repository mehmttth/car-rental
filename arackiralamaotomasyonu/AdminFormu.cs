using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace arackiralamaotomasyonu
{
    public partial class AdminFormu : Form
    {
        private readonly RentalStore depo;
        private readonly Member yonetici;
        private readonly WorkspacePages sayfalar;
        private readonly Action cikisYap;
        private bool girisOynadi;
        private TextAnnotation dolulukMetni;

        public AdminFormu()
        {
            InitializeComponent();
        }

        internal AdminFormu(RentalStore depo, Member yonetici, WorkspacePages sayfalar, Action cikisYap) : this()
        {
            this.depo = depo;
            this.yonetici = yonetici;
            this.sayfalar = sayfalar;
            this.cikisYap = cikisYap;
            GrafikleriHazirla();
            if (yonetici.IsStaff)
            {
                // Personel paneli: üyeler ve raporlar yok; özet kendi ofisine göre hesaplanır.
                uyeButton.Visible = raporButton.Visible = false;
                ofislerButton.Location = uyeButton.Location;
                Text = "DriveFlow | Personel Paneli";
                rolEtiket.Text = "Personel paneli";
                anasayfaButton.Text = baslik.Text = "Ofis özeti";
                uyeEtiket.Text = "Bugün alınacak";
                uyeAciklama.Text = "Teslimi bugün yapılacak onaylı kiralamalar";
                sayfalar.AttachMenu(this, menuPanel, anasayfaButton, (WorkspacePage.Fleet, filoButton),
                    (WorkspacePage.RentalManagement, kiralamaButton), (WorkspacePage.Offices, ofislerButton));
            }
            else sayfalar.AttachMenu(this, menuPanel, anasayfaButton, (WorkspacePage.Fleet, filoButton),
                (WorkspacePage.RentalManagement, kiralamaButton), (WorkspacePage.Members, uyeButton),
                (WorkspacePage.Reports, raporButton), (WorkspacePage.Offices, ofislerButton));
        }

        internal void RefreshPage()
        {
            FormTools.Run(this, () =>
            {
                var veri = depo.View(yonetici.Id);
                var iadeEdilenler = veri.Rentals.Where(r => r.Status == RentalStatus.Returned).ToList();
                int geciken = veri.Rentals.Count(r => r.Status == RentalStatus.Active && RentalStore.LateDays(r.End, DateTime.Today) > 0);
                Motion.CountUp(filoDeger, veri.Vehicles.Count(v => v.Status != FleetStatus.Archived));
                Motion.CountUp(bekleyenDeger, veri.Rentals.Count(r => r.Status == RentalStatus.Pending));
                Motion.CountUp(teslimDeger, veri.Rentals.Count(r => r.Status == RentalStatus.Active));
                if (yonetici.IsStaff)
                {
                    string ofis = veri.Offices.FirstOrDefault(o => o.Id == yonetici.OfficeId)?.Name ?? "";
                    aciklama.Text = ofis + " ofisinin filosunu ve kiralamalarını takip edin.";
                    Motion.CountUp(uyeDeger, veri.Rentals.Count(r => r.Status == RentalStatus.Approved
                        && r.Start <= DateTime.Today && r.End > DateTime.Today));
                }
                else Motion.CountUp(uyeDeger, veri.Members.Count(m => m.IsCustomer && !m.Disabled));
                Motion.CountUp(iadeDeger, iadeEdilenler.Count);
                Motion.CountUp(tutarDeger, iadeEdilenler.Sum(r => r.Total + r.LateFee), FormTools.Money, 900);
                takipMetin.Text = geciken == 0 ? "İadesi geciken araç yok."
                    : geciken + " aracın planlanan iade tarihi geçti.";
                GelirGrafiginiDoldur(iadeEdilenler, !girisOynadi);
                FiloGrafiginiDoldur(veri);
                girisOynadi = true;
            });
        }

        private void GrafikleriHazirla()
        {
            Tema.GrafikHazirla(gelirGrafik);
            var gelir = new Series("gelir")
            {
                ChartType = SeriesChartType.Column, Color = Tema.Mavi, IsValueShownAsLabel = false,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold), LabelForeColor = Tema.Lacivert
            };
            gelir["PointWidth"] = "0.55";
            gelirGrafik.Series.Add(gelir);
            var eksen = gelirGrafik.ChartAreas[0];
            eksen.AxisY.LabelStyle.Format = "₺#,0 b";

            Tema.GrafikHazirla(filoGrafik);
            var alan = filoGrafik.ChartAreas[0];
            alan.Position = new ElementPosition(0, 0, 100, 80);
            var filo = new Series("filo") { ChartType = SeriesChartType.Doughnut, IsValueShownAsLabel = false };
            filo["DoughnutRadius"] = "38";
            filo["PieStartAngle"] = "270";
            filo["PieLineColor"] = "White";
            filo.BorderColor = Color.White;
            filo.BorderWidth = 2;
            filoGrafik.Series.Add(filo);
            var aciklama = new Legend("aciklama")
            {
                Docking = Docking.Bottom, Alignment = StringAlignment.Center, BackColor = Color.White,
                Font = new Font("Segoe UI", 9F), ForeColor = Tema.Murekkep, LegendStyle = LegendStyle.Row
            };
            filoGrafik.Legends.Add(aciklama);
            dolulukMetni = new TextAnnotation
            {
                X = 30, Y = 28, Width = 40, Height = 24, Alignment = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 15F, FontStyle.Bold), ForeColor = Tema.Lacivert, Text = "%0"
            };
            filoGrafik.Annotations.Add(dolulukMetni);
        }

        private void GelirGrafiginiDoldur(List<Rental> iadeEdilenler, bool canlandir)
        {
            var buAy = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            var aylar = Enumerable.Range(0, 6).Select(i => buAy.AddMonths(i - 5)).ToList();
            var tutarlar = aylar.Select(ay => (double)iadeEdilenler
                .Where(r => { var tarih = r.ReturnedAt ?? r.End; return tarih.Year == ay.Year && tarih.Month == ay.Month; })
                .Sum(r => r.Total + r.LateFee) / 1000.0).ToList();

            // Eksen 4 eşit adıma bölünür; adım 25'in katına yuvarlanır ki etiketler düzgün sayılar olsun.
            double adim = Math.Max(25, Math.Ceiling(tutarlar.Max() * 1.1 / 4 / 25) * 25);
            var eksen = gelirGrafik.ChartAreas[0].AxisY;
            eksen.Minimum = 0;
            eksen.Maximum = adim * 4;
            eksen.Interval = adim;

            var seri = gelirGrafik.Series["gelir"];
            seri.Points.Clear();
            for (int i = 0; i < aylar.Count; i++)
            {
                int nokta = seri.Points.AddXY(aylar[i].ToString("MMM", FormTools.Turkish), canlandir ? 0 : tutarlar[i]);
                seri.Points[nokta].Label = tutarlar[i] > 0 ? "₺" + Math.Round(tutarlar[i]).ToString("#,0", FormTools.Turkish) + " b" : "";
                seri.Points[nokta].Color = i == aylar.Count - 1 ? Tema.AcikMavi : Tema.Mavi;
            }
            if (!canlandir) return;
            Motion.Animate(gelirGrafik, gelirGrafik, 700, v =>
            {
                for (int i = 0; i < tutarlar.Count; i++) seri.Points[i].YValues[0] = tutarlar[i] * v;
                gelirGrafik.Invalidate();
            }, bekleme: 150);
        }

        private void FiloGrafiginiDoldur(RentalData veri)
        {
            var araclar = veri.Vehicles.Where(v => v.Status != FleetStatus.Archived).ToList();
            var kiradakiler = new HashSet<Guid>(veri.Rentals.Where(r => r.Status == RentalStatus.Active).Select(r => r.VehicleId));
            int bakimda = araclar.Count(v => v.Status == FleetStatus.Maintenance);
            int kirada = araclar.Count(v => v.Status != FleetStatus.Maintenance && kiradakiler.Contains(v.Id));
            int musait = araclar.Count - bakimda - kirada;

            var seri = filoGrafik.Series["filo"];
            seri.Points.Clear();
            void Ekle(string ad, int sayi, Color renk)
            {
                int nokta = seri.Points.AddY(Math.Max(sayi, 0));
                seri.Points[nokta].Color = renk;
                seri.Points[nokta].LegendText = ad + "  " + sayi;
            }
            Ekle("Müsait", musait, Tema.Mavi);
            Ekle("Kirada", kirada, Tema.Lacivert);
            Ekle("Bakımda", bakimda, Tema.Kehribar);
            int doluluk = araclar.Count == 0 ? 0 : (int)Math.Round(kirada * 100.0 / araclar.Count);
            dolulukMetni.Text = "%" + doluluk + "\ndoluluk";
        }

        private void anasayfaButton_Click(object gonderen, EventArgs e) => sayfalar.GoTo(WorkspacePage.Home);
        private void filoButton_Click(object gonderen, EventArgs e) => sayfalar.GoTo(WorkspacePage.Fleet);
        private void kiralamaButton_Click(object gonderen, EventArgs e) => sayfalar.GoTo(WorkspacePage.RentalManagement);
        private void uyeButton_Click(object gonderen, EventArgs e) => sayfalar.GoTo(WorkspacePage.Members);
        private void ofislerButton_Click(object gonderen, EventArgs e) => sayfalar.GoTo(WorkspacePage.Offices);
        private void raporButton_Click(object gonderen, EventArgs e) => sayfalar.GoTo(WorkspacePage.Reports);
        private void gecikenButton_Click(object gonderen, EventArgs e) =>
            sayfalar.GoTo(WorkspacePage.RentalManagement, f => ((KiralamaYonetimiFormu)f).ShowOverdue());
        private void cikisButton_Click(object gonderen, EventArgs e) => cikisYap();
    }
}
