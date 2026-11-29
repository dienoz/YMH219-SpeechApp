using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using YMH219_SpeechApp.Models;

namespace YMH219_SpeechApp.Services
{
    // Metin dosyalarını (.txt) okuma ve kaydetme işlemlerini yürüten sınıf
    public class MetinDosyaServisi
    {
        public void KonusmaMetniniKaydet(
            string dosyaYolu,
            string taninanMetin,
            List<KonusmaTanimaKaydi>? gecmisKayitlar)
        {
            if (string.IsNullOrWhiteSpace(dosyaYolu))
            {
                throw new ArgumentException("Kaydedilecek dosya yolu boş olamaz.", "dosyaYolu");
            }

            string? klasorYolu = Path.GetDirectoryName(dosyaYolu);
            if (!string.IsNullOrWhiteSpace(klasorYolu) && !Directory.Exists(klasorYolu))
            {
                Directory.CreateDirectory(klasorYolu);
            }

            int kayitSayisi = gecmisKayitlar != null ? gecmisKayitlar.Count : 0;
            UTF8Encoding utf8Kodlama = new UTF8Encoding(true);

            using (StreamWriter writer = new StreamWriter(dosyaYolu, false, utf8Kodlama))
            {
                writer.WriteLine("------------------------------------------------------------");
                writer.WriteLine("YMH 219 - Konuşma Tanıma (Speech-to-Text) Kayıt Çıktısı");
                writer.WriteLine("Tarih : " + DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss"));
                writer.WriteLine("Kayıt Sayısı : " + kayitSayisi);
                writer.WriteLine("------------------------------------------------------------");
                writer.WriteLine();
                writer.WriteLine("Dönüştürülen Metin:");
                writer.WriteLine(string.IsNullOrWhiteSpace(taninanMetin) ? "(Metin bulunmuyor)" : taninanMetin.Trim());

                if (gecmisKayitlar != null && gecmisKayitlar.Count > 0)
                {
                    writer.WriteLine();
                    writer.WriteLine("Zaman Damgalı Tanıma Geçmişi:");
                    foreach (KonusmaTanimaKaydi kayit in gecmisKayitlar)
                    {
                        writer.WriteLine(kayit.FormatliGosterim());
                    }
                }
            }
        }

        public void MetinKaydet(string dosyaYolu, string icerik)
        {
            if (string.IsNullOrWhiteSpace(dosyaYolu))
            {
                throw new ArgumentException("Dosya yolu boş olamaz.", "dosyaYolu");
            }

            string? klasorYolu = Path.GetDirectoryName(dosyaYolu);
            if (!string.IsNullOrWhiteSpace(klasorYolu) && !Directory.Exists(klasorYolu))
            {
                Directory.CreateDirectory(klasorYolu);
            }

            UTF8Encoding utf8Kodlama = new UTF8Encoding(true);
            using (StreamWriter writer = new StreamWriter(dosyaYolu, false, utf8Kodlama))
            {
                writer.Write(icerik != null ? icerik : string.Empty);
            }
        }

        public string MetinOku(string dosyaYolu)
        {
            if (string.IsNullOrWhiteSpace(dosyaYolu) || !File.Exists(dosyaYolu))
            {
                throw new FileNotFoundException("Okunacak metin dosyası bulunamadı.", dosyaYolu);
            }

            using (StreamReader reader = new StreamReader(dosyaYolu, Encoding.UTF8, true))
            {
                return reader.ReadToEnd();
            }
        }
    }
}
