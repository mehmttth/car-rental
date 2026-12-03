-- 0: onay bekliyor, 1: onaylandı, 2: teslim edildi, 3: iade, 4: iptal, 5: ret.
CREATE SCHEMA IF NOT EXISTS driveflow;
CREATE EXTENSION IF NOT EXISTS btree_gist WITH SCHEMA public;

CREATE TABLE IF NOT EXISTS driveflow.uyeler (
    id uuid PRIMARY KEY,
    ad_soyad text NOT NULL,
    eposta text NOT NULL,
    eposta_anahtari text NOT NULL UNIQUE,
    telefon text NOT NULL,
    dogum_tarihi date NOT NULL,
    ehliyet_tarihi date NOT NULL,
    parola_tuzu text NOT NULL,
    parola_ozeti text NOT NULL,
    yonetici boolean NOT NULL DEFAULT false,
    askida boolean NOT NULL DEFAULT false
);

-- 0: kiralamaya açık, 1: bakımda, 2: arşivde.
CREATE TABLE IF NOT EXISTS driveflow.araclar (
    id uuid PRIMARY KEY,
    ad text NOT NULL,
    plaka text NOT NULL,
    sinif text NOT NULL,
    vites text NOT NULL,
    yakit text NOT NULL,
    sube text NOT NULL,
    koltuk smallint NOT NULL CHECK (koltuk BETWEEN 2 AND 9),
    gunluk_ucret numeric(12, 2) NOT NULL CHECK (gunluk_ucret > 0),
    gorsel smallint NOT NULL CHECK (gorsel BETWEEN -1 AND 5),
    durum smallint NOT NULL CHECK (durum BETWEEN 0 AND 2)
);

CREATE UNIQUE INDEX IF NOT EXISTS araclar_plaka_tekil
    ON driveflow.araclar (replace(upper(plaka), ' ', ''));

CREATE TABLE IF NOT EXISTS driveflow.kiralamalar (
    id uuid PRIMARY KEY,
    uye_id uuid NOT NULL REFERENCES driveflow.uyeler (id),
    arac_id uuid NOT NULL REFERENCES driveflow.araclar (id),
    arac_adi text NOT NULL,
    plaka text NOT NULL,
    sube text NOT NULL,
    alis_tarihi date NOT NULL,
    iade_tarihi date NOT NULL,
    gunluk_ucret numeric(12, 2) NOT NULL CHECK (gunluk_ucret > 0),
    durum smallint NOT NULL CHECK (durum BETWEEN 0 AND 5),
    teslim_zamani timestamptz,
    iade_zamani timestamptz,
    CONSTRAINT kiralama_tarihleri CHECK (iade_tarihi - alis_tarihi BETWEEN 1 AND 60),
    CONSTRAINT kiralama_tarih_cakismasi EXCLUDE USING gist (
        arac_id public.gist_uuid_ops WITH =,
        daterange(alis_tarihi, iade_tarihi, '[)') WITH &&
    ) WHERE (durum IN (0, 1, 2))
);

CREATE INDEX IF NOT EXISTS kiralamalar_uye ON driveflow.kiralamalar (uye_id);
CREATE INDEX IF NOT EXISTS kiralamalar_arac ON driveflow.kiralamalar (arac_id);
CREATE UNIQUE INDEX IF NOT EXISTS kiralamalar_aktif_arac_tekil
    ON driveflow.kiralamalar (arac_id) WHERE durum = 2;

CREATE TABLE IF NOT EXISTS driveflow.kurulum (
    surum integer PRIMARY KEY,
    kaynak text NOT NULL,
    kurulum_zamani timestamptz NOT NULL DEFAULT now()
);
