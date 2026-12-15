# Veritabanı kodları

Projede veritabanıyla ilgili bütün dosyalar. Şemanın açıklaması için bkz. [VeritabaniSemasi.md](VeritabaniSemasi.md).

## Dosyalar

| Dosya | Ne yapar | Kimden |
| --- | --- | --- |
| [Database/schema.sql](../arackiralamaotomasyonu/Database/schema.sql) | Şema, `uyeler`, `araclar`, `kiralamalar`, `kurulum` tabloları, çakışma kısıtı | Projede vardı |
| [Database/002_operations.sql](../arackiralamaotomasyonu/Database/002_operations.sql) | Ödeme/depozito sütunları, `arac_kontrolleri`, `kiralama_gecmisi`, `bakim_gecmisi` | Projede vardı |
| [Database/003_profil.sql](../arackiralamaotomasyonu/Database/003_profil.sql) | Sürüm 3: `uyeler.profil_fotografi` sütunu ve 2 MB sınırı | Ben yazdım |
| [Database/004_eposta.sql](../arackiralamaotomasyonu/Database/004_eposta.sql) | Sürüm 4: demo ve örnek üye e-postalarını gmail / hotmail / outlook adreslerine taşır | Ben yazdım |
| [Database/011_roller.sql](../arackiralamaotomasyonu/Database/011_roller.sql) | Sürüm 11: `uyeler.yonetici` yerine `rol` (musteri / personel / yonetici) ve personelin `ofis_id`'si; her ofise tek personel | Ben yazdım |
| [PostgresDatabase.cs](../arackiralamaotomasyonu/PostgresDatabase.cs) | Bağlantı, ilk kurulum, okuma/yazma, kısıt hatalarını Türkçe mesaja çevirme | Projede vardı; otomatik kurulum çağrısını ve sürüm 3 adımını ben ekledim |
| [PostgresOperations.cs](../arackiralamaotomasyonu/PostgresOperations.cs) | Giriş kilidi, parola, fotoğraf, tutanak, ödeme ve geçmiş sorguları | Projede vardı |
| [YerelPostgresKurulumu.cs](../arackiralamaotomasyonu/YerelPostgresKurulumu.cs) | Ayar yoksa yerel PostgreSQL kümesini (127.0.0.1:55432) kurar | Ben yazdım |
| [Database/kurulum.ps1](../arackiralamaotomasyonu/Database/kurulum.ps1) | Aynı yerel kurulumu PowerShell'den yapar; `-Sifirla` ile baştan kurar | Ben yazdım |
| [RentalSeed.cs](../arackiralamaotomasyonu/RentalSeed.cs) | İlk kurulumda rastgele üye, araç ve kiralama üretir | Ben yazdım |

Değişken adlarını Türkçeleştirme dışında SQL dosyalarına ve sorgulara dokunmadım.

## Veritabanını değiştirirken

**Başka bir PostgreSQL sunucusu** (uzak, bulut veya başka bir yerel kurulum): Kod değişmez. `DRIVEFLOW_PG_CONNECTION` ortam değişkenine bağlantı metnini yazmak yeterli. Adımlar [VeritabaniSemasi.md](VeritabaniSemasi.md) dosyasının sonunda.

**Başka bir veritabanı sistemi** (SQL Server, MySQL, SQLite): Şunlar yeniden yazılmalı:

1. `schema.sql` ve `002_operations.sql`: o sistemin SQL söz dizimine çevrilmeli. Tarih çakışması kısıtının (`EXCLUDE ... gist`) çoğu sistemde karşılığı yok; kontrol tetikleyiciyle (trigger) ya da yalnızca uygulama tarafında yapılmalı.
2. `PostgresDatabase.cs` ve `PostgresOperations.cs`: Npgsql yerine o sistemin kitaplığı (ör. SQL Server için `Microsoft.Data.SqlClient`). Danışma kilidi (`pg_advisory_xact_lock`) ve kısıt adına göre hata çevirisi uyarlanmalı.
3. `YerelPostgresKurulumu.cs` ve `kurulum.ps1`: PostgreSQL'e özel; kaldırılmalı ya da yeni sisteme göre yazılmalı.
4. `arackiralamaotomasyonu.csproj`: Npgsql paketi yerine yeni kitaplık.

`RentalStore.cs` ve formlar veritabanına doğrudan bağlı değil; değişmeleri gerekmez.

**Dikkat:** `002_operations.sql` bir kez çalışacak şekilde yazılmış. Uygulama bunu `kurulum` tablosundan takip eder; dosyaları elle bir veritabanına uygulamayın, uygulamanın ilk açılışta kurmasına bırakın.
