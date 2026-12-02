# DriveFlow — Arayüz Tasarımı

Mavi-beyaz yeniden tasarımın kaynak dosyaları. Canlı tasarım tuvali: https://claude.ai/artifact/2NL138wD3cUb8G3uYgsJQz (yalnızca sahibine açık; paylaşmak için sayfadaki Paylaş menüsü).

## İçerik

| Dosya | Ekran |
| --- | --- |
| `Main.dc.html` | Giriş |
| `Panel.dc.html` | Yönetim özeti (göstergeler, gelir ve filo grafikleri) |
| `Katalog.dc.html` | Üye araç kataloğu |
| `Stil.dc.html` | Renk ve yazı rehberi |
| `canvas.json` | Tuvaldeki pano yerleşimi |
| `DriveFlowTasarim.zip` | Yukarıdakilerin tek paket hali |

`.dc.html` dosyaları tasarım tuvalinin biçimidir; tarayıcıda tek başına açıldığında eksik görünür. Tasarımdaki fotoğraflar projedeki `arackiralamaotomasyonu/Assets` klasöründen alınmıştır (`hero.jpg`, `thumb-0…5.jpg`).

## Renkler

| Ad | Kod | Kullanım |
| --- | --- | --- |
| Lacivert | `#0A2540` | Menü, başlıklar |
| Marka mavisi | `#1859D6` | Birincil düğme, seçili menü |
| Koyu mavi | `#0F44A8` | Bağlantı, üzerine gelme |
| Açık mavi | `#8DB4F2` | Grafik vurgusu |
| Buz mavisi | `#EEF4FD` | Hafif zemin, demo düğmeleri |
| Sayfa zemini | `#F4F7FC` | Arka plan |
| Çizgi | `#DCE5F2` | Kart kenarlığı |
| Kehribar | `#F5A524` | Uyarı (bakımda, iade takibi) |

WinForms'taki karşılıkları `arackiralamaotomasyonu/Tema.cs` dosyasında.

## Yazı tipi ve biçim

- Tasarımda başlıklar Manrope, metinler Inter. Uygulamada Windows'ta hazır olan Segoe UI kullanılıyor.
- Köşe yarıçapı: düğme 10 px, kart 14–16 px, rozet tam yuvarlak.
