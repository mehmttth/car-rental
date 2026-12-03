-- Sürüm 3: üye profil resmi. Mevcut kayıtlar korunur; resim yoksa sütun boş kalır.
ALTER TABLE driveflow.uyeler
    ADD COLUMN IF NOT EXISTS profil_fotografi bytea;

ALTER TABLE driveflow.uyeler
    ADD CONSTRAINT uye_fotograf_boyutu CHECK (octet_length(profil_fotografi) <= 2097152);
