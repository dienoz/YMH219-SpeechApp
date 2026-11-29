using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Speech.Recognition;
using System.Text.Json;
using System.Threading.Tasks;
using NAudio.Wave;
using Vosk;
using YMH219_SpeechApp.Models;

namespace YMH219_SpeechApp.Services
{
    // Dinleme veya WAV işleme tamamlandığında gönderilen olay verisi
    public class DinlemeTamamlandiEventArgs : EventArgs
    {
        public string Kaynak { get; set; } = string.Empty;
        public int TaninanIfadeSayisi { get; set; }
        public bool IptalEdildi { get; set; }
        public string? HataMesaji { get; set; }
    }

    // İşlem sonucu bilgisini taşıyan yardımcı sınıf
    public class TanimaBaslatmaSonucu
    {
        public bool Basarili { get; set; }
        public string KisaMesaj { get; set; } = string.Empty;
        public string DetayliMesaj { get; set; } = string.Empty;
    }

    // Vosk çevrimdışı Türkçe/İngilizce modelleri ve Windows SAPI üzerinden konuşma tanıyan servis sınıfı
    public class KonusmaTanimaServisi : IDisposable
    {
        private const string VoskTrMotorId = "vosk:tr-TR";
        private const string VoskEnMotorId = "vosk:en-US";
        private const string VoskTrKlasorAdi = "vosk-model-small-tr-0.3";
        private const string VoskEnKlasorAdi = "vosk-model-small-en-us-0.15";
        private const string VoskTrIndirmeAdresi = "https://alphacephei.com/vosk/models/vosk-model-small-tr-0.3.zip";
        private const string VoskEnIndirmeAdresi = "https://alphacephei.com/vosk/models/vosk-model-small-en-us-0.15.zip";

        private readonly object _voskKilidi = new object();
        private readonly Dictionary<string, Model> _yukluVoskModelleri = new Dictionary<string, Model>(StringComparer.OrdinalIgnoreCase);

        private WaveInEvent? _waveIn;
        private VoskRecognizer? _voskRecognizer;
        private SpeechRecognitionEngine? _sapiEngine;
        private Task? _aktifWavGorevi;

        private string _seciliMotorId = VoskTrMotorId;
        private string _aktifKultur = "tr-TR";
        private string _aktifKaynak = "Mikrofon";
        private string _sonAnlikTahmin = string.Empty;
        private int _oturumTaninanIfadeSayisi;
        private bool _durdurmaIstendi;
        private bool _disposed;

        public event EventHandler<KonusmaTanimaKaydi>? KonusmaTanindi;
        public event EventHandler<string>? AnlikTahminGuncellendi;
        public event EventHandler<int>? SesSeviyesiGuncellendi;
        public event EventHandler<string>? DurumBilgisiGuncellendi;
        public event EventHandler<DinlemeTamamlandiEventArgs>? DinlemeTamamlandi;

        public bool DinleniyorMu { get; private set; }

        public string AktifKaynak
        {
            get { return _aktifKaynak; }
        }

        public KonusmaTanimaServisi()
        {
            try
            {
                Vosk.Vosk.SetLogLevel(-1);
            }
            catch
            {
            }
        }

        public List<TanimaMotorBilgisi> TanimaMotorlariniGetir()
        {
            TemizlenmisMiKontrolEt();

            List<TanimaMotorBilgisi> liste = new List<TanimaMotorBilgisi>();
            liste.Add(new TanimaMotorBilgisi(
                VoskTrMotorId,
                "tr-TR",
                "Türkçe (Türkiye) [tr-TR] - Vosk Çevrimdışı Modeli",
                true));
            liste.Add(new TanimaMotorBilgisi(
                VoskEnMotorId,
                "en-US",
                "İngilizce (ABD) [en-US] - Vosk Çevrimdışı Modeli",
                true));

            List<RecognizerInfo> calisanSapiMotorlari = YukluTanimaMotorlariniGetir();
            for (int i = 0; i < calisanSapiMotorlari.Count; i++)
            {
                RecognizerInfo sapi = calisanSapiMotorlari[i];
                string motorId = "sapi:" + sapi.Id;
                string gorunenAd = sapi.Culture.DisplayName + " [" + sapi.Culture.Name + "] - Windows SAPI (" + sapi.Name + ")";
                liste.Add(new TanimaMotorBilgisi(motorId, sapi.Culture.Name, gorunenAd, false));
            }

            return liste;
        }

        // Yalnızca gerçekte başlatılabilen (bozuk kayıt defteri kalıntısı olmayan) SAPI motorlarını döndürür
        public List<RecognizerInfo> YukluTanimaMotorlariniGetir()
        {
            TemizlenmisMiKontrolEt();

            List<RecognizerInfo> calisanMotorlar = new List<RecognizerInfo>();
            try
            {
                foreach (RecognizerInfo motor in SpeechRecognitionEngine.InstalledRecognizers())
                {
                    if (motor != null && SapiMotorCalisiyorMu(motor))
                    {
                        calisanMotorlar.Add(motor);
                    }
                }
            }
            catch
            {
            }

            return calisanMotorlar;
        }

