using System;
using System.Linq;
using System.Windows.Forms;

namespace arackiralamaotomasyonu
{
    public partial class AnaSayfaFormu : Form
    {
        private readonly RentalStore depo;
        private readonly Member uye;
        private readonly WorkspacePages sayfalar;
        private readonly Action cikisYap;
        private bool girisOynadi;

        public AnaSayfaFormu()
        {
            InitializeComponent();
        }

        internal AnaSayfaFormu(RentalStore depo, Member uye, WorkspacePages sayfalar, Action cikisYap) : this()
        {
            this.depo = depo;
            this.uye = uye;
            this.sayfalar = sayfalar;
            this.cikisYap = cikisYap;
            baslik.Text = "Merhaba, " + uye.Name.Split(' ')[0];
            sayfalar.AttachMenu(this, menuPanel, anasayfaButton, (WorkspacePage.Catalog, katalogButton),
                (WorkspacePage.Offices, ofislerButton), (WorkspacePage.MyRentals, kiralamaButton), (WorkspacePage.Profile, profilButton));
        }

        internal void RefreshPage()
        {
            FormTools.Run(this, () =>
            {
                var veri = depo.View(uye.Id);
                var benimkiler = veri.Rentals.Where(r => r.MemberId == uye.Id).ToList();
                var sonraki = benimkiler.Where(r => RentalStore.BlocksDates(r.Status)).OrderBy(r => r.Start).FirstOrDefault();
                Motion.CountUp(musaitDeger, veri.Vehicles.Count(v => v.Status == FleetStatus.Available));
                Motion.CountUp(acikDeger, benimkiler.Count(r => RentalStore.BlocksDates(r.Status)));
                Motion.CountUp(tamamDeger, benimkiler.Count(r => r.Status == RentalStatus.Returned));
                if (!girisOynadi)
                {
                    girisOynadi = true;
                    Motion.Stagger(70, bannerGorsel);
                }
                yaklasanMetin.Text = sonraki == null ? "Henüz açık kiralamanız yok."
                    : sonraki.VehicleName + "  ·  " + FormTools.Date(sonraki.Start) + "  ·  " + FormTools.RentalLabel(sonraki.Status);
            });
        }

        private void anasayfaButton_Click(object gonderen, EventArgs e) => sayfalar.GoTo(WorkspacePage.Home);
        private void katalogButton_Click(object gonderen, EventArgs e) => sayfalar.GoTo(WorkspacePage.Catalog);
        private void ofislerButton_Click(object gonderen, EventArgs e) => sayfalar.GoTo(WorkspacePage.Offices);
        private void kiralamaButton_Click(object gonderen, EventArgs e) => sayfalar.GoTo(WorkspacePage.MyRentals);
        private void profilButton_Click(object gonderen, EventArgs e) => sayfalar.GoTo(WorkspacePage.Profile);
        private void cikisButton_Click(object gonderen, EventArgs e) => cikisYap();
    }
}
