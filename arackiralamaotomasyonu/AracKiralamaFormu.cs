using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace arackiralamaotomasyonu
{
    public partial class AracKiralamaFormu : Form
    {
        private readonly RentalStore depo;
        private readonly Member uye;
        private Vehicle aracKaydi;
        private List<Rental> rezervasyonlar;
        private DateTime gunlukIade;
        private bool tarihAyarlaniyor;
        private short PaketAy => (short)Math.Max(0, tarifeCombo.SelectedIndex);
        private readonly WorkspacePages sayfalar;

        public AracKiralamaFormu()
        {
            InitializeComponent();
        }

        internal AracKiralamaFormu(RentalStore depo, Member uye, Vehicle aracKaydi, DateTime alisGunu, DateTime iadeTarihi, WorkspacePages sayfalar) : this()
        {
            this.depo = depo;
            this.uye = uye;
            this.aracKaydi = aracKaydi;
            this.sayfalar = sayfalar;
            var yuklenenGorsel = VehiclePhotos.Decode(depo.VehiclePhoto(aracKaydi.Id));
            if (yuklenenGorsel != null) Disposed += (gonderen, e) => yuklenenGorsel.Dispose();
            aracGorsel.Image = yuklenenGorsel ?? FormTools.VehicleImage(aracKaydi.Photo);
            aracAd.Text = aracKaydi.Name;
            aracBilgi.Text = FormTools.VehicleSpec(aracKaydi);
            plakaEtiket.Text = "Plaka  " + aracKaydi.Plate;
            subeEtiket.Text = aracKaydi.Branch;
            ucretEtiket.Text = FormTools.Money(aracKaydi.DailyRate) + " / gün";
            tarihAyarlaniyor = true;
            tarifeCombo.Items.Add("Günlük kiralama");
            for (int ay = 1; ay <= Rental.MaxPackageMonths; ay++) tarifeCombo.Items.Add(ay + " aylık paket");
            tarifeCombo.SelectedIndex = 0;
            var baslangicTarihi = alisGunu < DateTime.Today ? DateTime.Today : alisGunu;
            alisTarih.MinDate = DateTime.Today;
            alisTarih.MaxDate = DateTime.Today.AddYears(2);
            alisTarih.Value = baslangicTarihi;
            iadeTarih.MinDate = baslangicTarihi.AddDays(1);
            iadeTarih.Value = iadeTarihi <= baslangicTarihi ? baslangicTarihi.AddDays(1) : iadeTarihi;
            gunlukIade = iadeTarih.Value.Date;
            tarihAyarlaniyor = false;
            talepButton.Enabled = false;
            RefreshAvailability();
        }

        private void RefreshAvailability()
        {
            FormTools.Run(this, () =>
            {
                var veri = depo.View(uye.Id);
                var guncel = veri.Vehicles.FirstOrDefault(v => v.Id == aracKaydi.Id);
                rezervasyonlar = guncel == null ? null : veri.Rentals;
                if (guncel != null)
                {
                    aracKaydi = guncel;
                    subeEtiket.Text = guncel.Branch;
                }
                RenderMonthlyRates();
                Quote();
            });
        }

        private void RenderMonthlyRates()
        {
            var kisa = aracKaydi.MonthlyRateFor(1);
            var orta = aracKaydi.MonthlyRateFor(3);
            var uzun = aracKaydi.MonthlyRateFor(5);
            kisaFiyat.Text = FormTools.Money(kisa) + " / ay";
            ortaFiyat.Text = FormTools.Money(orta) + " / ay";
            uzunFiyat.Text = FormTools.Money(uzun) + " / ay";

            bool uzunDahaUygun = uzun <= orta;
            decimal avantaj = kisa - Math.Min(orta, uzun);
            ortaFiyat.ForeColor = avantaj > 0 && !uzunDahaUygun ? Tema.KoyuMavi : Tema.Murekkep;
            uzunFiyat.ForeColor = avantaj > 0 && uzunDahaUygun ? Tema.KoyuMavi : Tema.Murekkep;
            paketAvantaji.Text = avantaj > 0
                ? (uzunDahaUygun ? "5–6" : "3–4") + " ayda aylık " + FormTools.Money(avantaj) + " daha az · 1–2 ay tarifesine göre"
                : "";
        }

        private void Quote()
        {
            if (aracKaydi == null) return;
            var ilkDeger = alisTarih.Value.Date;
            var varis = iadeTarih.Value.Date;
            int gunler = (varis - ilkDeger).Days;
            bool bos = rezervasyonlar != null && RentalStore.IsFree(aracKaydi, rezervasyonlar, ilkDeger, varis);
            short ay = PaketAy;
            bool gecerliSure = ay > 0 ? Rental.PackageTerm(ilkDeger, varis) == ay : gunler >= 1 && gunler <= 60;
            talepButton.Enabled = bos && gecerliSure;
            if (ay > 0)
            {
                decimal aylik = aracKaydi.MonthlyRateFor(ay);
                ucretEtiket.Text = FormTools.Money(aylik) + " / ay";
                toplamEtiket.Text = ay + " ay  ·  Toplam " + FormTools.Money(ay * aylik);
                decimal avantaj = (aracKaydi.MonthlyRateFor(1) - aylik) * ay;
                kampanyaEtiket.Text = avantaj > 0 ? "1–2 ay tarifesine göre toplam avantaj " + FormTools.Money(avantaj) : "";
            }
            else
            {
                var indirim = Rental.DiscountFor(ilkDeger, varis, aracKaydi.DailyRate, RentalStore.WeekendCampaignPercent);
                ucretEtiket.Text = FormTools.Money(aracKaydi.DailyRate) + " / gün";
                toplamEtiket.Text = gunler + " gün  ·  Toplam " + FormTools.Money(gunler * aracKaydi.DailyRate - indirim);
                kampanyaEtiket.Text = indirim > 0
                    ? "Hafta sonu indirimi · " + FormTools.Money(indirim)
                    : "Cumartesi ve pazar günleri %" + RentalStore.WeekendCampaignPercent + " indirim";
            }
            durumEtiket.Text = aracKaydi.Status != FleetStatus.Available ? FormTools.FleetLabel(aracKaydi.Status)
                : !gecerliSure ? "Günlük kiralama 1–60 gün, aylık paket 1–6 ay olabilir."
                : bos ? "Seçilen tarihlerde müsait" : "Bu tarihler dolu. Başka tarih seçebilirsiniz.";
        }

        private void talepButton_Click(object gonderen, EventArgs e)
        {
            Rental olusturulan = null;
            FormTools.Run(this, () =>
            {
                short ay = PaketAy;
                decimal fiyat = ay > 0 ? aracKaydi.MonthlyRateFor(ay) : aracKaydi.DailyRate;
                olusturulan = depo.Reserve(uye.Id, aracKaydi.Id, alisTarih.Value, iadeTarih.Value, fiyat, ay);
            });
            if (olusturulan == null)
            {
                RefreshAvailability();
                return;
            }
            FormTools.Inform(this, "Talebiniz kaydedildi.\nKiralama kodu " + olusturulan.Code + "\nYönetici onayı bekleniyor.");
            sayfalar.Back();
            sayfalar.GoTo(WorkspacePage.MyRentals);
        }

        private void alisTarih_ValueChanged(object gonderen, EventArgs e) => UpdateRentalDates();
        private void tarifeCombo_SelectedIndexChanged(object gonderen, EventArgs e) => UpdateRentalDates();

        private void UpdateRentalDates()
        {
            if (aracKaydi == null || tarihAyarlaniyor) return;
            tarihAyarlaniyor = true;
            try
            {
                var alis = alisTarih.Value.Date;
                var enErkenIade = alis.AddDays(1);
                iadeTarih.MinDate = enErkenIade;
                short ay = PaketAy;
                if (ay == 0 && gunlukIade < enErkenIade) gunlukIade = enErkenIade;
                iadeTarih.Value = ay > 0 ? alis.AddMonths(ay) : gunlukIade;
                iadeTarih.Enabled = ay == 0;
            }
            finally { tarihAyarlaniyor = false; }
            Quote();
        }

        private void iadeTarih_ValueChanged(object gonderen, EventArgs e)
        {
            if (tarihAyarlaniyor) return;
            if (PaketAy == 0) gunlukIade = iadeTarih.Value.Date;
            Quote();
        }
        private void geriButton_Click(object gonderen, EventArgs e) => sayfalar.Back();
    }
}
