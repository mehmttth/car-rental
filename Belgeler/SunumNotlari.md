# DriveFlow — Sunum Notları

Görsel Programlama dersi proje sunumu için konuşmacı notları. Toplam 12 slayt, yaklaşık 10–12 dakika. Veritabanının ayrıntıları için bkz. [VeritabaniSemasi.md](VeritabaniSemasi.md).

---

## Slayt 1 — DriveFlow: Araç Kiralama Otomasyonu

- C# Windows Forms masaüstü uygulaması, .NET Framework 4.7.2
- Veriler PostgreSQL veritabanında, bağlantı Npgsql ile
- Üye tarafında araç arama ve kiralama talebi, yönetici tarafında onay, teslim, iade, filo ve raporlar
- Kurallar hem C# kodunda hem veritabanı kısıtlarında korunuyor

Konuşma notu: DriveFlow, bir araç kiralama şirketinin günlük işlerini masaüstünde yöneten bir Windows Forms uygulaması. Üyenin araç seçmesinden aracın iade alınıp ödemenin kaydedilmesine kadar bütün süreci kapsıyor.

---

## Slayt 2 — Roller ve Demo Hesapları

- **Üye:** katalog, kiralama talebi, Kiralamalarım, tarih değiştirme/uzatma, profil ve parola
- **Personel:** her ofisin bir hesabı var; yalnız kendi ofisinin kiralamaları ve araç durumları (bakıma alma)
- **Yönetici:** yönetim özeti, Kiralama Yönetimi, Filo Yönetimi, Üyeler, Raporlar, ofisler
- Giriş ekranında **Üye**, **Personel** ve **Yönetici** demo düğmeleri; **Personel** önce ofisi sorar (Kadıköy, Havalimanı, Çankaya)
- Demo hesapları: `deniz.kaya@gmail.com` / `DriveFlowUye26!`, `demo.personel@driveflow.local`, `demo.havalimani@driveflow.local` ve `demo.cankaya@driveflow.local` / `DriveFlowPersonel26!`, `driveflow.admin@outlook.com` / `DriveFlowAdmin26!`
- `DRIVEFLOW_DEMO=0` demo girişini kapatır; gerçek yönetici ortam değişkenleriyle bir kez oluşturulur

Konuşma notu: Uygulamada üç rol var ve her rol yalnızca kendi menüsünü görüyor. İş yükü yöneticide toplanmasın diye günlük teslim ve iade işlerini ofis personeli yapıyor; personel yalnız kendi ofisini görüyor. Sunumda demo düğmeleriyle roller arasında hızlıca geçeceğim. Demo hesaplarının parolası değiştirilemiyor, böylece demo her zaman çalışır durumda kalıyor.

---

## Slayt 3 — Mimari

- **Arayüz katmanı:** Windows Forms formları (`Form1`, `AracKataloguFormu`, `KiralamaYonetimiFormu`…), her formun düzeni kendi `.Designer.cs` dosyasında
- **İş katmanı:** `RentalStore` (`RentalStore.cs`, `RentalOperations.cs`, `RentalSeed.cs`): kurallar, doğrulama, parola işlemleri
- **Veri katmanı:** `PostgresDatabase` (`PostgresDatabase.cs`, `PostgresOperations.cs`): parametreli SQL, işlemler (transaction), kilit
- **Veritabanı:** PostgreSQL, `driveflow` şeması
- Tek pencere: soldaki menüden seçilen sayfa sağ tarafta açılıyor (`WorkspacePages`)

Konuşma notu: Formlar hiçbir zaman doğrudan SQL yazmıyor. Formlar `RentalStore`'u çağırıyor, kuralları o kontrol ediyor ve kaydı `PostgresDatabase` yazıyor. Böylece arayüzü değiştirmek iş kurallarını etkilemiyor.

---

## Slayt 4 — Veritabanı Tasarımı

- 7 tablo: `uyeler`, `araclar`, `kiralamalar`, `arac_kontrolleri`, `kiralama_gecmisi`, `bakim_gecmisi`, `kurulum`
- Kiralamalar üye ve araç tablolarına yabancı anahtarla bağlı; araç adı, plaka ve şube kiralama anında kopyalanıyor
- `kiralama_tarih_cakismasi` (EXCLUDE): aynı araca çakışan açık kiralama yazılamaz
- `kiralamalar_aktif_arac_tekil`: bir araç aynı anda yalnızca bir kiralamada teslim edilmiş olabilir
- `kurulum` tablosu şema sürümlerini tutar; ilk açılışta şema ve örnek veriler otomatik kurulur

