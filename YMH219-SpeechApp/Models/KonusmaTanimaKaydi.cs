using System;

namespace YMH219_SpeechApp.Models
{
    // Tanınan her konuşma ifadesinin zaman, güven oranı ve metin bilgilerini tutar
    public class KonusmaTanimaKaydi
    {
        public DateTime ZamanDamgasi { get; set; }
        public string TaninanMetin { get; set; }
        public float GuvenSkoru { get; set; }
        public string Kaynak { get; set; }
        public string Kultur { get; set; }

        public KonusmaTanimaKaydi()
        {
            ZamanDamgasi = DateTime.Now;
            TaninanMetin = string.Empty;
            GuvenSkoru = 0f;
            Kaynak = "Mikrofon";
            Kultur = string.Empty;
        }

        public KonusmaTanimaKaydi(
            string taninanMetin,
            float guvenSkoru,
            string kaynak,
            string kultur,
            DateTime zamanDamgasi)
        {
            TaninanMetin = taninanMetin != null ? taninanMetin : string.Empty;

            if (guvenSkoru < 0f)
            {
                GuvenSkoru = 0f;
            }
            else if (guvenSkoru > 1f)
            {
                GuvenSkoru = 1f;
            }
            else
            {
                GuvenSkoru = guvenSkoru;
            }

            Kaynak = string.IsNullOrWhiteSpace(kaynak) ? "Mikrofon" : kaynak;
            Kultur = kultur != null ? kultur : string.Empty;
            ZamanDamgasi = zamanDamgasi;
        }

        public string FormatliGosterim()
        {
            float sinirliSkor = GuvenSkoru;
            if (sinirliSkor < 0f)
            {
                sinirliSkor = 0f;
            }
            else if (sinirliSkor > 1f)
            {
                sinirliSkor = 1f;
            }

            int guvenYuzdesi = (int)Math.Round(sinirliSkor * 100f);
            return "[" + ZamanDamgasi.ToString("HH:mm:ss") + "] (%" + guvenYuzdesi + " Güven - " + Kaynak + "): " + TaninanMetin;
        }

        public override string ToString()
        {
            return FormatliGosterim();
        }
    }
}
