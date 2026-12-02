# DriveFlow — Veritabanı Şeması

Veriler PostgreSQL'de, **`rotarent`** şemasında tutulur. PostgreSQL 13+ ve `btree_gist` uzantısı gerekir. Şema üç dosyadan sırayla kurulur: `Database/schema.sql`, `Database/002_operations.sql` `Database/003_profil.sql` (üye profil resmi, `uyeler.profil_fotografi`, en fazla 2 MB) ve `Database/004_eposta.sql` (örnek e-postaları gmail / hotmail / outlook adreslerine taşır). Sürüm 5 SQL dosyası değil, uygulama içinden çalışır: eski demo parolalarını (`RotaAdmin26!`, `RotaUye26!`) DriveFlow parolalarıyla (`DriveFlowAdmin26!`, `DriveFlowUye26!`) değiştirir; parolasını kendisi değiştirmiş hesaplara dokunmaz. Mevcut bir veritabanı açıldığında eksik sürümler verisi korunarak uygulanır.

## Kurulu veritabanı

Bu bilgisayarda uygulama, ilk açılışta PostgreSQL 18 ile kendine ait bir veritabanı kurar:

| | |
| --- | --- |
| Sunucu | `127.0.0.1:55432` (yalnızca bu bilgisayar) |
| Veritabanı / şema | `rotarent` / `rotarent` |
| Uygulama rolü | `rotarent_app` (rastgele parolalı, veritabanının sahibi) |
| Veri klasörü | `%LOCALAPPDATA%\RotaRent\pgdata` |
| Kodlama | UTF8 |
| Bağlantı bilgisi | `%LOCALAPPDATA%\RotaRent\postgresql.dpapi` (Windows hesabına bağlı şifreli) |

- Sunucu kapalıysa uygulama açılırken kendisi başlatır.
- Kurulumu yapan kod `YerelPostgresKurulumu.cs` dosyasında. Aynı işi `Database\kurulum.ps1` betiği de yapar; `-Sifirla` anahtarı veritabanını silip baştan kurar.
- İlk kurulumda rastgele örnek veri eklenir. Bir örnek kurulumda tablolardaki kayıt sayıları şöyleydi: **10 üye, 18 araç, 186 kiralama**. Kiralamaların çoğu iade edilmiş, bir kısmı aktif, bekleyen veya iptal durumunda.

**pgAdmin ile açmak:** Sunucu `127.0.0.1`, port `55432`, kullanıcı `rotarent_app`. Parolayı PowerShell'de şu komutla görebilirsiniz:

```powershell
Add-Type -AssemblyName System.Security
[Text.Encoding]::UTF8.GetString([Security.Cryptography.ProtectedData]::Unprotect([Convert]::FromBase64String((Get-Content "$env:LOCALAPPDATA\RotaRent\postgresql.dpapi")), $null, 'CurrentUser'))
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
        boolean yonetici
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
| `uyeler` | Üye ve yönetici hesapları | E-posta büyük/küçük harften bağımsız tekil. Parola PBKDF2-SHA256 (600.000 tur) ile özetlenir. 5 hatalı girişte 15 dk kilit. |
| `araclar` | Filo | Plaka boşluktan bağımsız tekil. Koltuk 2–9, ücret > 0, fotoğraf en fazla 2 MB. |
| `kiralamalar` | Talepler ve sözleşmeler | Süre 1–60 gün. Aynı araçta tarihleri çakışan açık kiralama olamaz (aşağıda). |
| `arac_kontrolleri` | Teslim ve iade tutanakları | Her kiralamada en fazla bir teslim, bir iade. Kilometre, yakıt %, hasar. |
| `kiralama_gecmisi` | Kiralamadaki her işlem | Onay, ret ve iptalde gerekçe zorunlu. |
| `bakim_gecmisi` | Araç durum değişiklikleri | Kim, ne zaman, hangi gerekçeyle. |
| `kurulum` | Uygulanan şema sürümleri | Sürüm 1–5 birer kez uygulanır. |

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

1. Sunucuda rol ve veritabanını oluşturun, ardından `psql` içinde `\password rotarent_app` ile parola verin:
   ```sql
   CREATE ROLE rotarent_app LOGIN;
   CREATE DATABASE rotarent OWNER rotarent_app;
   ```
2. Windows kullanıcı ortam değişkeni `ROTARENT_PG_CONNECTION` ekleyin:
   `Host=SUNUCU;Port=5432;Database=rotarent;Username=rotarent_app;Password=KENDI_PAROLANIZ`
3. Visual Studio'yu yeniden açıp **F5**'e basın. İlk bağlantıda şema kurulur; veritabanı boşsa örnek veriler eklenir.

Değişken tanımlıyken yerel 55432 sunucusu kullanılmaz.

SQL Server, MySQL veya SQLite ile **çalışmaz**. Kod PostgreSQL'e özgü özellikler kullanır: `EXCLUDE` kısıtı ve `btree_gist`, kısmi tekil dizin, `pg_advisory_xact_lock` ve Npgsql bağlantı kitaplığı.