Konuşma notu: Önemli kuralları yalnızca C# kodunda bırakmadık, veritabanına da kısıt olarak yazdık. Bu sayede kodda bir hata olsa bile PostgreSQL aynı aracın iki kez kiralanmasına izin vermiyor. Tablo ayrıntıları VeritabaniSemasi.md belgesinde.

---

## Slayt 5 — İş Kuralları

- Üyelik: en az **21 yaş**, ehliyet en az **2 yıllık** ve 18 yaşından sonra alınmış
- Kiralama **1–60 gün**, alış tarihi bugün veya ileri bir tarih; tutar = gün × günlük ücret
- Durum akışı: Onay bekliyor → Onaylandı → Teslim edildi → İade alındı (yan yollar: İptal, Ret); onay, ret ve iptalde gerekçe zorunlu
- Teslim ve iadede kilometre, yakıt, hasar ve görevli notu; iade kilometresi teslimden küçük olamaz
- **Gecikme:** planlanan iadeden sonraki her takvim günü için bir günlük ücret; ödeme ve depozito simüle edilerek kaydediliyor

Konuşma notu: Her durum değişikliği hem kontrol ediliyor hem de kiralama geçmişine kim, ne zaman ve hangi gerekçeyle yaptı bilgisiyle yazılıyor. Örneğin onaylanmış bir talebin tarihi değişirse talep yeniden onaya düşüyor.

---

## Slayt 6 — Güvenlik

- Parolalar düz metin değil: **PBKDF2-SHA256, 600.000 tur**, her kullanıcıya 24 baytlık rastgele tuz
- Parola karşılaştırması sabit sürede yapılıyor
- **5 hatalı girişten sonra hesap 15 dakika kilitleniyor**
- Unutulan parola: yönetici **30 dakika geçerli, tek kullanımlık** sıfırlama kodu üretiyor; veritabanında yalnızca kodun SHA-256 özeti tutuluyor
- Bağlantı metni proje klasöründe değil: Windows **DPAPI** ile şifrelenmiş dosyada (`%LOCALAPPDATA%\DriveFlow\postgresql.dpapi`); bütün SQL komutları parametreli

Konuşma notu: Veritabanı ele geçirilse bile parolaların kendisi okunamıyor, yalnızca yavaş hesaplanan özetleri var. Bağlantı parolası da yalnızca o Windows hesabının çözebileceği şekilde saklanıyor, bu yüzden projeyi paylaşırken sır sızmıyor.

---

## Slayt 7 — Arayüz ve Kullanıcı Deneyimi

- Mavi-beyaz tema (`Tema.cs`): Lacivert `#0A2540` menü ve başlıklar, Mavi `#1859D6` birincil renk, açık zemin `#F4F7FC`, uyarılar için kehribar
- Kendi çizdiğimiz kontroller: yuvarlak köşeli `YuvarlakPanel` kartlar ve kenarları yumuşatılmış `YuvarlakDugme` düğmeler
- Animasyonlar (`Motion.cs`): pencere yavaşça belirir, sayfalar kayarak gelir, katalog kartları sırayla yükselir, sayılar sayarak dolar, düğmeler üzerine gelince renk değiştirir
- Windows'ta animasyon efektleri kapalıysa veya `DRIVEFLOW_ANIMASYON=0` ise animasyonlar devre dışı
- Katalogda araç görselleri, filtreler ve yüklenebilir araç fotoğrafı

Konuşma notu: Windows Forms'un varsayılan görünümü yerine tutarlı bir renk paleti ve kendi çizdiğimiz yuvarlak kontroller kullandık. Animasyonlar kısa tutuldu ve Windows'un erişilebilirlik ayarına uyuyor.

---

## Slayt 8 — Yönetim Özeti ve Grafikler

- Kartlar: aktif filo, onay bekleyen, teslim edilmiş, aktif üye, iade edilen kiralama sayısı ve toplam gelir
- **Gelir grafiği:** son 6 ayın iade edilmiş kiralama geliri (ücret + gecikme), sütunlar animasyonla yükseliyor
- **Filo grafiği:** müsait / kirada / bakımda halka grafik ve ortada doluluk yüzdesi
- Bütün değerler her açılışta veritabanından canlı hesaplanıyor
- **Gecikenleri gör** düğmesi iadesi geciken kiralamaları filtreliyor

Konuşma notu: Panodaki hiçbir sayı sabit yazılmadı. Hepsi o anki veritabanı kayıtlarından hesaplanıyor. İlk açılışta rastgele örnek veriler üretildiği için grafikler hemen dolu görünüyor.

---

## Slayt 9 — Canlı Demo

