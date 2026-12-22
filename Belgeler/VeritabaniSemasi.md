# DriveFlow — Veritabanı Şeması

Veriler PostgreSQL'de, **`driveflow`** şemasında tutulur. PostgreSQL 13+ ve `btree_gist` uzantısı gerekir. Şema dört dosyadan sırayla kurulur: `Database/schema.sql`, `Database/002_operations.sql` `Database/003_profil.sql` (üye profil resmi, `uyeler.profil_fotografi`, en fazla 2 MB) ve `Database/004_eposta.sql` (örnek e-postaları gmail / hotmail / outlook adreslerine taşır). Mevcut bir veritabanı açıldığında eksik sürümler verisi korunarak uygulanır.

## Kurulu veritabanı

Uygulama, bağlantı ayarı olmayan bir bilgisayarda ilk açılışta kendine ait bir veritabanı kurar:

| | |
| --- | --- |
| Sunucu | `127.0.0.1:55432` (yalnızca bu bilgisayar) |
| Veritabanı / şema | `driveflow` / `driveflow` |
| Şema sahibi | `driveflow_owner`: tabloları kurar ve sürüm güncellemelerini yapar. Uygulama bu rolü yalnız açılışta kullanır. |
| Uygulama rolü | `driveflow_app`: günlük bağlantı. Yalnız okur, ekler ve günceller; tablo oluşturamaz, kayıt silemez, sürüm tablosuna yazamaz. |
| Veri klasörü | `%LOCALAPPDATA%\DriveFlow\pgdata` |
| Kodlama | UTF8 |
| Bağlantı bilgisi | `%LOCALAPPDATA%\DriveFlow\postgresql.dpapi` (uygulama rolü) ve `postgresql-owner.dpapi` (şema sahibi); ikisi de Windows hesabına bağlı şifreli |

- Sunucu kapalıysa uygulama açılırken kendisi başlatır (`postgresql-server.txt` varsa).
- Sürüm 11 öncesi kurulumlarda veritabanının sahibi `driveflow_app` idi. Uygulama ilk açılışta `driveflow_owner` rolünü açar ve sahipliği ona devreder (`YerelPostgresKurulumu.SahipRolunuAyir`).
- Kurulumu yapan kod `YerelPostgresKurulumu.cs` dosyasında. Aynı işi `Database\kurulum.ps1` betiği de yapar; `-Sifirla` anahtarı veritabanını silip baştan kurar.
- İlk kurulumda rastgele örnek veri eklenir. Bir örnek kurulumda tablolardaki kayıt sayıları şöyleydi: **10 üye, 18 araç, 186 kiralama**. Kiralamaların çoğu iade edilmiş, bir kısmı aktif, bekleyen veya iptal durumunda.

