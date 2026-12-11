ALTER TABLE driveflow.kiralamalar
    ADD COLUMN hafta_sonu_indirim_yuzdesi smallint NOT NULL DEFAULT 0
        CHECK (hafta_sonu_indirim_yuzdesi BETWEEN 0 AND 100),
    ADD COLUMN sirket_unvani text,
    ADD COLUMN vergi_numarasi text,
    ADD CONSTRAINT kiralamalar_sirket_bilgisi CHECK (
        (sirket_unvani IS NULL AND vergi_numarasi IS NULL)
        OR (sirket_unvani IS NOT NULL AND vergi_numarasi IS NOT NULL
            AND char_length(btrim(sirket_unvani)) BETWEEN 1 AND 160
            AND vergi_numarasi ~ '^[0-9]{10}$')
    );
