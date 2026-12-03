ALTER TABLE driveflow.uyeler
    ADD COLUMN IF NOT EXISTS hatali_giris integer NOT NULL DEFAULT 0,
    ADD COLUMN IF NOT EXISTS kilit_bitis timestamptz,
    ADD COLUMN IF NOT EXISTS sifirlama_ozeti text,
    ADD COLUMN IF NOT EXISTS sifirlama_bitis timestamptz;

ALTER TABLE driveflow.araclar
    ADD COLUMN IF NOT EXISTS fotograf bytea,
    ADD CONSTRAINT arac_fotograf_boyutu CHECK (octet_length(fotograf) <= 2097152);

ALTER TABLE driveflow.kiralamalar
    ADD COLUMN IF NOT EXISTS gecikme_ucreti numeric(12,2) NOT NULL DEFAULT 0 CHECK (gecikme_ucreti >= 0),
    ADD COLUMN IF NOT EXISTS odeme_durumu smallint NOT NULL DEFAULT 0 CHECK (odeme_durumu BETWEEN 0 AND 2),
    ADD COLUMN IF NOT EXISTS tahsilat numeric(12,2) NOT NULL DEFAULT 0 CHECK (tahsilat >= 0),
    ADD COLUMN IF NOT EXISTS depozito numeric(12,2) NOT NULL DEFAULT 0 CHECK (depozito >= 0),
    ADD COLUMN IF NOT EXISTS depozito_durumu smallint NOT NULL DEFAULT 0 CHECK (depozito_durumu BETWEEN 0 AND 2);

CREATE TABLE driveflow.arac_kontrolleri (
    kiralama_id uuid NOT NULL REFERENCES driveflow.kiralamalar(id),
    iade boolean NOT NULL,
    kilometre integer NOT NULL CHECK (kilometre BETWEEN 0 AND 2000000),
    yakit smallint NOT NULL CHECK (yakit BETWEEN 0 AND 100),
    hasar text NOT NULL CHECK (length(hasar) <= 500),
    notlar text NOT NULL CHECK (length(notlar) <= 500),
    gorevli_id uuid NOT NULL REFERENCES driveflow.uyeler(id),
    tarih timestamptz NOT NULL DEFAULT now(),
    PRIMARY KEY(kiralama_id, iade)
);

CREATE TABLE driveflow.kiralama_gecmisi (
    sira bigserial PRIMARY KEY,
    kiralama_id uuid NOT NULL REFERENCES driveflow.kiralamalar(id),
    uye_id uuid REFERENCES driveflow.uyeler(id),
    islem text NOT NULL,
    gerekce text NOT NULL CHECK (length(gerekce) <= 500),
    tarih timestamptz NOT NULL DEFAULT now()
);
CREATE INDEX kiralama_gecmisi_kiralama ON driveflow.kiralama_gecmisi(kiralama_id, sira);

CREATE TABLE driveflow.bakim_gecmisi (
    sira bigserial PRIMARY KEY,
    arac_id uuid NOT NULL REFERENCES driveflow.araclar(id),
    gorevli_id uuid NOT NULL REFERENCES driveflow.uyeler(id),
    durum smallint NOT NULL CHECK (durum IN (0, 1, 2)),
    gerekce text NOT NULL CHECK (length(gerekce) BETWEEN 1 AND 500),
    tarih timestamptz NOT NULL DEFAULT now()
);
CREATE INDEX bakim_gecmisi_arac ON driveflow.bakim_gecmisi(arac_id, sira);

INSERT INTO driveflow.kiralama_gecmisi(kiralama_id, uye_id, islem, gerekce)
SELECT id, NULL, 'Eski kayıt', 'Kiralamanın önceki işlem geçmişi bulunmuyor.'
FROM driveflow.kiralamalar;
