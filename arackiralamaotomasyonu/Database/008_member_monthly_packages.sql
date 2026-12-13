ALTER TABLE driveflow.kiralamalar
    DROP CONSTRAINT kiralama_tarihleri,
    ADD CONSTRAINT kiralama_tarihleri CHECK (
        (paket_ay = 0 AND paket_aylik_ucret = 0 AND iade_tarihi - alis_tarihi BETWEEN 1 AND 60)
        OR (paket_ay BETWEEN 1 AND 6 AND paket_aylik_ucret > 0
            AND hafta_sonu_indirim_yuzdesi = 0
            AND iade_tarihi = (alis_tarihi + make_interval(months => paket_ay))::date)
    );
