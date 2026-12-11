using System;
using System.Collections.Generic;
using System.Drawing;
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
        private bool kurumsalAlanAcik = true;
        private short PaketAy => kiralamaTuru.SelectedIndex == 1 ? (short)Math.Max(0, kurumsalTarife.SelectedIndex) : (short)0;
        private readonly WorkspacePages sayfalar;

        public AracKiralamaFormu()
        {
            InitializeComponent();
            UpdateCorporateLayout(false);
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
            tarihAyarlaniyor = true;
            var baslangicTarihi = alisGunu < DateTime.Today ? DateTime.Today : alisGunu;
            alisTarih.MinDate = DateTime.Today;
            alisTarih.MaxDate = DateTime.Today.AddYears(2);
            alisTarih.Value = baslangicTarihi;
            iadeTarih.MinDate = baslangicTarihi.AddDays(1);
            iadeTarih.Value = iadeTarihi <= baslangicTarihi ? baslangicTarihi.AddDays(1) : iadeTarihi;
            gunlukIade = iadeTarih.Value.Date;
            kurumsalTarife.Items.Add("Günlük kiralama");
            for (int ay = 1; ay <= Rental.MaxPackageMonths; ay++) kurumsalTarife.Items.Add(ay + " aylık paket");
            kurumsalTarife.SelectedIndex = 0;
            kiralamaTuru.SelectedIndex = 0;
            tarihAyarlaniyor = false;
            talepButton.Enabled = false;
            RefreshAvailability();
        }

        private void RefreshAvailability()
        {
            FormTools.Run(this, () =>
            {
                var veri = depo.View(uye.Id);
                var guncelArac = veri.Vehicles.FirstOrDefault(arac => arac.Id == aracKaydi.Id);
                if (guncelArac != null) aracKaydi = guncelArac;
                rezervasyonlar = guncelArac == null ? null : veri.Rentals;
                UpdateMonthlyPreview();
                Quote();
            });
        }

        private void UpdateMonthlyPreview()
        {
            decimal kisaTarife = aracKaydi.MonthlyRateFor(1);
            decimal ortaTarife = aracKaydi.MonthlyRateFor(3);
            decimal uzunTarife = aracKaydi.MonthlyRateFor(5);
            paketKisaFiyat.Text = FormTools.Money(kisaTarife) + " / ay";
            paketOrtaFiyat.Text = FormTools.Money(ortaTarife) + " / ay";
            paketUzunFiyat.Text = FormTools.Money(uzunTarife) + " / ay";

            bool uzunEnUygun = uzunTarife <= ortaTarife;
            decimal avantaj = kisaTarife - Math.Min(ortaTarife, uzunTarife);
            paketOrtaFiyat.ForeColor = avantaj > 0 && !uzunEnUygun ? Tema.KoyuMavi : Tema.Murekkep;
            paketUzunFiyat.ForeColor = avantaj > 0 && uzunEnUygun ? Tema.KoyuMavi : Tema.Murekkep;
            paketAvantaji.Text = avantaj > 0
                ? (uzunEnUygun ? "5–6" : "3–4") + " ayda aylık " + FormTools.Money(avantaj) + " daha az · 1–2 ay tarifesine göre"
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
                var aylikUcret = aracKaydi.MonthlyRateFor(ay);
                ucretEtiket.Text = FormTools.Money(aylikUcret) + " / ay";
                toplamEtiket.Text = ay + " ay  ·  Toplam " + FormTools.Money(ay * aylikUcret);
                decimal toplamAvantaj = (aracKaydi.MonthlyRateFor(1) - aylikUcret) * ay;
                kampanyaEtiket.Text = toplamAvantaj > 0
                    ? "1–2 ay tarifesine göre toplam avantaj " + FormTools.Money(toplamAvantaj)
                    : "";
            }
            else
            {
                var tabanUcret = aracKaydi.DailyRate;
                var indirim = Rental.DiscountFor(ilkDeger, varis, tabanUcret, RentalStore.WeekendCampaignPercent);
                ucretEtiket.Text = FormTools.Money(tabanUcret) + " / gün";
                toplamEtiket.Text = gunler + " gün  ·  Toplam " + FormTools.Money(gunler * tabanUcret - indirim);
                kampanyaEtiket.Text = indirim > 0
                    ? "Hafta sonu %" + RentalStore.WeekendCampaignPercent + " indirimi uygulandı: " + FormTools.Money(indirim)
                    : "Hafta sonu kampanyası: Cumartesi ve pazar günleri %" + RentalStore.WeekendCampaignPercent + " indirim.";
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
                bool kurumsal = kiralamaTuru.SelectedIndex == 1;
                short ay = PaketAy;
                decimal fiyat = ay > 0 ? aracKaydi.MonthlyRateFor(ay) : aracKaydi.DailyRate;
                olusturulan = depo.Reserve(uye.Id, aracKaydi.Id, alisTarih.Value, iadeTarih.Value, fiyat,
                    kurumsal ? sirketUnvani.Text : null, kurumsal ? vergiNumarasi.Text : null, ay);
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

        private void kiralamaTuru_SelectedIndexChanged(object gonderen, EventArgs e)
        {
            UpdateCorporateLayout(kiralamaTuru.SelectedIndex == 1);
            UpdateDatesAndQuote();
        }

        private void UpdateCorporateLayout(bool kurumsal)
        {
            if (kurumsalAlanAcik == kurumsal) return;
            SuspendLayout();
            try
            {
                AutoScrollPosition = Point.Empty;
                int kaydirma = (sirketPanel.Bottom - paketOnizleme.Top) * (kurumsal ? 1 : -1);
                paketOnizleme.Visible = sirketPanel.Visible = kurumsal;
                foreach (var denetim in new Control[] { toplamEtiket, kampanyaEtiket, durumEtiket, geriButton, talepButton })
                    denetim.Top += kaydirma;
                AutoScrollMinSize = new Size(AutoScrollMinSize.Width, AutoScrollMinSize.Height + kaydirma);
                kurumsalAlanAcik = kurumsal;
            }
            finally { ResumeLayout(true); }
        }

        private void kurumsalTarife_SelectedIndexChanged(object gonderen, EventArgs e) => UpdateDatesAndQuote();
        private void alisTarih_ValueChanged(object gonderen, EventArgs e) => UpdateDatesAndQuote();

        private void UpdateDatesAndQuote()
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