**Geliştirme bilgisayarında (22 Aralık 2026'dan beri)** veritabanı, pgAdmin'de görünen asıl PostgreSQL 18 servisindedir: `127.0.0.1:5432`, veritabanı `driveflow`. Tablolar **PostgreSQL 18 → Databases → driveflow → Schemas → driveflow → Tables** altındadır. Roller, şema ve sorgular aynıdır; yalnız bağlantı ayarı değişti. Sunucuyu uygulama değil Windows hizmeti (`postgresql-x64-18`) başlatır. `postgresql-server.txt` bulunmadığı için `kurulum.ps1` bu kurulumda hiçbir şeyi değiştirmez.

**Uygulamanın kendi kurduğu sunucuyu pgAdmin ile açmak:** Sunucu `127.0.0.1`, port `55432`, kullanıcı `driveflow_app`. Parolayı PowerShell'de şu komutla görebilirsiniz:

```powershell
Add-Type -AssemblyName System.Security
[Text.Encoding]::UTF8.GetString([Security.Cryptography.ProtectedData]::Unprotect([Convert]::FromBase64String((Get-Content "$env:LOCALAPPDATA\DriveFlow\postgresql.dpapi")), $null, 'CurrentUser'))
```

## İlişki diyagramı

```mermaid
erDiagram
    uyeler ||--o{ kiralamalar : "uye_id"
    araclar ||--o{ kiralamalar : "arac_id"
    kiralamalar ||--o{ arac_kontrolleri : "kiralama_id"
    kiralamalar ||--o{ kiralama_gecmisi : "kiralama_id"
    araclar ||--o{ bakim_gecmisi : "arac_id"
    uyeler ||--o{ bakim_gecmisi : "gorevli_id"

    uyeler {
        uuid id PK
        text ad_soyad
        text eposta_anahtari UK
        text telefon
        date dogum_tarihi
        date ehliyet_tarihi
        text parola_ozeti
        text rol
        bigint ofis_id FK
        boolean askida
    }
    araclar {
        uuid id PK
        text ad
        text plaka UK
        text sinif
        text sube
        numeric gunluk_ucret
        smallint durum
        bytea fotograf
    }
    kiralamalar {
        uuid id PK
        uuid uye_id FK
        uuid arac_id FK
        date alis_tarihi
        date iade_tarihi
        numeric gunluk_ucret
        smallint durum
        numeric gecikme_ucreti
        smallint odeme_durumu
    }
    arac_kontrolleri {
        uuid kiralama_id PK
        boolean iade PK
        integer kilometre
        smallint yakit
        text hasar
    }
    kiralama_gecmisi {
        bigserial sira PK
        uuid kiralama_id FK
        text islem
        text gerekce
    }
    bakim_gecmisi {
        bigserial sira PK
        uuid arac_id FK
        smallint durum
        text gerekce
    }
    kurulum {
        integer surum PK
        text kaynak
    }
```

Diyagramda yalnızca önemli sütunlar var; tamamı `Database/*.sql` dosyalarında.

## Tablolar

| Tablo | İçerik | Önemli kurallar |
| --- | --- | --- |
| `uyeler` | Müşteri, personel ve yönetici hesapları | E-posta büyük/küçük harften bağımsız tekil. Parola PBKDF2-SHA256 (600.000 tur) ile özetlenir. 5 hatalı girişte 15 dk kilit. `rol` yalnız `musteri`, `personel` veya `yonetici` olabilir. Personelin `ofis_id`'si dolu olmak zorunda, diğerlerinde boş; her ofisin tek personel hesabı olur (`uyeler_ofis_personeli_tekil`). |
| `araclar` | Filo | Plaka boşluktan bağımsız tekil. Koltuk 2–9, ücret > 0, fotoğraf en fazla 2 MB. |
| `kiralamalar` | Talepler ve sözleşmeler | Süre 1–60 gün. Aynı araçta tarihleri çakışan açık kiralama olamaz (aşağıda). |
| `arac_kontrolleri` | Teslim ve iade tutanakları | Her kiralamada en fazla bir teslim, bir iade. Kilometre, yakıt %, hasar. |
| `kiralama_gecmisi` | Kiralamadaki her işlem | Onay, ret ve iptalde gerekçe zorunlu. |
| `bakim_gecmisi` | Araç durum değişiklikleri | Kim, ne zaman, hangi gerekçeyle. |
| `kurulum` | Uygulanan şema sürümleri | Sürüm 1–11 birer kez uygulanır. Uygulama rolü bu tabloyu yalnız okuyabilir. |

## Durum kodları

| Alan | 0 | 1 | 2 | 3 | 4 | 5 |
| --- | --- | --- | --- | --- | --- | --- |
| `kiralamalar.durum` | Onay bekliyor | Onaylandı | Teslim edildi | İade alındı | İptal | Ret |
| `araclar.durum` | Kiralamaya açık | Bakımda | Arşivde | | | |
| `odeme_durumu`, `depozito_durumu` | Bekliyor | Ödendi / Alındı | İade edildi | | | |

## Çakışma kuralı

```sql
CONSTRAINT kiralama_tarih_cakismasi EXCLUDE USING gist (
    arac_id WITH =, daterange(alis_tarihi, iade_tarihi, '[)') WITH &&
) WHERE (durum IN (0, 1, 2))
```

Aynı araç için tarihleri kesişen iki **açık** kiralama (bekleyen, onaylı, teslim edilmiş) veritabanına yazılamaz. İade günü bir sonraki kiralamanın alış günü olabilir. Ayrıca bir araç aynı anda yalnızca bir kiralamada "teslim edildi" durumunda olabilir (`kiralamalar_aktif_arac_tekil`). Uygulama bu kontrolleri önce kendi tarafında da yapar; veritabanı son güvencedir.

## Başka bir veritabanına bağlanmak

Uygulama herhangi bir PostgreSQL 13+ sunucusunda (yerel, uzak veya bulut) çalışır:

1. Sunucuda rol ve veritabanını oluşturun, ardından `psql` içinde `\password driveflow_app` ile parola verin:
   ```sql
   CREATE ROLE driveflow_app LOGIN;
   CREATE DATABASE driveflow OWNER driveflow_app;
   ```
2. Windows kullanıcı ortam değişkeni `DRIVEFLOW_PG_CONNECTION` ekleyin:
   `Host=SUNUCU;Port=5432;Database=driveflow;Username=driveflow_app;Password=KENDI_PAROLANIZ`
3. Visual Studio'yu yeniden açıp **F5**'e basın. İlk bağlantıda şema kurulur; veritabanı boşsa örnek veriler eklenir.

Değişken tanımlıyken yerel 55432 sunucusu kullanılmaz.

İsteğe bağlı: şema güncellemelerini ayrı bir sahip rolüyle yapmak için `DRIVEFLOW_PG_OWNER_CONNECTION` değişkenine sahip rolün bağlantı metnini yazın. Uygulama güncellemeleri bu rolle yapar ve `driveflow_app` rolüne yalnız okuma, ekleme ve güncelleme yetkisi verir. Tanımlı değilse her şey `DRIVEFLOW_PG_CONNECTION` rolüyle yapılır.

SQL Server, MySQL veya SQLite ile **çalışmaz**. Kod PostgreSQL'e özgü özellikler kullanır: `EXCLUDE` kısıtı ve `btree_gist`, kısmi tekil dizin, `pg_advisory_xact_lock` ve Npgsql bağlantı kitaplığı.
