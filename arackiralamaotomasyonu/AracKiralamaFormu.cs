using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace arackiralamaotomasyonu
{
    public partial class AracKiralamaFormu : Form
    {
        private readonly RentalStore depo;
        private readonly Member uye;
        private readonly Vehicle aracKaydi;
        private List<Rental> rezervasyonlar;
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
            var baslangicTarihi = alisGunu < DateTime.Today ? DateTime.Today : alisGunu;
            alisTarih.MinDate = DateTime.Today;
            alisTarih.MaxDate = DateTime.Today.AddYears(2);
            alisTarih.Value = baslangicTarihi;
            iadeTarih.MinDate = baslangicTarihi.AddDays(1);
            iadeTarih.Value = iadeTarihi <= baslangicTarihi ? baslangicTarihi.AddDays(1) : iadeTarihi;
            talepButton.Enabled = false;
            RefreshAvailability();
        }

        private void RefreshAvailability()
        {
            FormTools.Run(this, () =>
            {
                rezervasyonlar = depo.View(uye.Id).Rentals;
                Quote();
            });
        }

        private void Quote()
        {
            if (aracKaydi == null) return;
            var ilkDeger = alisTarih.Value.Date;
            var varis = iadeTarih.Value.Date;
            int gunler = (varis - ilkDeger).Days;
            bool bos = rezervasyonlar != null && RentalStore.IsFree(aracKaydi, rezervasyonlar, ilkDeger, varis);
            talepButton.Enabled = bos && gunler >= 1 && gunler <= 60;
            toplamEtiket.Text = gunler + " gün  ·  Toplam " + FormTools.Money(gunler * aracKaydi.DailyRate);
            durumEtiket.Text = aracKaydi.Status != FleetStatus.Available ? FormTools.FleetLabel(aracKaydi.Status)
                : gunler > 60 ? "En fazla 60 günlük talep oluşturabilirsiniz."
                : bos ? "Seçilen tarihlerde müsait" : "Bu tarihler dolu. Başka tarih seçebilirsiniz.";
        }

        private void talepButton_Click(object gonderen, EventArgs e)
        {
            Rental olusturulan = null;
            FormTools.Run(this, () =>
            {
                olusturulan = depo.Reserve(uye.Id, aracKaydi.Id, alisTarih.Value, iadeTarih.Value, aracKaydi.DailyRate);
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

        private void alisTarih_ValueChanged(object gonderen, EventArgs e)
        {
            iadeTarih.MinDate = alisTarih.Value.Date.AddDays(1);
            Quote();
        }

        private void iadeTarih_ValueChanged(object gonderen, EventArgs e) => Quote();
        private void geriButton_Click(object gonderen, EventArgs e) => sayfalar.Back();
    }
}