1. **Üye demosu → Araç Kataloğu:** bir araç seç; alış bugün, iade yarın
2. **Detay ve kirala:** toplam ücreti göster, talebi oluştur; **Kiralamalarım**'da gör
3. Çıkış → **Yönetici demosu → Kiralama Yönetimi:** gerekçeyle **Onayla**, sonra **Teslim et** ve **İade al** (kilometre, yakıt, hasar, not)
4. **Ödeme / depozito** kaydı → üyeye dön, **Kiralamalarım → Detayları gör:** işlem geçmişi, tahsilat, yazdırılabilir özet
5. **Filo Yönetimi:** fotoğraf ekle veya aracı gerekçesiyle bakıma al, **Bakım geçmişini gör**; **Raporlar:** şube/tarih filtresi ve CSV dışa aktarma

Konuşma notu: Şimdi bir kiralamanın baştan sona yaşam döngüsünü canlı göstereceğim. Aynı gün teslim için alışı bugün, iadeyi yarın seçiyorum. Böylece onaydan hemen sonra teslim de yapılabiliyor.

---

## Slayt 10 — Sık Sorulan Sorular (1)

- **Başka bir veritabanında çalışır mı?** Her PostgreSQL 13+ sunucusunda çalışır (yerel, uzak, bulut): `DRIVEFLOW_PG_CONNECTION` ortam değişkeni tanımlamak yeterli. SQL Server, MySQL veya SQLite'ta çalışmaz; `btree_gist` ile EXCLUDE kısıtı, danışma kilidi, kısmi tekil dizin ve `timestamptz` PostgreSQL'e özgü.
- **Çakışan kiralama nasıl engelleniyor?** İki katman var: önce `RentalStore.IsFree` kontrol ediyor, sonra veritabanındaki `kiralama_tarih_cakismasi` kısıtı aynı aracın açık kiralamalarında tarih kesişimini reddediyor. Yazma işlemleri ayrıca danışma kilidiyle sıraya giriyor.
- **İki kişi aynı anda aynı aracı kiralarsa?** Her yazma işlemi `pg_advisory_xact_lock` ile sıraya girer; ikinci işlem güncel veriyi görür ve "Araç seçilen tarihlerde müsait değil." mesajını alır.

Konuşma notu: Bu sorulara kısa cevabım şu: veritabanı PostgreSQL olmak zorunda, ama hangi PostgreSQL sunucusu olduğu fark etmiyor. Çakışmayı hem kod hem veritabanı engelliyor.

---

## Slayt 11 — Sık Sorulan Sorular (2)

- **Parolalar nasıl saklanıyor?** Tuzlu PBKDF2-SHA256 (600.000 tur) özeti olarak; parolanın kendisi hiçbir yerde tutulmuyor.
- **Veritabanını kim kuruyor?** Bilgisayarda PostgreSQL kuruluysa uygulama ilk açılışta 127.0.0.1:55432 üzerinde kendine ait bir sunucu kuruyor; şemayı ve örnek verileri de kendisi ekliyor. Aynı işi `Database\kurulum.ps1` de yapıyor. Geliştirme bilgisayarında veritabanı pgAdmin'deki PostgreSQL 18 sunucusunda (127.0.0.1:5432) duruyor.
- **Ödeme gerçek mi?** Hayır, ödeme ve depozito yalnızca kayıt olarak tutuluyor (simülasyon); bir ödeme sistemine bağlı değil.
- **Mevcut veriler güncellemede kayboluyor mu?** Hayır; `kurulum` tablosu hangi şema sürümünün uygulandığını tutuyor ve yeni sütunlar mevcut kayıtlar korunarak ekleniyor.

Konuşma notu: Kurulumu mümkün olduğunca otomatik yaptık. PostgreSQL yüklü bir bilgisayarda projeyi açıp F5'e basmak yeterli.

---

## Slayt 12 — Kapanış ve Geliştirme Fikirleri

- Özet: Üye, ofis personeli ve yönetici olmak üzere üç rollü, PostgreSQL tabanlı bir kiralama otomasyonu. Kiralama kuralları veritabanı kısıtlarıyla da korunuyor.
- Geliştirme fikri: gerçek bir ödeme altyapısı ile entegrasyon (şu an simülasyon)
- Geliştirme fikri: sıfırlama kodunun e-posta veya SMS ile gönderilmesi (şu an yönetici kodu üyeye iletiyor)
- Geliştirme fikri: farklı yetkilere sahip birden fazla yönetici rolü
- Teşekkürler, sorular

Konuşma notu: Projede Windows Forms ile kullanıcı dostu bir arayüzü, katmanlı bir mimari ve güvenilir bir veritabanı tasarımıyla birleştirmeye çalıştık. Dinlediğiniz için teşekkür ederim, sorularınızı alabilirim.
