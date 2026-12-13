using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace arackiralamaotomasyonu
{
    public partial class AracKataloguFormu : Form
    {
        private readonly RentalStore depo;
        private readonly Member uye;
        private readonly WorkspacePages sayfalar;
        private Panel[] kartlar;
        private PictureBox[] fotograflar;
        private Image[] yuklenenGorseller;
        private Label[] adlar, bilgiler, fiyatlar, rozetler;
        private Button[] eylemler;
        private List<Vehicle> sonuclar = new List<Vehicle>();
        private List<Rental> rezervasyonlar = new List<Rental>();
        private DateTime alisGunu;
        private DateTime iadeTarihi;
        private int sayfa;
        private bool ofisSeciliyor;
        private long? istenenOfis;

        public AracKataloguFormu()
        {
            InitializeComponent();
        }

        internal AracKataloguFormu(RentalStore depo, Member uye, WorkspacePages sayfalar) : this()
        {
            this.depo = depo;
            this.uye = uye;
            this.sayfalar = sayfalar;
            kartlar = new[] { kart0, kart1, kart2, kart3, kart4, kart5 };
            fotograflar = new[] { aracGorsel0, aracGorsel1, aracGorsel2, aracGorsel3, aracGorsel4, aracGorsel5 };
            yuklenenGorseller = new Image[fotograflar.Length];
            Disposed += (gonderen, e) => { foreach (var gorsel in yuklenenGorseller) gorsel?.Dispose(); };
            adlar = new[] { aracAd0, aracAd1, aracAd2, aracAd3, aracAd4, aracAd5 };
            bilgiler = new[] { aracBilgi0, aracBilgi1, aracBilgi2, aracBilgi3, aracBilgi4, aracBilgi5 };
            fiyatlar = new[] { aracUcret0, aracUcret1, aracUcret2, aracUcret3, aracUcret4, aracUcret5 };
            rozetler = new[] { aracRozet0, aracRozet1, aracRozet2, aracRozet3, aracRozet4, aracRozet5 };
            eylemler = new[] { aracSec0, aracSec1, aracSec2, aracSec3, aracSec4, aracSec5 };
            alisTarih.MinDate = DateTime.Today;
            alisTarih.MaxDate = DateTime.Today.AddYears(2);
            alisTarih.Value = DateTime.Today;
            iadeTarih.MinDate = DateTime.Today.AddDays(1);
            iadeTarih.Value = iadeTarih.MinDate;
            sinifCombo.SelectedIndex = subeCombo.SelectedIndex = siralaCombo.SelectedIndex = 0;
            aciklama.Text = "Hafta sonu kampanyası · Cumartesi ve pazar günlerinde %" + RentalStore.WeekendCampaignPercent + " indirim.";
            aciklama.ForeColor = Tema.KoyuMavi;

            // Filtreler değişince liste hemen güncellenir ("Araçları filtrele" düğmesine basmak gerekmez).
            // Olaylar ilk değerler atandıktan sonra bağlanır ki kurulum sırasında gereksiz yükleme olmasın.
            EventHandler filtreDegisti = (gonderen, e) => { if (!ofisSeciliyor) ApplyFilters(); };
            musaitCheck.CheckedChanged += filtreDegisti;
            sinifCombo.SelectedIndexChanged += filtreDegisti;
            subeCombo.SelectedIndexChanged += filtreDegisti;
            siralaCombo.SelectedIndexChanged += filtreDegisti;
            alisTarih.ValueChanged += filtreDegisti;
            iadeTarih.ValueChanged += filtreDegisti;
        }

        internal void SelectOffice(long ofisKimligi)
        {
            ofisSeciliyor = true;
            try
            {
                aramaText.Clear();
                sinifCombo.SelectedIndex = 0;
                istenenOfis = ofisKimligi;
                sayfa = 0;
                AutoScrollPosition = Point.Empty;
            }
            finally { ofisSeciliyor = false; }
        }

        internal void RefreshPage()
        {
            ApplyFilters(sayfayiSifirla: false);
        }

        private void RefreshOfficeFilter(List<Office> ofisler)
        {
            var secili = istenenOfis ?? (subeCombo.SelectedItem as Office)?.Id;
            ofisSeciliyor = true;
            subeCombo.BeginUpdate();
            try
            {
                subeCombo.Items.Clear();
                subeCombo.Items.Add("Tüm şubeler");
                subeCombo.Items.AddRange(ofisler.ToArray());
                subeCombo.SelectedIndex = ofisler.FindIndex(o => o.Id == secili) + 1;
                istenenOfis = null;
            }
            finally
            {
                subeCombo.EndUpdate();
                ofisSeciliyor = false;
            }
        }

        private void ApplyFilters(bool sayfayiSifirla = true)
        {
            FormTools.Run(this, () =>
            {
                var veri = depo.View(uye.Id);
                RefreshOfficeFilter(veri.Offices);
                var seciliOfis = subeCombo.SelectedItem as Office;
                string aramaMetni = aramaText.Text.Trim();
                alisGunu = alisTarih.Value.Date;
                iadeTarihi = iadeTarih.Value.Date;
                rezervasyonlar = veri.Rentals;
                sonuclar = veri.Vehicles.Where(v =>
                    (aramaMetni.Length == 0 || FormTools.Turkish.CompareInfo.IndexOf(v.Name, aramaMetni, CompareOptions.IgnoreCase) >= 0 ||
                     v.Plate.IndexOf(aramaMetni, StringComparison.OrdinalIgnoreCase) >= 0) &&
                    (sinifCombo.SelectedIndex == 0 || v.Category == sinifCombo.Text) &&
                    (seciliOfis == null || v.Branch == seciliOfis.Name) &&
                    (!musaitCheck.Checked || RentalStore.IsFree(v, rezervasyonlar, alisGunu, iadeTarihi))).ToList();
                sonuclar = Sirala(sonuclar);
                sayfa = sayfayiSifirla ? 0 : Math.Min(sayfa, Math.Max(0, (sonuclar.Count - 1) / kartlar.Length));
                RenderPage();
            });
        }

        /// <summary>
        /// Katalog sırası. "Önerilen": seçili tarihlerde müsait araçlar önce, sonra dolu, en son bakımda;
        /// her grupta günlük ücrete göre artan, eşitse ad ve plaka. Diğer seçenekler fiyat ya da ada göre sıralar.
        /// Sıra her zaman aynı kalır (fotoğraf veya veritabanı sırası etkilemez).
        /// </summary>
        private List<Vehicle> Sirala(List<Vehicle> araclar)
        {
            int Grup(Vehicle arac) => RentalStore.IsFree(arac, rezervasyonlar, alisGunu, iadeTarihi) ? 0
                : arac.Status == FleetStatus.Maintenance ? 2 : 1;
            var ad = StringComparer.Create(FormTools.Turkish, true);
            switch (siralaCombo.SelectedIndex)
            {
                case 1: return araclar.OrderBy(a => a.DailyRate).ThenBy(a => a.Name, ad).ThenBy(a => a.Plate).ToList();
                case 2: return araclar.OrderByDescending(a => a.DailyRate).ThenBy(a => a.Name, ad).ThenBy(a => a.Plate).ToList();
                case 3: return araclar.OrderBy(a => a.Name, ad).ThenBy(a => a.DailyRate).ThenBy(a => a.Plate).ToList();
                default: return araclar.OrderBy(Grup).ThenBy(a => a.DailyRate).ThenBy(a => a.Name, ad).ThenBy(a => a.Plate).ToList();
            }
        }

        private void RenderPage()
        {
            int sayi = Math.Max(1, (sonuclar.Count + kartlar.Length - 1) / kartlar.Length);
            sayfaEtiket.Text = (sayfa + 1) + " / " + sayi;
            oncekiButton.Enabled = sayfa > 0;
            sonrakiButton.Enabled = sayfa + 1 < sayi;
            sonucEtiket.Text = sonuclar.Count == 0
                ? "Araç bulunamadı. Aramayı, şubeyi veya tarih aralığını değiştirebilirsiniz."
                : sonuclar.Count + " araç";
            for (int sira = 0; sira < kartlar.Length; sira++)
            {
                var aracKaydi = sonuclar.ElementAtOrDefault(sayfa * kartlar.Length + sira);
                kartlar[sira].Visible = aracKaydi != null;
                fotograflar[sira].Image = null;
                yuklenenGorseller[sira]?.Dispose();
                yuklenenGorseller[sira] = null;
                if (aracKaydi == null) continue;
                bool musait = RentalStore.IsFree(aracKaydi, rezervasyonlar, alisGunu, iadeTarihi);
                yuklenenGorseller[sira] = VehiclePhotos.Decode(depo.VehiclePhoto(aracKaydi.Id));
                fotograflar[sira].Image = yuklenenGorseller[sira] ?? FormTools.VehicleImage(aracKaydi.Photo);
                adlar[sira].Text = aracKaydi.Name;
                bilgiler[sira].Text = FormTools.VehicleSpec(aracKaydi) + "  ·  " + aracKaydi.Branch;
                fiyatlar[sira].Text = FormTools.Money(aracKaydi.DailyRate) + " / gün";
                rozetler[sira].Text = musait ? "Müsait" : aracKaydi.Status == FleetStatus.Maintenance ? "Bakımda" : "Dolu";
                bool bakimda = !musait && aracKaydi.Status == FleetStatus.Maintenance;
                rozetler[sira].BackColor = musait ? Tema.MusaitZemin : bakimda ? Tema.Kehribar : Tema.Lacivert;
                rozetler[sira].ForeColor = musait ? Tema.KoyuMavi : bakimda ? Color.FromArgb(59, 37, 0) : Color.White;
                eylemler[sira].Text = musait ? "Detay ve kirala" : "Detayları gör";
                if (eylemler[sira] is YuvarlakDugme kartDugmesi) kartDugmesi.Ikon = musait ? IkonTuru.Arac : IkonTuru.Goz;
                Motion.Rise(kartlar[sira], sira * 45);
            }
        }

        private void aracSec_Click(object gonderen, EventArgs e)
        {
            int sira = int.Parse((string)((Button)gonderen).Tag, CultureInfo.InvariantCulture);
            var aracKaydi = sonuclar.ElementAtOrDefault(sayfa * kartlar.Length + sira);
            if (aracKaydi == null) return;
            FormTools.Run(this, () => sayfalar.OpenDetail(new AracKiralamaFormu(depo, uye, aracKaydi, alisGunu, iadeTarihi, sayfalar)));
        }

        private void alisTarih_ValueChanged(object gonderen, EventArgs e) => iadeTarih.MinDate = alisTarih.Value.Date.AddDays(1);
        private void filtreButton_Click(object gonderen, EventArgs e) => ApplyFilters();
        private void oncekiButton_Click(object gonderen, EventArgs e) => SayfaDegistir(-1);
        private void sonrakiButton_Click(object gonderen, EventArgs e) => SayfaDegistir(1);

        private void SayfaDegistir(int yon) => FormTools.Run(this, () =>
        {
            sayfa = Math.Max(0, sayfa + yon);
            AutoScrollPosition = Point.Empty;   // yeni sayfanın kartları baştan görünsün
            RenderPage();
        });
        private void geriButton_Click(object gonderen, EventArgs e) => sayfalar.Back();

        private void aramaText_KeyDown(object gonderen, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            ApplyFilters();
        }
    }
}
