using System;
using System.Linq;
using System.Windows.Forms;

namespace arackiralamaotomasyonu
{
    public partial class UyeYonetimiFormu : Form
    {
        private readonly RentalStore depo;
        private readonly Member yonetici;
        private readonly WorkspacePages sayfalar;

        public UyeYonetimiFormu()
        {
            InitializeComponent();
        }

        internal UyeYonetimiFormu(RentalStore depo, Member yonetici, WorkspacePages sayfalar) : this()
        {
            this.depo = depo;
            this.yonetici = yonetici;
            this.sayfalar = sayfalar;
        }

        internal void RefreshPage()
        {
            FormTools.Run(this, () =>
            {
                var veri = depo.View(yonetici.Id);
                uyeGrid.Rows.Clear();
                // Personel hesapları üstte listelenir; yönetici sıfırlama kodu üreterek onlara giriş verir.
                foreach (var uye in veri.Members.Where(m => !m.IsAdmin).OrderBy(m => m.IsStaff ? 0 : 1).ThenBy(m => m.Name))
                {
                    if (!FormTools.Matches(arama.Text, uye.Name, uye.Email, uye.Phone)) continue;
                    string durum = uye.Disabled ? "Askıda" : "Aktif";
                    FormTools.AddRow(uyeGrid, uye, uye.Name, uye.Email, uye.Phone,
                        uye.IsStaff ? "—" : uye.LicenseDate.ToString("dd.MM.yyyy"), uye.IsStaff ? "Personel · " + durum : durum);
                }
                UpdateAction();
            });
        }

        private void UpdateAction()
        {
            var uye = FormTools.Selected<Member>(uyeGrid);
            durumButton.Enabled = uye != null;
            kodButton.Enabled = uye != null && !uye.Disabled &&
                !string.Equals(uye.Email, RentalStore.DemoMember, StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(uye.Email, RentalStore.DemoStaff, StringComparison.OrdinalIgnoreCase);
            durumButton.Text = uye?.Disabled == true ? "Hesabı etkinleştir" : "Hesabı askıya al";
        }

        private void durumButton_Click(object gonderen, EventArgs e)
        {
            var uye = FormTools.Selected<Member>(uyeGrid);
            if (uye == null || !FormTools.Confirm(this, uye.Name +
                (uye.Disabled ? " için giriş yeniden açılsın mı?" : " hesabı askıya alınsın mı?"))) return;
            FormTools.Run(this, () =>
            {
                depo.SetMemberDisabled(yonetici.Id, uye.Id, !uye.Disabled);
                RefreshPage();
            });
        }

        private void uyeGrid_SelectionChanged(object gonderen, EventArgs e) => UpdateAction();
        private void arama_TextChanged(object gonderen, EventArgs e) => RefreshPage();
        private void kodButton_Click(object gonderen, EventArgs e)
        {
            var uye = FormTools.Selected<Member>(uyeGrid);
            if (uye == null) return;
            FormTools.Run(this, () =>
            {
                string kodDegeri = depo.IssueResetCode(yonetici.Id, uye.Id);
                FormTools.Inform(this, "Bu kod 30 dakika geçerlidir ve bir kez kullanılabilir. Üyeye doğrulanmış bir kanaldan iletin.\r\n\r\n" + kodDegeri);
            });
        }
        private void geriButton_Click(object gonderen, EventArgs e) => sayfalar.Back();
    }
}
