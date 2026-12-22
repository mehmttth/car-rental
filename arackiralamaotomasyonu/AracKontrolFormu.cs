using System;
using System.Linq;
using System.Windows.Forms;

namespace arackiralamaotomasyonu
{
    public partial class AracKontrolFormu : Form
    {
        private readonly RentalStore depo;
        private readonly Guid islemYapan;
        private readonly Guid kiralamaKimligi;
        private readonly bool iadeMi;
        private readonly int? teslimKm;
        private readonly WorkspacePages sayfalar;

        public AracKontrolFormu() { InitializeComponent(); }

        internal AracKontrolFormu(RentalStore depo, Guid islemYapan, RentalDetails detaylar, bool iadeMi, WorkspacePages sayfalar) : this()
        {
            this.depo = depo;
            this.islemYapan = islemYapan;
            this.iadeMi = iadeMi;
            this.sayfalar = sayfalar;
            kiralamaKimligi = detaylar.Rental.Id;
            baslik.Text = iadeMi ? "Araç iade kontrolü" : "Araç teslim kontrolü";
            aciklama.Text = detaylar.Rental.VehicleName + " · " + detaylar.Rental.Plate + " · " + detaylar.Rental.Code;
            var oncekiKayit = detaylar.Inspections.FirstOrDefault(i => !i.Returning);
            kaydetButton.Text = iadeMi ? "İadeyi kaydet" : "Teslimi kaydet";
            if (iadeMi)
            {
                gecikme.Text = "Gecikme bedeli  " + FormTools.Money(RentalStore.EstimatedLateFee(detaylar.Rental));
                if (oncekiKayit != null)
                {
                    teslimKm = oncekiKayit.Odometer;
                    kilometre.Value = oncekiKayit.Odometer;
                    yakit.Value = oncekiKayit.Fuel;
                    gecikme.Text = $"Teslim  {teslimKm:N0} km     ·     " + gecikme.Text;
                }
            }
        }

        private void kaydetButton_Click(object gonderen, EventArgs e) => FormTools.Run(this, () =>
        {
            RentalStore.ValidateReturnMileage(teslimKm, (int)kilometre.Value);
            depo.ChangeRental(islemYapan, kiralamaKimligi, iadeMi ? RentalStatus.Returned : RentalStatus.Active, kontrolKaydi: new VehicleInspection
            {
                Odometer = (int)kilometre.Value, Fuel = (int)yakit.Value, Damage = hasar.Text, Note = notlar.Text
            });
            sayfalar.Back();
        });
        private void geriButton_Click(object gonderen, EventArgs e) => sayfalar.Back();
    }
}
