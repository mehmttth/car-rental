ALTER TABLE driveflow.araclar
    ADD COLUMN aylik_1_2 numeric(12,2) CHECK (aylik_1_2 > 0),
    ADD COLUMN aylik_3_4 numeric(12,2) CHECK (aylik_3_4 > 0),
    ADD COLUMN aylik_5_6 numeric(12,2) CHECK (aylik_5_6 > 0);

ALTER TABLE driveflow.kiralamalar
    ADD COLUMN paket_ay smallint NOT NULL DEFAULT 0,
    ADD COLUMN paket_aylik_ucret numeric(12,2) NOT NULL DEFAULT 0,
    DROP CONSTRAINT kiralama_tarihleri,
    ADD CONSTRAINT kiralama_tarihleri CHECK (
        (paket_ay = 0 AND paket_aylik_ucret = 0 AND iade_tarihi - alis_tarihi BETWEEN 1 AND 60)
        OR (paket_ay BETWEEN 1 AND 6 AND paket_aylik_ucret > 0
            AND sirket_unvani IS NOT NULL AND hafta_sonu_indirim_yuzdesi = 0
            AND iade_tarihi = (alis_tarihi + make_interval(months => paket_ay))::date)
    );