        public void MotorSec(string motorId)
        {
            TemizlenmisMiKontrolEt();

            if (string.IsNullOrWhiteSpace(motorId))
            {
                return;
            }

            if (DinleniyorMu)
            {
                DinlemeyiDurdur();
            }

            _seciliMotorId = motorId.Trim();
        }

        public async Task<TanimaBaslatmaSonucu> MikrofonDinlemeyiBaslatAsync()
        {
            TemizlenmisMiKontrolEt();
            DinlemeyiDurdur();

            if (_seciliMotorId.StartsWith("sapi:", StringComparison.OrdinalIgnoreCase))
            {
                string sapiId = _seciliMotorId.Substring(5);
                return SapiMikrofonBaslat(sapiId);
            }

            TanimaBaslatmaSonucu sonuc = new TanimaBaslatmaSonucu();

            int mikrofonSayisi = 0;
            try
            {
                mikrofonSayisi = WaveInEvent.DeviceCount;
            }
            catch (Exception ex)
            {
                MikrofonErisimHatasiOlustur(ex, out string kisaHata, out string detayHata);
                sonuc.Basarili = false;
                sonuc.KisaMesaj = kisaHata;
                sonuc.DetayliMesaj = detayHata;
                return sonuc;
            }

            if (mikrofonSayisi <= 0)
            {
                InvalidOperationException mikrofonYok = new InvalidOperationException("Sistemde takılı mikrofon aygıtı bulunamadı.");
                MikrofonErisimHatasiOlustur(mikrofonYok, out string kisaHata, out string detayHata);
                sonuc.Basarili = false;
                sonuc.KisaMesaj = kisaHata;
                sonuc.DetayliMesaj = detayHata;
                return sonuc;
            }

            string kultur = SeciliVoskKulturunuGetir();
            Model? model;
            try
            {
                model = await VoskModelHazirlaAsync(kultur);
            }
            catch (Exception ex)
            {
                sonuc.Basarili = false;
                sonuc.KisaMesaj = "Konuşma tanıma dil modeli hazırlanamadı: " + ex.Message;
                sonuc.DetayliMesaj =
                    "Seçilen dil (" + kultur + ") için çevrimdışı konuşma tanıma modeli yüklenemedi.\n\n" +
                    "İlk kullanımda yaklaşık 36 MB boyutundaki model paketi indirilir ve yerel önbelleğe kaydedilir.\n" +
                    "Lütfen internet bağlantınızı kontrol edip tekrar deneyin.\n\n" +
                    "Teknik Bilgi: " + ex.Message;
                return sonuc;
            }

            try
            {
                VoskRecognizer recognizer = new VoskRecognizer(model, 16000.0f);
                recognizer.SetMaxAlternatives(0);
                recognizer.SetWords(true);

                WaveInEvent waveIn = new WaveInEvent();
                waveIn.DeviceNumber = 0;
                waveIn.WaveFormat = new WaveFormat(16000, 16, 1);
                waveIn.BufferMilliseconds = 120;
                waveIn.DataAvailable += OnWaveInDataAvailable;
                waveIn.RecordingStopped += OnWaveInRecordingStopped;

                lock (_voskKilidi)
                {
                    _voskRecognizer = recognizer;
                }

                _waveIn = waveIn;
                _aktifKultur = kultur;
                _aktifKaynak = "Mikrofon";
                _sonAnlikTahmin = string.Empty;
                _oturumTaninanIfadeSayisi = 0;
                _durdurmaIstendi = false;
                DinleniyorMu = true;

                waveIn.StartRecording();

                sonuc.Basarili = true;
                sonuc.KisaMesaj = "Mikrofon aktif (" + kultur + ") - Konuşabilirsiniz...";
                sonuc.DetayliMesaj = sonuc.KisaMesaj;
                return sonuc;
            }
            catch (Exception ex)
            {
                DinleniyorMu = false;
                VoskKaynaklariniTemizle(false);
                MikrofonErisimHatasiOlustur(ex, out string kisaHata, out string detayHata);
                sonuc.Basarili = false;
                sonuc.KisaMesaj = kisaHata;
                sonuc.DetayliMesaj = detayHata;
                return sonuc;
            }
        }

