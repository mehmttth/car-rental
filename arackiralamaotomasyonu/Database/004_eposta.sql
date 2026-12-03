-- Sürüm 4: örnek e-posta adresleri gerçekçi alan adlarına taşınır (uygulama e-posta göndermez).
-- ornek.test uzantılı örnek üyeler gmail / hotmail / outlook arasından rastgele birine geçer.
UPDATE driveflow.uyeler
    SET eposta = split_part(eposta, '@', 1) || '@' ||
                 (ARRAY['gmail.com', 'hotmail.com', 'outlook.com'])[1 + floor(random() * 3)::int]
    WHERE eposta_anahtari LIKE '%@ORNEK.TEST';
UPDATE driveflow.uyeler SET eposta_anahtari = upper(trim(eposta))
    WHERE eposta_anahtari <> upper(trim(eposta));
