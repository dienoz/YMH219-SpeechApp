using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Speech.AudioFormat;
using System.Speech.Synthesis;

namespace YMH219_SpeechApp.Services
{
    // SpeechSynthesizer kullanarak metni sesli okuyan ve WAV olarak kaydeden servis sınıfı
    public class MetinOkumaServisi : IDisposable
    {
        private readonly SpeechSynthesizer _synthesizer;
        private bool _disposed;

        public event EventHandler<SpeakProgressEventArgs>? SpeakProgress;
        public event EventHandler<StateChangedEventArgs>? StateChanged;
        public event EventHandler<SpeakCompletedEventArgs>? SpeakCompleted;

        public SynthesizerState MevcutDurum
        {
            get
            {
                if (_disposed)
                {
                    return SynthesizerState.Ready;
                }

                return _synthesizer.State;
            }
        }

        public int Hiz
        {
            get { return _synthesizer.Rate; }
        }

        public int Seviye
        {
            get { return _synthesizer.Volume; }
        }

        public MetinOkumaServisi()
        {
            _synthesizer = new SpeechSynthesizer();
            _synthesizer.Rate = 0;
            _synthesizer.Volume = 100;

            _synthesizer.SpeakProgress += OnSynthesizerSpeakProgress;
            _synthesizer.StateChanged += OnSynthesizerStateChanged;
            _synthesizer.SpeakCompleted += OnSynthesizerSpeakCompleted;
        }

        public List<VoiceInfo> YukluSesleriGetir()
        {
            TemizlenmisMiKontrolEt();

            List<VoiceInfo> sesListesi = new List<VoiceInfo>();
            try
            {
                foreach (InstalledVoice kuruluSes in _synthesizer.GetInstalledVoices())
                {
                    if (kuruluSes != null && kuruluSes.Enabled)
                    {
                        sesListesi.Add(kuruluSes.VoiceInfo);
                    }
                }
            }
            catch
            {
                // Sistemde ses motoruna erişilemezse boş liste döner
            }

            return sesListesi;
        }

        public void SesSec(string sesAdi)
        {
            TemizlenmisMiKontrolEt();

            if (string.IsNullOrWhiteSpace(sesAdi))
            {
                throw new ArgumentException("Seçilecek ses adı boş olamaz.", "sesAdi");
            }

            if (_synthesizer.State != SynthesizerState.Ready)
            {
                Durdur();
            }

            _synthesizer.SelectVoice(sesAdi);
        }

        public void HizAyarla(int hiz)
        {
            TemizlenmisMiKontrolEt();

            if (hiz < -10)
            {
                hiz = -10;
            }
            else if (hiz > 10)
            {
                hiz = 10;
            }

            _synthesizer.Rate = hiz;
        }

        public void SeviyeAyarla(int seviye)
        {
            TemizlenmisMiKontrolEt();

            if (seviye < 0)
            {
                seviye = 0;
            }
            else if (seviye > 100)
            {
                seviye = 100;
            }

            _synthesizer.Volume = seviye;
        }

        public void OkuAsync(string metin)
        {
            TemizlenmisMiKontrolEt();

            if (string.IsNullOrWhiteSpace(metin))
            {
                throw new ArgumentException("Sesli okunacak metin boş olamaz.", "metin");
            }

            Durdur();

            try
            {
                _synthesizer.SetOutputToDefaultAudioDevice();
                _synthesizer.SpeakAsync(metin);
            }
            catch (InvalidOperationException ex)
            {
                throw new InvalidOperationException(
                    "Varsayılan ses çıkış aygıtına (hoparlör veya kulaklık) erişilemedi. " +
                    "Lütfen Windows Ses Ayarları üzerinden aktif bir çıkış aygıtı olduğunu kontrol edin " +
                    "veya 'WAV Kaydet' seçeneğini kullanın.",
                    ex);
            }
            catch (COMException ex)
            {
                throw new InvalidOperationException(
                    "Varsayılan ses çıkış aygıtına (hoparlör veya kulaklık) erişilemedi. " +
                    "Lütfen Windows Ses Ayarları üzerinden aktif bir çıkış aygıtı olduğunu kontrol edin " +
                    "veya 'WAV Kaydet' seçeneğini kullanın.",
                    ex);
            }
        }

