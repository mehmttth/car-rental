using System;
using System.Drawing;
using System.Windows.Forms;

namespace arackiralamaotomasyonu
{
    public partial class ProfilFormu : Form
    {
        private readonly RentalStore depo;
        private readonly Member uye;
        private readonly WorkspacePages sayfalar;
        private Image yuklenenResim;

        public ProfilFormu()
        {
            InitializeComponent();
        }

        internal ProfilFormu(RentalStore depo, Member uye, WorkspacePages sayfalar) : this()
        {
            this.depo = depo;
            this.uye = uye;
            this.sayfalar = sayfalar;
            Disposed += (gonderen, e) => yuklenenResim?.Dispose();
        }

        internal void RefreshPage()
        {
            var mevcut = depo.View(uye.Id).Members[0];
            adDeger.Text = mevcut.Name;
            epostaDeger.Text = mevcut.Email;
            telefonDeger.Text = mevcut.Phone;
            dogumDeger.Text = FormTools.Date(mevcut.BirthDate);
            ehliyetDeger.Text = FormTools.Date(mevcut.LicenseDate);
            parolaButton.Enabled = !string.Equals(mevcut.Email, RentalStore.DemoMember, StringComparison.OrdinalIgnoreCase);
            profilResmi.BasHarfler = ProfilResmi.HarfleriBul(mevcut.Name);
            ResmiGoster(VehiclePhotos.Decode(depo.ProfilFotografi(uye.Id)));
        }

        private void ResmiGoster(Image resim)
        {
            var eski = yuklenenResim;
            yuklenenResim = resim;
            profilResmi.Gorsel = resim;
            kaldirButton.Visible = resim != null;
            eski?.Dispose();
        }

        private void kameraButton_Click(object gonderen, EventArgs e)
        {
            using (var pencere = new OpenFileDialog
            {
                Title = "Profil fotoğrafı seçin",
                Filter = "Fotoğraflar (*.jpg; *.jpeg; *.png)|*.jpg;*.jpeg;*.png"
            })
            {
                if (pencere.ShowDialog(this) != DialogResult.OK) return;
                FormTools.Run(this, () =>
                {
                    var baytlar = VehiclePhotos.ReadUpload(pencere.FileName);
                    depo.ProfilFotografiniKaydet(uye.Id, baytlar);
                    ResmiGoster(VehiclePhotos.Decode(baytlar));
                });
            }
        }

        private void kaldirButton_Click(object gonderen, EventArgs e)
        {
            if (!FormTools.Confirm(this, "Profil fotoğrafı kaldırılsın mı?")) return;
            FormTools.Run(this, () =>
            {
                depo.ProfilFotografiniKaydet(uye.Id, null);
                ResmiGoster(null);
            });
        }

        private void duzenleButton_Click(object gonderen, EventArgs e) =>
            sayfalar.OpenDetail(new ProfilDuzenlemeFormu(depo, uye.Id, telefonDeger.Text, sayfalar));
        private void parolaButton_Click(object gonderen, EventArgs e) =>
            sayfalar.OpenDetail(new ParolaDegistirmeFormu(depo, uye.Id, sayfalar));
        private void geriButton_Click(object gonderen, EventArgs e) => sayfalar.Back();
    }
}
