-- Hesap rolleri: yonetici, personel, musteri. Personel bir ofise bağlıdır ve her ofisin tek personel hesabı olur.
-- Personel hesaplarını uygulama açılışta oluşturur (parola özeti uygulamada hesaplanır).
ALTER TABLE driveflow.uyeler
    ADD COLUMN rol text NOT NULL DEFAULT 'musteri',
    ADD COLUMN ofis_id bigint REFERENCES driveflow.ofisler(id);

UPDATE driveflow.uyeler SET rol = 'yonetici' WHERE yonetici;

ALTER TABLE driveflow.uyeler DROP COLUMN yonetici;

ALTER TABLE driveflow.uyeler
    ADD CONSTRAINT uyeler_rol_check CHECK (rol IN ('yonetici', 'personel', 'musteri')),
    ADD CONSTRAINT uyeler_personel_ofisi CHECK ((rol = 'personel') = (ofis_id IS NOT NULL));

CREATE UNIQUE INDEX uyeler_ofis_personeli_tekil ON driveflow.uyeler (ofis_id) WHERE rol = 'personel';