        public void Duraklat()
        {
            TemizlenmisMiKontrolEt();

            if (_synthesizer.State == SynthesizerState.Speaking)
            {
                _synthesizer.Pause();
            }
        }

        public void DevamEt()
        {
            TemizlenmisMiKontrolEt();

            if (_synthesizer.State == SynthesizerState.Paused)
            {
                _synthesizer.Resume();
            }
        }

        public void Durdur()
        {
            if (_disposed)
            {
                return;
            }

            if (_synthesizer.State == SynthesizerState.Paused)
            {
                _synthesizer.Resume();
            }

            if (_synthesizer.State != SynthesizerState.Ready)
            {
                _synthesizer.SpeakAsyncCancelAll();
            }
        }

        public void WavOlarakKaydet(string metin, string dosyaYolu)
        {
            TemizlenmisMiKontrolEt();

            if (string.IsNullOrWhiteSpace(metin))
            {
                throw new ArgumentException("WAV dosyasına kaydedilecek metin boş olamaz.", "metin");
            }

            if (string.IsNullOrWhiteSpace(dosyaYolu))
            {
                throw new ArgumentException("Geçerli bir WAV dosya yolu belirtilmelidir.", "dosyaYolu");
            }

            string? klasorYolu = Path.GetDirectoryName(dosyaYolu);
            if (!string.IsNullOrWhiteSpace(klasorYolu) && !Directory.Exists(klasorYolu))
            {
                Directory.CreateDirectory(klasorYolu);
            }

            using (SpeechSynthesizer wavSynthesizer = new SpeechSynthesizer())
            {
                try
                {
                    string mevcutSesAdi = _synthesizer.Voice.Name;
                    if (!string.IsNullOrWhiteSpace(mevcutSesAdi))
                    {
                        wavSynthesizer.SelectVoice(mevcutSesAdi);
                    }
                }
                catch
                {
                    // Seçili ses kopyalanamazsa varsayılan sistem sesi kullanılır
                }

                wavSynthesizer.Rate = _synthesizer.Rate;
                wavSynthesizer.Volume = _synthesizer.Volume;
                SpeechAudioFormatInfo sesFormati = new SpeechAudioFormatInfo(
                    16000,
                    AudioBitsPerSample.Sixteen,
                    AudioChannel.Mono);
                wavSynthesizer.SetOutputToWaveFile(dosyaYolu, sesFormati);
                wavSynthesizer.Speak(metin);
                wavSynthesizer.SetOutputToNull();
            }
        }

        private void TemizlenmisMiKontrolEt()
        {
            if (_disposed)
            {
                throw new ObjectDisposedException("MetinOkumaServisi");
            }
        }

        private void OnSynthesizerSpeakProgress(object? sender, SpeakProgressEventArgs e)
        {
            EventHandler<SpeakProgressEventArgs>? handler = SpeakProgress;
            if (handler != null)
            {
                handler(this, e);
            }
        }

        private void OnSynthesizerStateChanged(object? sender, StateChangedEventArgs e)
        {
            EventHandler<StateChangedEventArgs>? handler = StateChanged;
            if (handler != null)
            {
                handler(this, e);
            }
        }

        private void OnSynthesizerSpeakCompleted(object? sender, SpeakCompletedEventArgs e)
        {
            EventHandler<SpeakCompletedEventArgs>? handler = SpeakCompleted;
            if (handler != null)
            {
                handler(this, e);
            }
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            try
            {
                Durdur();
            }
            catch
            {
            }

            _synthesizer.SpeakProgress -= OnSynthesizerSpeakProgress;
            _synthesizer.StateChanged -= OnSynthesizerStateChanged;
            _synthesizer.SpeakCompleted -= OnSynthesizerSpeakCompleted;
            _synthesizer.Dispose();
            _disposed = true;
        }
    }
}
