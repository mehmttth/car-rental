-- Sürüm 4: örnek e-posta adresleri gerçekçi alan adlarına taşınır (uygulama e-posta göndermez).
-- Demo hesapları sabit adreslere, rastgele örnek üyeler gmail / hotmail / outlook arasından rastgele birine geçer.
UPDATE rotarent.uyeler SET eposta = 'driveflow.admin@outlook.com'
    WHERE eposta_anahtari = 'ADMIN@ROTARENT.TEST';
UPDATE rotarent.uyeler SET eposta = 'deniz.kaya@gmail.com'
    WHERE eposta_anahtari = 'UYE@ROTARENT.TEST';
UPDATE rotarent.uyeler
    SET eposta = split_part(eposta, '@', 1) || '@' ||
                 (ARRAY['gmail.com', 'hotmail.com', 'outlook.com'])[1 + floor(random() * 3)::int]
    WHERE eposta_anahtari LIKE '%@ORNEK.TEST';
UPDATE rotarent.uyeler SET eposta_anahtari = upper(trim(eposta))
    WHERE eposta_anahtari <> upper(trim(eposta));
