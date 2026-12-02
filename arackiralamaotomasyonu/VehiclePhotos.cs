using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

namespace arackiralamaotomasyonu
{
    internal static class VehiclePhotos
    {
        internal static byte[] ReadUpload(string yol)
        {
            using (var dosya = File.OpenRead(yol))
            {
                if (dosya.Length > 10 * 1024 * 1024) throw new InvalidOperationException("En fazla 10 MB boyutunda bir JPEG veya PNG seçin.");
                try
                {
                    using (var kaynak = Image.FromStream(dosya, false, true))
                    {
                        if (kaynak.RawFormat.Guid != ImageFormat.Jpeg.Guid && kaynak.RawFormat.Guid != ImageFormat.Png.Guid)
                            throw new InvalidOperationException("Yalnızca JPEG ve PNG dosyaları kullanılabilir.");
                        if (kaynak.Width > 7000 || kaynak.Height > 7000 || (long)kaynak.Width * kaynak.Height > 24000000)
                            throw new InvalidOperationException("Fotoğraf çözünürlüğü çok büyük.");
                        double oran = Math.Min(1, 1000.0 / Math.Max(kaynak.Width, kaynak.Height));
                        using (var boyutlandirilmis = new Bitmap(Math.Max(1, (int)(kaynak.Width * oran)), Math.Max(1, (int)(kaynak.Height * oran))))
                        using (var cizim = Graphics.FromImage(boyutlandirilmis))
                        using (var tampon = new MemoryStream())
                        {
                            cizim.Clear(Color.White);
                            cizim.InterpolationMode = InterpolationMode.HighQualityBicubic;
                            cizim.DrawImage(kaynak, 0, 0, boyutlandirilmis.Width, boyutlandirilmis.Height);
                            boyutlandirilmis.Save(tampon, ImageFormat.Jpeg);
                            return tampon.ToArray();
                        }
                    }
                }
                catch (ArgumentException) { throw new InvalidOperationException("Fotoğraf dosyası okunamadı."); }
            }
        }

        internal static Image Decode(byte[] baytlar)
        {
            if (baytlar == null) return null;
            using (var akis = new MemoryStream(baytlar))
            using (var kaynak = Image.FromStream(akis)) return new Bitmap(kaynak);
        }
    }
}