        public async Task<TanimaBaslatmaSonucu> WavDosyasindanTaniAsync(string wavDosyaYolu)
        {
            TemizlenmisMiKontrolEt();
            DinlemeyiDurdur();

            TanimaBaslatmaSonucu sonuc = new TanimaBaslatmaSonucu();

            if (string.IsNullOrWhiteSpace(wavDosyaYolu) || !File.Exists(wavDosyaYolu))
            {
                sonuc.Basarili = false;
                sonuc.KisaMesaj = "Seçilen WAV ses dosyası bulunamadı.";
                sonuc.DetayliMesaj =
                    "Belirtilen ses dosyasına ulaşılamadı.\n\n" +
                    "Lütfen dosyanın silinmediğinden veya taşınmadığından emin olun.";
                return sonuc;
            }

            if (_seciliMotorId.StartsWith("sapi:", StringComparison.OrdinalIgnoreCase))
            {
                string sapiId = _seciliMotorId.Substring(5);
                return SapiWavDosyasindanTani(sapiId, wavDosyaYolu);
            }

            string kultur = SeciliVoskKulturunuGetir();
            Model model;
            try
            {
                model = await VoskModelHazirlaAsync(kultur);
            }
            catch (Exception ex)
            {
                sonuc.Basarili = false;
                sonuc.KisaMesaj = "Konuşma tanıma dil modeli hazırlanamadı: " + ex.Message;
                sonuc.DetayliMesaj =
                    "WAV ses dosyasını çözümlemek için gereken çevrimdışı dil modeli yüklenemedi.\n\n" +
                    "Teknik Bilgi: " + ex.Message;
                return sonuc;
            }

            _aktifKultur = kultur;
            _aktifKaynak = "WAV Dosyası";
            _sonAnlikTahmin = string.Empty;
            _oturumTaninanIfadeSayisi = 0;
            _durdurmaIstendi = false;
            DinleniyorMu = true;

            // WAV çözümleme işlemini arayüzü dondurmadan arka planda yürüt
            _aktifWavGorevi = Task.Run(delegate
            {
                VoskWavDosyasiniIsle(model, wavDosyaYolu, kultur);
            });

            sonuc.Basarili = true;
            sonuc.KisaMesaj = "WAV ses dosyası çözümleniyor (" + kultur + ")...";
            sonuc.DetayliMesaj = sonuc.KisaMesaj;
            return sonuc;
        }

        public void DinlemeyiDurdur()
        {
            if (_disposed)
            {
                return;
            }

            _durdurmaIstendi = true;
            DinleniyorMu = false;

            if (_waveIn != null)
            {
                WaveInEvent aktifWaveIn = _waveIn;
                _waveIn = null;

                aktifWaveIn.DataAvailable -= OnWaveInDataAvailable;
                aktifWaveIn.RecordingStopped -= OnWaveInRecordingStopped;

                try
                {
                    aktifWaveIn.StopRecording();
                }
                catch
                {
                }

                try
                {
                    aktifWaveIn.Dispose();
                }
                catch
                {
                }
            }

            if (_aktifWavGorevi != null)
            {
                Task beklenecekGorev = _aktifWavGorevi;
                _aktifWavGorevi = null;
                try
                {
                    beklenecekGorev.Wait(2000);
                }
                catch
                {
                }
            }

            // Durdurmadan hemen önce söylenen son kelime/cümle varsa tamamla
            VoskKaynaklariniTemizle(true);
            SapiMotoruTemizle();
            SesSeviyesiBildir(0);
        }

