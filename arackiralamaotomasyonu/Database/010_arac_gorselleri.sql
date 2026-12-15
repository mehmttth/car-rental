-- Her model için üç renk/açı görseli var: görsel numarası = model * 3 + seçenek (0–17).
-- Eski kayıtlardaki model numarası (0–5), aynı modelin araçları farklı görünsün diye plakaya göre seçeneklere dağıtılır.
ALTER TABLE driveflow.araclar DROP CONSTRAINT araclar_gorsel_check;

UPDATE driveflow.araclar a
SET gorsel = a.gorsel * 3 + s.sira % 3
FROM (
    SELECT id, (row_number() OVER (PARTITION BY gorsel ORDER BY plaka, id) - 1)::int AS sira
    FROM driveflow.araclar
    WHERE gorsel BETWEEN 0 AND 5
) s
WHERE a.id = s.id;

ALTER TABLE driveflow.araclar ADD CONSTRAINT araclar_gorsel_check CHECK (gorsel BETWEEN -1 AND 17);

-- Örnek verideki bazı SUV'lar 7 koltuklu yazılmıştı; filodaki Duster ve 3008 5 koltukludur.
UPDATE driveflow.araclar SET koltuk = 5 WHERE koltuk = 7 AND ad IN ('Dacia Duster', 'Peugeot 3008');
