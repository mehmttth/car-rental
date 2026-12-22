# DriveFlow — Araç Kiralama Otomasyonu

DriveFlow, bir araç kiralama firmasının günlük işlerini tek uygulamada toplayan bir Windows masaüstü otomasyonudur. Üyeler araçlara göz atıp kiralama talebi oluşturur; yönetici de filoyu, kiralamaları, üyeleri ve raporları aynı yerden takip eder.

C# WinForms (.NET Framework 4.7.2) ile yazıldı, veriler PostgreSQL'de tutuluyor.

![DriveFlow ekranları](Belgeler/DriveFlow.gif)

## Özellikler

**Üye paneli**
- Ana sayfada açık kiralamalar ve sıradaki kiralama
- Araç kataloğu: ada veya plakaya göre arama, sınıf, şube ve tarih filtresi, "yalnızca müsait" seçeneği
- Sıralama: önerilen (müsait araçlar önce, uygun fiyat), fiyata veya ada göre
- Araç detayı ve tarih seçerek kiralama talebi
- Kiralamalarım: talepleri izleme, iptal ve tarih değişikliği
- Profil: profil resmi yükleme, telefon güncelleme, parola değiştirme

**Yönetici paneli**
- Yönetim özeti: filo, onay bekleyen, teslim edilen, iade alınan sayıları; aylık gelir ve filo durumu grafikleri; gecikmiş iadeler
- Filo yönetimi: araç ekleme ve düzenleme, araç fotoğrafı, bakım geçmişi
- Kiralama yönetimi: onaylama, reddetme, teslim etme, iade alma, araç kontrol formu, ödeme ve depozito
- Yeni talep bildirimi: menüde bekleyen talep sayısı ve yeni talep gelince sağ altta bildirim (personel yalnız kendi ofisininkileri görür)
- Üye yönetimi: hesabı askıya alma, parola sıfırlama kodu oluşturma
- Raporlar: tarih, şube ve araca göre filtreli liste, Excel için CSV dışa aktarma

**Genel**
- Mavi-beyaz tema, ikonlar, kenarlıksız pencere ve özel başlık çubuğu
- Açılıp kapanan yan menü
- Sayfa geçişi, kart ve sayaç animasyonları
- Veritabanı açılırken ilerleme çubuklu açılış ekranı
- Güvenlik: parolalar tuzlanarak özetleniyor, 5 hatalı girişte hesap geçici olarak kilitleniyor, bütün SQL komutları parametreli
- Kayıt kuralları: en az 21 yaş, en az 2 yıllık ehliyet

## Gereksinimler

- Windows 10 veya 11
- Visual Studio 2022 veya üstü (".NET masaüstü geliştirme" iş yükü)
- .NET Framework 4.7.2
- PostgreSQL 13 veya üstü (PostgreSQL 18 ile denendi)

## Kurulum ve çalıştırma

1. Repoyu klonlayın:
   ```bash
   git clone https://github.com/mehmttth/car-rental.git
   ```
2. `arackiralamaotomasyonu.slnx` dosyasını Visual Studio ile açın. Npgsql paketi ilk derlemede NuGet'ten otomatik iner.
3. Projeyi çalıştırın (F5).

İlk açılışta ayrıca bir şey yapmanız gerekmez. Bilgisayarda PostgreSQL kuruluysa uygulama kendine ait yerel bir veritabanı sunucusu kurar, tabloları oluşturur ve örnek verileri ekler. Bu işlem yaklaşık 30 saniye sürer; sonraki açılışlarda sunucu birkaç saniyede başlar.

| Ayar | Değer |
|---|---|
| Sunucu | `127.0.0.1:55432` |
| Veritabanı / şema | `driveflow` |
| Veri klasörü | `%LOCALAPPDATA%\DriveFlow\pgdata` |
| Bağlantı bilgisi | `%LOCALAPPDATA%\DriveFlow\postgresql.dpapi` (Windows hesabına bağlı, şifreli) |

İlk kurulum bilgisayardaki asıl PostgreSQL servisine (5432) dokunmaz. Veritabanı sonradan o servise de taşınabilir; kod ve sorgular değişmez, yalnız bağlantı ayarı değişir.

**Başka bir PostgreSQL sunucusu kullanmak için** `DRIVEFLOW_PG_CONNECTION` ortam değişkenine bağlantı metnini yazmanız yeterli:
```
Host=SUNUCU;Port=5432;Database=driveflow;Username=driveflow_app;Password=PAROLA
```
Ayrıntılar [Belgeler/VeritabaniSemasi.md](Belgeler/VeritabaniSemasi.md) dosyasında.

## Demo hesapları

Giriş ekranındaki "Üye", "Personel" ve "Yönetici" düğmeleriyle girilebilir. "Personel" düğmesi önce ofisi sorar.

| Rol | E-posta | Parola |
|---|---|---|
| Yönetici | `driveflow.admin@outlook.com` | `DriveFlowAdmin26!` |
| Personel (Kadıköy) | `demo.personel@driveflow.local` | `DriveFlowPersonel26!` |
| Personel (Havalimanı) | `demo.havalimani@driveflow.local` | `DriveFlowPersonel26!` |
| Personel (Çankaya) | `demo.cankaya@driveflow.local` | `DriveFlowPersonel26!` |
| Üye | `deniz.kaya@gmail.com` | `DriveFlowUye26!` |

## Roller

- **Müşteri (üye):** kendi kiralamaları, katalog, profil.
- **Personel:** her ofisin bir personel hesabı vardır. Yalnız kendi ofisindeki araçların kiralamalarını onaylar, teslim eder, iade alır, ödeme girer; aracı bakıma alıp kiralamaya açabilir. Araç ekleyemez, fiyat değiştiremez, üyeleri ve raporları göremez.
- **Yönetici:** her şey. Yeni ofis eklediğinde o ofisin personel hesabı kendiliğinden açılır; giriş için Üyeler ekranından bu hesaba sıfırlama kodu üretir. Ofis kaldırılınca personel hesabı askıya alınır.

Gerçek kullanımda demo girişini kapatmak için `DRIVEFLOW_DEMO=0` ortam değişkenini tanımlayın.

## Klasör yapısı

```
arackiralamaotomasyonu/
├─ *Formu.cs, Form1.cs        Ekranlar (her biri .Designer.cs ile)
├─ Tema.cs, Ikonlar.cs         Renkler, yuvarlak bileşenler, ikonlar
├─ Motion.cs, AcilisEkrani.cs  Animasyonlar ve açılış ekranı
├─ RentalStore.cs              İş kuralları ve veri modeli
├─ PostgresDatabase.cs         Veritabanı bağlantısı ve sürümlü şema kurulumu
├─ YerelPostgresKurulumu.cs    Yerel sunucunun otomatik kurulumu
├─ Database/                   SQL dosyaları (schema, 002, 003, 004)
└─ Assets/                     Logo, ikon ve araç görselleri
Belgeler/                      Veritabanı şeması, sunum notları, renk rehberi, ekran GIF'i
```

## Kullanılan teknolojiler

- C# / WinForms, .NET Framework 4.7.2
- PostgreSQL ve [Npgsql](https://www.npgsql.org/) 8.0.9
- System.Windows.Forms.DataVisualization (grafikler)