        private void VoskWavDosyasiniIsle(Model model, string wavDosyaYolu, string kultur)
        {
            string? hataMesaji = null;
            int bulunanSayi = 0;

            try
            {
                byte[] pcm16kMono = WavDosyasini16kMonoPcmOku(wavDosyaYolu);

                using (VoskRecognizer wavRecognizer = new VoskRecognizer(model, 16000.0f))
                {
                    wavRecognizer.SetMaxAlternatives(0);
                    wavRecognizer.SetWords(true);

                    int ofset = 0;
                    int parcaBoyutu = 4096;

                    while (ofset < pcm16kMono.Length && !_durdurmaIstendi)
                    {
                        int okunacak = pcm16kMono.Length - ofset;
                        if (okunacak > parcaBoyutu)
                        {
                            okunacak = parcaBoyutu;
                        }

                        byte[] tampon = new byte[okunacak];
                        Buffer.BlockCopy(pcm16kMono, ofset, tampon, 0, okunacak);
                        ofset += okunacak;

                        int sesSeviyesi = RmsSeviyesiHesapla(tampon, okunacak);
                        SesSeviyesiBildir(sesSeviyesi);

                        if (wavRecognizer.AcceptWaveform(tampon, okunacak))
                        {
                            if (JsonSonucunuIsleVeYayinla(wavRecognizer.Result(), "WAV Dosyası", kultur))
                            {
                                bulunanSayi++;
                            }
                        }
                        else
                        {
                            AnlikTahminAyristirVeYayinla(wavRecognizer.PartialResult());
                        }
                    }

                    if (!_durdurmaIstendi)
                    {
                        if (JsonSonucunuIsleVeYayinla(wavRecognizer.FinalResult(), "WAV Dosyası", kultur))
                        {
                            bulunanSayi++;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                hataMesaji = "WAV dosyası çözümlenirken hata oluştu: " + ex.Message;
            }
            finally
            {
                DinleniyorMu = false;
                SesSeviyesiBildir(0);

                DinlemeTamamlandiEventArgs bilgi = new DinlemeTamamlandiEventArgs();
                bilgi.Kaynak = "WAV Dosyası";
                bilgi.TaninanIfadeSayisi = bulunanSayi;
                bilgi.IptalEdildi = _durdurmaIstendi;
                bilgi.HataMesaji = hataMesaji;
                DinlemeTamamlandiBildir(bilgi);
            }
        }

        private void OnWaveInDataAvailable(object? sender, WaveInEventArgs e)
        {
            if (_durdurmaIstendi || !DinleniyorMu || e.BytesRecorded <= 0)
            {
                return;
            }

            int seviye = RmsSeviyesiHesapla(e.Buffer, e.BytesRecorded);
            SesSeviyesiBildir(seviye);

            string? tamSonucJson = null;
            string? araTahminJson = null;

            lock (_voskKilidi)
            {
                if (_voskRecognizer == null)
                {
                    return;
                }

                try
                {
                    if (_voskRecognizer.AcceptWaveform(e.Buffer, e.BytesRecorded))
                    {
                        tamSonucJson = _voskRecognizer.Result();
                    }
                    else
                    {
                        araTahminJson = _voskRecognizer.PartialResult();
                    }
                }
                catch
                {
                }
            }

            if (tamSonucJson != null)
            {
                _sonAnlikTahmin = string.Empty;
                if (JsonSonucunuIsleVeYayinla(tamSonucJson, _aktifKaynak, _aktifKultur))
                {
                    _oturumTaninanIfadeSayisi++;
                }
            }
            else if (araTahminJson != null)
            {
                AnlikTahminAyristirVeYayinla(araTahminJson);
            }
        }

        private void OnWaveInRecordingStopped(object? sender, StoppedEventArgs e)
        {
            if (_durdurmaIstendi)
            {
                return;
            }

            DinleniyorMu = false;
            VoskKaynaklariniTemizle(true);
            SesSeviyesiBildir(0);

            DinlemeTamamlandiEventArgs bilgi = new DinlemeTamamlandiEventArgs();
            bilgi.Kaynak = "Mikrofon";
            bilgi.TaninanIfadeSayisi = _oturumTaninanIfadeSayisi;
            bilgi.IptalEdildi = false;
            bilgi.HataMesaji = e.Exception != null
                ? "Mikrofon bağlantısı kesildi: " + e.Exception.Message
                : null;

            DinlemeTamamlandiBildir(bilgi);
        }

        private bool JsonSonucunuIsleVeYayinla(string jsonMetni, string kaynak, string kultur)
        {
            if (string.IsNullOrWhiteSpace(jsonMetni))
            {
                return false;
            }

            string taninanMetin = string.Empty;
            float ortalamaGuven = 0.90f;

            try
            {
                using (JsonDocument belge = JsonDocument.Parse(jsonMetni))
                {
                    JsonElement kok = belge.RootElement;

                    if (kok.TryGetProperty("text", out JsonElement metinAlani))
                    {
                        string? okunan = metinAlani.GetString();
                        if (okunan != null)
                        {
                            taninanMetin = okunan.Trim();
                        }
                    }

                    if (kok.TryGetProperty("result", out JsonElement kelimeler) &&
                        kelimeler.ValueKind == JsonValueKind.Array)
                    {
                        double toplamGuven = 0.0;
                        int kelimeSayisi = 0;

                        foreach (JsonElement kelime in kelimeler.EnumerateArray())
                        {
                            if (kelime.TryGetProperty("conf", out JsonElement guvenAlani) &&
                                guvenAlani.TryGetDouble(out double kelimeGuveni))
                            {
                                toplamGuven += kelimeGuveni;
                                kelimeSayisi++;
                            }
                        }

                        if (kelimeSayisi > 0)
                        {
                            ortalamaGuven = (float)(toplamGuven / kelimeSayisi);
                        }
                    }
                }
            }
            catch
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(taninanMetin))
            {
                return false;
            }

            // İlk harfi Türkçe/İngilizce kültüre uygun büyük harfe çevir
            CultureInfo dilKulturu;
            try
            {
                dilKulturu = new CultureInfo(kultur);
            }
            catch
            {
                dilKulturu = CultureInfo.CurrentCulture;
            }

            if (taninanMetin.Length == 1)
            {
                taninanMetin = taninanMetin.ToUpper(dilKulturu);
            }
            else
            {
                taninanMetin = taninanMetin.Substring(0, 1).ToUpper(dilKulturu) + taninanMetin.Substring(1);
            }

            KonusmaTanimaKaydi kayit = new KonusmaTanimaKaydi(
                taninanMetin,
                ortalamaGuven,
                kaynak,
                kultur,
                DateTime.Now);

            EventHandler<KonusmaTanimaKaydi>? handler = KonusmaTanindi;
            if (handler != null)
            {
                handler(this, kayit);
            }

            return true;
        }

        private void AnlikTahminAyristirVeYayinla(string jsonMetni)
        {
            if (string.IsNullOrWhiteSpace(jsonMetni))
            {
                return;
            }

            try
            {
                using (JsonDocument belge = JsonDocument.Parse(jsonMetni))
                {
                    if (belge.RootElement.TryGetProperty("partial", out JsonElement partialAlani))
                    {
                        string? tahmin = partialAlani.GetString();
                        if (!string.IsNullOrWhiteSpace(tahmin))
                        {
                            string temizTahmin = tahmin.Trim();
                            if (!string.Equals(temizTahmin, _sonAnlikTahmin, StringComparison.Ordinal))
                            {
                                _sonAnlikTahmin = temizTahmin;
                                EventHandler<string>? handler = AnlikTahminGuncellendi;
                                if (handler != null)
                                {
                                    handler(this, temizTahmin);
                                }
                            }
                        }
                    }
                }
            }
            catch
            {
            }
        }

        private async Task<Model> VoskModelHazirlaAsync(string kultur)
        {
            if (_yukluVoskModelleri.TryGetValue(kultur, out Model? hazirModel) && hazirModel != null)
            {
                return hazirModel;
            }

            bool turkceMi = kultur.StartsWith("tr", StringComparison.OrdinalIgnoreCase);
            string klasorAdi = turkceMi ? VoskTrKlasorAdi : VoskEnKlasorAdi;
            string indirmeAdresi = turkceMi ? VoskTrIndirmeAdresi : VoskEnIndirmeAdresi;
            string dilEtiketi = turkceMi ? "Türkçe" : "İngilizce";

            string modelKlasorYolu = YerelModelKlasorunuBulVeyaOlustur(klasorAdi, out string anaModellerDizini);

            if (!ModelDosyalariTamMi(modelKlasorYolu))
            {
                DurumBilgisiBildir(dilEtiketi + " çevrimdışı konuşma modeli ilk kullanım için indiriliyor (%0)...");
                await ModelArsiviniIndirVeCikarAsync(indirmeAdresi, anaModellerDizini, klasorAdi, dilEtiketi);
                modelKlasorYolu = Path.Combine(anaModellerDizini, klasorAdi);
            }

            DurumBilgisiBildir(dilEtiketi + " konuşma tanıma modeli belleğe yükleniyor...");

            string yuklenecekYol = modelKlasorYolu;
            Model yuklenenModel = await Task.Run(delegate
            {
                return new Model(yuklenecekYol);
            });

            _yukluVoskModelleri[kultur] = yuklenenModel;
            return yuklenenModel;
        }

        private static string YerelModelKlasorunuBulVeyaOlustur(string klasorAdi, out string hedefAnaDizin)
        {
            // Önce uygulama dizini altındaki Models klasörünü kontrol et
            string uygulamaModelleri = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Models", klasorAdi);
            if (ModelDosyalariTamMi(uygulamaModelleri))
            {
                hedefAnaDizin = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Models");
                return uygulamaModelleri;
            }

            // Kullanıcı yerel uygulama verisi klasörünü (%LocalAppData%\YMH219-SpeechApp\Models) kullan
            string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            hedefAnaDizin = Path.Combine(localAppData, "YMH219-SpeechApp", "Models");
            if (!Directory.Exists(hedefAnaDizin))
            {
                Directory.CreateDirectory(hedefAnaDizin);
            }

            return Path.Combine(hedefAnaDizin, klasorAdi);
        }

        private static bool ModelDosyalariTamMi(string modelKlasoru)
        {
            if (string.IsNullOrWhiteSpace(modelKlasoru) || !Directory.Exists(modelKlasoru))
            {
                return false;
            }

            string confKlasoru = Path.Combine(modelKlasoru, "conf");
            string amKlasoru = Path.Combine(modelKlasoru, "am");
            return Directory.Exists(confKlasoru) && Directory.Exists(amKlasoru);
        }

        private async Task ModelArsiviniIndirVeCikarAsync(
            string indirmeAdresi,
            string anaModellerDizini,
            string beklenenKlasorAdi,
            string dilEtiketi)
        {
            if (!Directory.Exists(anaModellerDizini))
            {
                Directory.CreateDirectory(anaModellerDizini);
            }

            string geciciZipYolu = Path.Combine(anaModellerDizini, beklenenKlasorAdi + "_indirilen.zip");

            try
            {
                using (HttpClient istemci = new HttpClient())
                {
                    istemci.Timeout = TimeSpan.FromMinutes(3);
                    using (HttpResponseMessage yanit = await istemci.GetAsync(indirmeAdresi, HttpCompletionOption.ResponseHeadersRead))
                    {
                        yanit.EnsureSuccessStatusCode();
                        long? toplamBoyut = yanit.Content.Headers.ContentLength;

                        using (Stream agAkisi = await yanit.Content.ReadAsStreamAsync())
                        using (FileStream dosyaAkisi = new FileStream(geciciZipYolu, FileMode.Create, FileAccess.Write, FileShare.None))
                        {
                            byte[] tampon = new byte[32768];
                            long indirilenToplam = 0;
                            int sonYuzde = -1;
                            int okunan;

                            while ((okunan = await agAkisi.ReadAsync(tampon, 0, tampon.Length)) > 0)
                            {
                                await dosyaAkisi.WriteAsync(tampon, 0, okunan);
                                indirilenToplam += okunan;

                                if (toplamBoyut.HasValue && toplamBoyut.Value > 0)
                                {
                                    int yuzde = (int)((indirilenToplam * 100L) / toplamBoyut.Value);
                                    if (yuzde != sonYuzde && (yuzde % 5 == 0 || yuzde == 100))
                                    {
                                        sonYuzde = yuzde;
                                        DurumBilgisiBildir(
                                            dilEtiketi + " konuşma modeli indiriliyor (%" + yuzde + ") - yalnızca ilk kullanımda indirilir...");
                                    }
                                }
                            }
                        }
                    }
                }

                DurumBilgisiBildir(dilEtiketi + " konuşma modeli arşivden çıkarılıyor...");

                await Task.Run(delegate
                {
                    ZipFile.ExtractToDirectory(geciciZipYolu, anaModellerDizini, true);
                });
            }
            finally
            {
                try
                {
                    if (File.Exists(geciciZipYolu))
                    {
                        File.Delete(geciciZipYolu);
                    }
                }
                catch
                {
                }
            }
        }

        // Herhangi bir PCM / IEEE-Float WAV dosyasını 16 kHz, 16-bit, Mono PCM bayt dizisine dönüştürür
        private static byte[] WavDosyasini16kMonoPcmOku(string wavDosyaYolu)
        {
            using (WaveFileReader okuyucu = new WaveFileReader(wavDosyaYolu))
            {
                WaveFormat format = okuyucu.WaveFormat;

                // Zaten 16000 Hz, 16-bit, Mono PCM ise doğrudan oku
                if (format.Encoding == WaveFormatEncoding.Pcm &&
                    format.SampleRate == 16000 &&
                    format.BitsPerSample == 16 &&
                    format.Channels == 1)
                {
                    using (MemoryStream bellek = new MemoryStream())
                    {
                        byte[] tampon = new byte[8192];
                        int okunan;
                        while ((okunan = okuyucu.Read(tampon, 0, tampon.Length)) > 0)
                        {
                            bellek.Write(tampon, 0, okunan);
                        }
                        return bellek.ToArray();
                    }
                }

                // Diğer PCM / Float WAV biçimlerini 16 kHz 16-bit Mono'ya dönüştür
                WaveFormat hedefFormat = new WaveFormat(16000, 16, 1);
                try
                {
                    using (WaveFormatConversionStream donusturucu = new WaveFormatConversionStream(hedefFormat, okuyucu))
                    using (MemoryStream bellek = new MemoryStream())
                    {
                        byte[] tampon = new byte[8192];
                        int okunan;
                        while ((okunan = donusturucu.Read(tampon, 0, tampon.Length)) > 0)
                        {
                            bellek.Write(tampon, 0, okunan);
                        }
                        return bellek.ToArray();
                    }
                }
                catch
                {
                    okuyucu.Position = 0;
                    return Manuel16kMonoDonustur(okuyucu);
                }
            }
        }

        private static byte[] Manuel16kMonoDonustur(WaveFileReader okuyucu)
        {
            ISampleProvider ornekSaglayici = okuyucu.ToSampleProvider();
            int kaynakKanalSayisi = ornekSaglayici.WaveFormat.Channels;
            int kaynakOrneklemeHizi = ornekSaglayici.WaveFormat.SampleRate;

            List<float> monoOrnekler = new List<float>();
            float[] okumaTamponu = new float[4096 * kaynakKanalSayisi];
            int okunanFloat;

            while ((okunanFloat = ornekSaglayici.Read(okumaTamponu, 0, okumaTamponu.Length)) > 0)
            {
                int cerceveSayisi = okunanFloat / kaynakKanalSayisi;
                for (int i = 0; i < cerceveSayisi; i++)
                {
                    float toplam = 0f;
                    int tabanIndeks = i * kaynakKanalSayisi;
                    for (int k = 0; k < kaynakKanalSayisi; k++)
                    {
                        toplam += okumaTamponu[tabanIndeks + k];
                    }
                    monoOrnekler.Add(toplam / kaynakKanalSayisi);
                }
            }

            if (monoOrnekler.Count == 0)
            {
                return Array.Empty<byte>();
            }

            double oran = (double)kaynakOrneklemeHizi / 16000.0;
            int hedefOrnekSayisi = (int)(monoOrnekler.Count / oran);
            byte[] cikti = new byte[hedefOrnekSayisi * 2];

            for (int i = 0; i < hedefOrnekSayisi; i++)
            {
                double kaynakKonum = i * oran;
                int solIndeks = (int)kaynakKonum;
                if (solIndeks >= monoOrnekler.Count)
                {
                    solIndeks = monoOrnekler.Count - 1;
                }

                float deger = monoOrnekler[solIndeks];
                if (deger > 1.0f)
                {
                    deger = 1.0f;
                }
                else if (deger < -1.0f)
                {
                    deger = -1.0f;
                }

                short pcm16 = (short)(deger * 32767f);
                cikti[i * 2] = (byte)(pcm16 & 0xFF);
                cikti[(i * 2) + 1] = (byte)((pcm16 >> 8) & 0xFF);
            }

            return cikti;
        }

        private static int RmsSeviyesiHesapla(byte[] tampon, int uzunluk)
        {
            int ornekSayisi = uzunluk / 2;
            if (ornekSayisi <= 0)
            {
                return 0;
            }

            double kareToplami = 0.0;
            for (int i = 0; i < ornekSayisi; i++)
            {
                short ornek = (short)(tampon[i * 2] | (tampon[(i * 2) + 1] << 8));
                double norm = ornek / 32768.0;
                kareToplami += norm * norm;
            }

            double rms = Math.Sqrt(kareToplami / ornekSayisi);
            int yuzde = (int)Math.Round(rms * 320.0);
            if (yuzde < 0)
            {
                return 0;
            }
            if (yuzde > 100)
            {
                return 100;
            }
            return yuzde;
        }

        private string SeciliVoskKulturunuGetir()
        {
            if (string.Equals(_seciliMotorId, VoskEnMotorId, StringComparison.OrdinalIgnoreCase) ||
                _seciliMotorId.StartsWith("en", StringComparison.OrdinalIgnoreCase))
            {
                return "en-US";
            }

            return "tr-TR";
        }

        private void VoskKaynaklariniTemizle(bool sonSonucuYayinla)
        {
            string? sonJson = null;

            lock (_voskKilidi)
            {
                if (_voskRecognizer != null)
                {
                    if (sonSonucuYayinla)
                    {
                        try
                        {
                            sonJson = _voskRecognizer.FinalResult();
                        }
                        catch
                        {
                        }
                    }

                    try
                    {
                        _voskRecognizer.Dispose();
                    }
                    catch
                    {
                    }

                    _voskRecognizer = null;
                }
            }

            if (sonSonucuYayinla && !string.IsNullOrWhiteSpace(sonJson))
            {
                JsonSonucunuIsleVeYayinla(sonJson, _aktifKaynak, _aktifKultur);
            }
        }

        private static bool SapiMotorCalisiyorMu(RecognizerInfo motor)
        {
            try
            {
                using (SpeechRecognitionEngine deneme = new SpeechRecognitionEngine(motor.Id))
                {
                    Choices secenekler = new Choices(new string[] { "test" });
                    GrammarBuilder kurucu = new GrammarBuilder(secenekler);
                    kurucu.Culture = motor.Culture;
                    deneme.LoadGrammar(new Grammar(kurucu));
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        private TanimaBaslatmaSonucu SapiMikrofonBaslat(string sapiId)
        {
            TanimaBaslatmaSonucu sonuc = new TanimaBaslatmaSonucu();

            try
            {
                SpeechRecognitionEngine engine = SapiMotorOlustur(sapiId);
                _aktifKaynak = "Mikrofon";
                _oturumTaninanIfadeSayisi = 0;

                engine.SetInputToDefaultAudioDevice();
                DinleniyorMu = true;
                engine.RecognizeAsync(RecognizeMode.Multiple);

                sonuc.Basarili = true;
                sonuc.KisaMesaj = "Windows SAPI mikrofon dinleme başlatıldı.";
                sonuc.DetayliMesaj = sonuc.KisaMesaj;
                return sonuc;
            }
            catch (Exception ex)
            {
                DinleniyorMu = false;
                SapiMotoruTemizle();
                MikrofonErisimHatasiOlustur(ex, out string kisaHata, out string detayHata);
                sonuc.Basarili = false;
                sonuc.KisaMesaj = kisaHata;
                sonuc.DetayliMesaj = detayHata;
                return sonuc;
            }
        }

        private TanimaBaslatmaSonucu SapiWavDosyasindanTani(string sapiId, string wavDosyaYolu)
        {
            TanimaBaslatmaSonucu sonuc = new TanimaBaslatmaSonucu();

            try
            {
                SpeechRecognitionEngine engine = SapiMotorOlustur(sapiId);
                _aktifKaynak = "WAV Dosyası";
                _oturumTaninanIfadeSayisi = 0;

                engine.SetInputToWaveFile(wavDosyaYolu);
                DinleniyorMu = true;
                engine.RecognizeAsync(RecognizeMode.Multiple);

                sonuc.Basarili = true;
                sonuc.KisaMesaj = "WAV ses dosyası işleniyor (" + engine.RecognizerInfo.Culture.Name + ")...";
                sonuc.DetayliMesaj = sonuc.KisaMesaj;
                return sonuc;
            }
            catch (Exception ex)
            {
                DinleniyorMu = false;
                SapiMotoruTemizle();
                sonuc.Basarili = false;
                sonuc.KisaMesaj = "WAV dosyası SAPI motoru ile işlenemedi.";
                sonuc.DetayliMesaj = "Seçilen WAV ses dosyası işlenemedi.\n\nTeknik Bilgi: " + ex.Message;
                return sonuc;
            }
        }

        private SpeechRecognitionEngine SapiMotorOlustur(string sapiId)
        {
            SapiMotoruTemizle();

            SpeechRecognitionEngine yeniMotor = new SpeechRecognitionEngine(sapiId);
            try
            {
                DictationGrammar dikte = new DictationGrammar();
                yeniMotor.LoadGrammar(dikte);
            }
            catch
            {
                Choices secenekler = new Choices(new string[] { "Hello", "Hello world", "Good morning", "Thank you" });
                GrammarBuilder kurucu = new GrammarBuilder(secenekler);
                kurucu.Culture = yeniMotor.RecognizerInfo.Culture;
                yeniMotor.LoadGrammar(new Grammar(kurucu));
            }

            yeniMotor.SpeechRecognized += OnSapiSpeechRecognized;
            yeniMotor.SpeechHypothesized += OnSapiSpeechHypothesized;
            yeniMotor.AudioLevelUpdated += OnSapiAudioLevelUpdated;
            yeniMotor.RecognizeCompleted += OnSapiRecognizeCompleted;

            _sapiEngine = yeniMotor;
            _aktifKultur = yeniMotor.RecognizerInfo.Culture.Name;
            return yeniMotor;
        }

        private void OnSapiSpeechRecognized(object? sender, SpeechRecognizedEventArgs e)
        {
            if (!ReferenceEquals(sender, _sapiEngine) || e.Result == null)
            {
                return;
            }

            string metin = e.Result.Text.Trim();
            if (string.IsNullOrWhiteSpace(metin))
            {
                return;
            }

            _oturumTaninanIfadeSayisi++;
            KonusmaTanimaKaydi kayit = new KonusmaTanimaKaydi(
                metin,
                e.Result.Confidence,
                _aktifKaynak,
                _aktifKultur,
                DateTime.Now);

            EventHandler<KonusmaTanimaKaydi>? handler = KonusmaTanindi;
            if (handler != null)
            {
                handler(this, kayit);
            }
        }

        private void OnSapiSpeechHypothesized(object? sender, SpeechHypothesizedEventArgs e)
        {
            if (!ReferenceEquals(sender, _sapiEngine) || e.Result == null)
            {
                return;
            }

            string tahmin = e.Result.Text.Trim();
            if (!string.IsNullOrWhiteSpace(tahmin))
            {
                EventHandler<string>? handler = AnlikTahminGuncellendi;
                if (handler != null)
                {
                    handler(this, tahmin);
                }
            }
        }

        private void OnSapiAudioLevelUpdated(object? sender, AudioLevelUpdatedEventArgs e)
        {
            if (!ReferenceEquals(sender, _sapiEngine))
            {
                return;
            }

            SesSeviyesiBildir(e.AudioLevel);
        }

        private void OnSapiRecognizeCompleted(object? sender, RecognizeCompletedEventArgs e)
        {
            if (!ReferenceEquals(sender, _sapiEngine))
            {
                return;
            }

            DinleniyorMu = false;
            SesSeviyesiBildir(0);

            DinlemeTamamlandiEventArgs bilgi = new DinlemeTamamlandiEventArgs();
            bilgi.Kaynak = _aktifKaynak;
            bilgi.TaninanIfadeSayisi = _oturumTaninanIfadeSayisi;
            bilgi.IptalEdildi = e.Cancelled;
            bilgi.HataMesaji = e.Error != null ? "Konuşma tanıma hatası: " + e.Error.Message : null;
            DinlemeTamamlandiBildir(bilgi);
        }

        private void SapiMotoruTemizle()
        {
            if (_sapiEngine == null)
            {
                return;
            }

            SpeechRecognitionEngine eski = _sapiEngine;
            _sapiEngine = null;

            eski.SpeechRecognized -= OnSapiSpeechRecognized;
            eski.SpeechHypothesized -= OnSapiSpeechHypothesized;
            eski.AudioLevelUpdated -= OnSapiAudioLevelUpdated;
            eski.RecognizeCompleted -= OnSapiRecognizeCompleted;

            try
            {
                eski.RecognizeAsyncCancel();
                eski.SetInputToNull();
            }
            catch
            {
            }

            eski.Dispose();
        }

        private static void MikrofonErisimHatasiOlustur(Exception ex, out string kisaMesaj, out string detayliMesaj)
        {
            kisaMesaj = "Mikrofon takılı değil veya mikrofon izni kapalı. 'WAV Dosyasından Tanı' kullanılabilir.";
            detayliMesaj =
                "Varsayılan mikrofon giriş aygıtına erişilemedi.\n\n" +
                "Olası Nedenler:\n" +
                "- Bilgisayara takılı veya etkin bir mikrofon bulunmuyor olabilir.\n" +
                "- Windows mikrofon gizlilik izinleri masaüstü uygulamaları için kapalı olabilir.\n\n" +
                "Çözüm Adımları:\n" +
                "1. Windows Ayarlar -> Sistem -> Ses -> Giriş menüsünden aktif bir mikrofon seçili olduğunu kontrol edin.\n" +
                "2. Windows Ayarlar -> Gizlilik ve Güvenlik -> Mikrofon bölümünden masaüstü uygulamaları için izni açın.\n" +
                "3. Mikrofonunuz yoksa sağ bölümdeki 'WAV Dosyasından Tanı' butonu ile ses dosyası üzerinden test yapabilirsiniz.\n\n" +
                "Teknik Bilgi: " + ex.Message;
        }

        private void SesSeviyesiBildir(int seviye)
        {
            int sinirli = seviye;
            if (sinirli < 0)
            {
                sinirli = 0;
            }
            else if (sinirli > 100)
            {
                sinirli = 100;
            }

            EventHandler<int>? handler = SesSeviyesiGuncellendi;
            if (handler != null)
            {
                handler(this, sinirli);
            }
        }

        private void DurumBilgisiBildir(string mesaj)
        {
            EventHandler<string>? handler = DurumBilgisiGuncellendi;
            if (handler != null)
            {
                handler(this, mesaj);
            }
        }

        private void DinlemeTamamlandiBildir(DinlemeTamamlandiEventArgs bilgi)
        {
            EventHandler<DinlemeTamamlandiEventArgs>? handler = DinlemeTamamlandi;
            if (handler != null)
            {
                handler(this, bilgi);
            }
        }

        private void TemizlenmisMiKontrolEt()
        {
            if (_disposed)
            {
                throw new ObjectDisposedException("KonusmaTanimaServisi");
            }
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            DinlemeyiDurdur();

            foreach (KeyValuePair<string, Model> kayit in _yukluVoskModelleri)
            {
                try
                {
                    kayit.Value.Dispose();
                }
                catch
                {
                }
            }
            _yukluVoskModelleri.Clear();

            _disposed = true;
        }
    }
}
