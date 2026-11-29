using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Speech.Recognition;
using System.Speech.Synthesis;
using System.Windows.Forms;
using YMH219_SpeechApp.Models;
using YMH219_SpeechApp.Services;

namespace YMH219_SpeechApp.Forms
{
    public partial class MainForm : Form
    {
        private static readonly Color RenkDurumHazir = Color.FromArgb(71, 85, 105);
        private static readonly Color RenkDurumTtsAktif = Color.FromArgb(25, 118, 210);
        private static readonly Color RenkDurumTtsDuraklatildi = Color.FromArgb(217, 119, 6);
        private static readonly Color RenkDurumSttAktif = Color.FromArgb(46, 125, 50);
        private static readonly Color RenkDurumDosyaIsleniyor = Color.FromArgb(15, 118, 110);
        private static readonly Color RenkDurumHata = Color.FromArgb(198, 40, 40);

        private static readonly Color RenkMaviButon = Color.FromArgb(25, 118, 210);
        private static readonly Color RenkKehribarButon = Color.FromArgb(217, 119, 6);
        private static readonly Color RenkYesilButon = Color.FromArgb(46, 125, 50);
        private static readonly Color RenkKirmiziButon = Color.FromArgb(185, 28, 28);
        private static readonly Color RenkPasifArkaPlan = Color.FromArgb(226, 232, 240);
        private static readonly Color RenkPasifYazi = Color.FromArgb(148, 163, 184);

        private readonly MetinOkumaServisi _metinOkumaServisi;
        private readonly KonusmaTanimaServisi _konusmaTanimaServisi;
        private readonly MetinDosyaServisi _metinDosyaServisi;
        private readonly List<KonusmaTanimaKaydi> _tanimaGecmisi;
        private bool _servislerTemizlendi;

        public MainForm()
        {
            InitializeComponent();

            _metinOkumaServisi = new MetinOkumaServisi();
            _konusmaTanimaServisi = new KonusmaTanimaServisi();
            _metinDosyaServisi = new MetinDosyaServisi();
            _tanimaGecmisi = new List<KonusmaTanimaKaydi>();

            ServisOlaylariniBagla();
        }

        public void DurumGostergesiniGuncelle(AktifIslemDurumu durum, string? detayMesaji = null)
        {
            UiThreadCalistir(delegate
            {
                bool detayVar = !string.IsNullOrWhiteSpace(detayMesaji);

                switch (durum)
                {
                    case AktifIslemDurumu.SesliOkunuyor:
                        pnlDurumSeridi.BackColor = RenkDurumTtsAktif;
                        lblAktifDurum.Text = detayVar
                            ? "METİNDEN SESE AKTİF: " + detayMesaji
                            : "METİNDEN SESE AKTİF: Metin sesli okunuyor...";
                        break;

                    case AktifIslemDurumu.OkumaDuraklatildi:
                        pnlDurumSeridi.BackColor = RenkDurumTtsDuraklatildi;
                        lblAktifDurum.Text = detayVar
                            ? "OKUMA DURAKLATILDI - " + detayMesaji
                            : "OKUMA DURAKLATILDI";
                        break;

                    case AktifIslemDurumu.MikrofonDinleniyor:
                        pnlDurumSeridi.BackColor = RenkDurumSttAktif;
                        lblAktifDurum.Text = detayVar
                            ? "SESTEN METNE AKTİF: " + detayMesaji
                            : "SESTEN METNE AKTİF: Mikrofon dinleniyor...";
                        break;

                    case AktifIslemDurumu.SesDosyasiIsleniyor:
                        pnlDurumSeridi.BackColor = RenkDurumDosyaIsleniyor;
                        lblAktifDurum.Text = detayVar
                            ? "SES DOSYASI İŞLENİYOR: " + detayMesaji
                            : "SES DOSYASI İŞLENİYOR: WAV konuşma tanıma çalışıyor...";
                        break;

                    case AktifIslemDurumu.HataDurumu:
                        pnlDurumSeridi.BackColor = RenkDurumHata;
                        lblAktifDurum.Text = detayVar
                            ? "UYARI / HATA: " + detayMesaji
                            : "UYARI / HATA: İşlem sırasında bir sorun oluştu.";
                        break;

                    case AktifIslemDurumu.Hazir:
                    default:
                        pnlDurumSeridi.BackColor = RenkDurumHazir;
                        lblAktifDurum.Text = detayVar
                            ? "HAZIR - " + detayMesaji
                            : "HAZIR - Beklemede";
                        break;
                }
            });
        }

        public void TanimaKaydiEkle(KonusmaTanimaKaydi kayit)
        {
            if (kayit == null)
            {
                return;
            }

            UiThreadCalistir(delegate
            {
                _tanimaGecmisi.Add(kayit);
                lstTanimaGecmisi.Items.Add(kayit);
                if (lstTanimaGecmisi.Items.Count > 0)
                {
                    lstTanimaGecmisi.TopIndex = lstTanimaGecmisi.Items.Count - 1;
                }

                lblGecmisBaslik.Text = "Zaman Damgalı Konuşma Tanıma Geçmişi (Toplam: " + _tanimaGecmisi.Count + "):";

                if (!string.IsNullOrWhiteSpace(kayit.TaninanMetin))
                {
                    if (rtbSttMetin.TextLength > 0 &&
                        !rtbSttMetin.Text.EndsWith(" ") &&
                        !rtbSttMetin.Text.EndsWith("\n"))
                    {
                        rtbSttMetin.AppendText(" ");
                    }

                    rtbSttMetin.AppendText(kayit.TaninanMetin);
                    rtbSttMetin.SelectionStart = rtbSttMetin.TextLength;
                    rtbSttMetin.ScrollToCaret();
                }

                float sinirliSkor = kayit.GuvenSkoru;
                if (sinirliSkor < 0f)
                {
                    sinirliSkor = 0f;
                }
                else if (sinirliSkor > 1f)
                {
                    sinirliSkor = 1f;
                }

                int guvenYuzdesi = (int)Math.Round(sinirliSkor * 100f);
                lblCanliTahmin.Text = "Son Tanınan: \"" + kayit.TaninanMetin + "\" (%" + guvenYuzdesi + " güven)";
            });
        }

        private void MainForm_Load(object? sender, EventArgs e)
        {
            YukluTtsSesleriniDoldur();
            YukluSttMotorlariniDoldur();

            TtsButonDurumlariniGuncelle(SynthesizerState.Ready);
            SttButonDurumlariniGuncelle(false);
            DurumGostergesiniGuncelle(AktifIslemDurumu.Hazir);
        }

        private void ServisOlaylariniBagla()
        {
            _metinOkumaServisi.SpeakProgress += OnTtsSpeakProgress;
            _metinOkumaServisi.StateChanged += OnTtsStateChanged;
            _metinOkumaServisi.SpeakCompleted += OnTtsSpeakCompleted;

            _konusmaTanimaServisi.KonusmaTanindi += OnSttKonusmaTanindi;
            _konusmaTanimaServisi.AnlikTahminGuncellendi += OnSttAnlikTahminGuncellendi;
            _konusmaTanimaServisi.SesSeviyesiGuncellendi += OnSttSesSeviyesiGuncellendi;
            _konusmaTanimaServisi.DurumBilgisiGuncellendi += OnSttDurumBilgisiGuncellendi;
            _konusmaTanimaServisi.DinlemeTamamlandi += OnSttDinlemeTamamlandi;
        }

        private void YukluTtsSesleriniDoldur()
        {
            cmbTtsSesler.Items.Clear();
            List<VoiceInfo> sesler = _metinOkumaServisi.YukluSesleriGetir();

            if (sesler.Count == 0)
            {
                cmbTtsSesler.Items.Add("(Sistemde Yüklü TTS Sesi Bulunamadı)");
                cmbTtsSesler.SelectedIndex = 0;
                return;
            }

            int turkceIndeks = -1;
            int ingilizceIndeks = -1;

            for (int i = 0; i < sesler.Count; i++)
            {
                VoiceInfo ses = sesler[i];
                string gorunenAd = ses.Name + " [" + ses.Culture.Name + " - " + ses.Gender + "]";
                cmbTtsSesler.Items.Add(new SesSecenekOgesi(ses.Name, gorunenAd));

                if (turkceIndeks == -1 && ses.Culture.Name.StartsWith("tr", StringComparison.OrdinalIgnoreCase))
                {
                    turkceIndeks = i;
                }
                else if (ingilizceIndeks == -1 && ses.Culture.Name.StartsWith("en", StringComparison.OrdinalIgnoreCase))
                {
                    ingilizceIndeks = i;
                }
            }

            if (turkceIndeks != -1)
            {
                cmbTtsSesler.SelectedIndex = turkceIndeks;
            }
            else if (ingilizceIndeks != -1)
            {
                cmbTtsSesler.SelectedIndex = ingilizceIndeks;
            }
            else
            {
                cmbTtsSesler.SelectedIndex = 0;
            }
        }

        private void YukluSttMotorlariniDoldur()
        {
            cmbSttMotorlar.Items.Clear();
            List<TanimaMotorBilgisi> motorlar = _konusmaTanimaServisi.TanimaMotorlariniGetir();
            int ttsSesSayisi = _metinOkumaServisi.YukluSesleriGetir().Count;

            lblAltBilgi.Text =
                "YMH 219 Nesne Tabanlı Programlama | Yüklü TTS Sesi: " + ttsSesSayisi +
                " | Aktif STT Dil Motoru: " + motorlar.Count;

            if (motorlar.Count == 0)
            {
                cmbSttMotorlar.Items.Add("(Konuşma Tanıma Motoru Bulunamadı)");
                cmbSttMotorlar.SelectedIndex = 0;
                return;
            }

            int turkceIndeks = -1;
            for (int i = 0; i < motorlar.Count; i++)
            {
                TanimaMotorBilgisi motor = motorlar[i];
                cmbSttMotorlar.Items.Add(new MotorSecenekOgesi(motor.MotorId, motor.GorunenAd));

                if (turkceIndeks == -1 && motor.KulturKodu.StartsWith("tr", StringComparison.OrdinalIgnoreCase))
                {
                    turkceIndeks = i;
                }
            }

            cmbSttMotorlar.SelectedIndex = turkceIndeks != -1 ? turkceIndeks : 0;
        }

        private void cmbTtsSesler_SelectedIndexChanged(object? sender, EventArgs e)
        {
            SesSecenekOgesi? seciliSes = cmbTtsSesler.SelectedItem as SesSecenekOgesi;
            if (seciliSes == null)
            {
                return;
            }

            try
            {
                _metinOkumaServisi.SesSec(seciliSes.SesAdi);
            }
            catch (Exception ex)
            {
                DurumGostergesiniGuncelle(AktifIslemDurumu.HataDurumu, "Ses profili seçilemedi: " + ex.Message);
            }
        }

        private void trkSesHizi_ValueChanged(object? sender, EventArgs e)
        {
            int hiz = trkSesHizi.Value;
            _metinOkumaServisi.HizAyarla(hiz);

            if (hiz == 0)
            {
                lblSesHiziDeger.Text = "0 (Normal)";
            }
            else if (hiz > 0)
            {
                lblSesHiziDeger.Text = "+" + hiz + " (Hızlı)";
            }
            else
            {
                lblSesHiziDeger.Text = hiz + " (Yavaş)";
            }
        }

        private void trkSesSeviyesi_ValueChanged(object? sender, EventArgs e)
        {
            int seviye = trkSesSeviyesi.Value;
            _metinOkumaServisi.SeviyeAyarla(seviye);
            lblSesSeviyesiDeger.Text = "%" + seviye;
        }

        private void btnTtsBaslat_Click(object? sender, EventArgs e)
        {
            string metin = rtbTtsMetin.Text;
            if (string.IsNullOrWhiteSpace(metin))
            {
                DurumGostergesiniGuncelle(AktifIslemDurumu.HataDurumu, "Sesli okuma için metin kutusuna bir metin girin.");
                MessageBox.Show(
                    this,
                    "Sesli okuma başlatılmadan önce sol bölümdeki metin alanına okunacak bir metin yazmalısınız.",
                    "Metin Alanı Boş",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                rtbTtsMetin.Focus();
                return;
            }

            // Mikrofon dinleniyorsa yankıyı önlemek için önce konuşma tanıma durdurulur
            if (_konusmaTanimaServisi.DinleniyorMu)
            {
                _konusmaTanimaServisi.DinlemeyiDurdur();
                SttButonDurumlariniGuncelle(false);
            }

            try
            {
                _metinOkumaServisi.HizAyarla(trkSesHizi.Value);
                _metinOkumaServisi.SeviyeAyarla(trkSesSeviyesi.Value);
                _metinOkumaServisi.OkuAsync(metin);
            }
            catch (Exception ex)
            {
                TtsButonDurumlariniGuncelle(SynthesizerState.Ready);
                DurumGostergesiniGuncelle(AktifIslemDurumu.HataDurumu, ex.Message);
                MessageBox.Show(
                    this,
                    ex.Message,
                    "Sesli Okuma Başlatılamadı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void btnTtsDuraklatDevam_Click(object? sender, EventArgs e)
        {
            try
            {
                if (_metinOkumaServisi.MevcutDurum == SynthesizerState.Speaking)
                {
                    _metinOkumaServisi.Duraklat();
                }
                else if (_metinOkumaServisi.MevcutDurum == SynthesizerState.Paused)
                {
                    _metinOkumaServisi.DevamEt();
                }
            }
            catch (Exception ex)
            {
                DurumGostergesiniGuncelle(AktifIslemDurumu.HataDurumu, "Duraklat/Devam işlemi başarısız: " + ex.Message);
            }
        }

        private void btnTtsDurdur_Click(object? sender, EventArgs e)
        {
            _metinOkumaServisi.Durdur();
            rtbTtsMetin.SelectionLength = 0;
            lblOkunanKelime.Text = "Okunan Kelime: -";
            TtsButonDurumlariniGuncelle(SynthesizerState.Ready);
            DurumGostergesiniGuncelle(AktifIslemDurumu.Hazir, "Sesli okuma durduruldu.");
        }

        private void btnTtsTemizle_Click(object? sender, EventArgs e)
        {
            _metinOkumaServisi.Durdur();
            rtbTtsMetin.Clear();
            lblOkunanKelime.Text = "Okunan Kelime: -";
            TtsButonDurumlariniGuncelle(SynthesizerState.Ready);
            DurumGostergesiniGuncelle(AktifIslemDurumu.Hazir);
            rtbTtsMetin.Focus();
        }

        private void btnTtsTxtYukle_Click(object? sender, EventArgs e)
        {
            using (OpenFileDialog openDialog = new OpenFileDialog())
            {
                openDialog.Title = "Seslendirilecek Metin Dosyasını Seçin";
                openDialog.Filter = "Metin Dosyası (*.txt)|*.txt|Tüm Dosyalar (*.*)|*.*";

                if (openDialog.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    _metinOkumaServisi.Durdur();
                    string icerik = _metinDosyaServisi.MetinOku(openDialog.FileName);
                    rtbTtsMetin.Text = icerik;
                    lblOkunanKelime.Text = "Okunan Kelime: -";
                    TtsButonDurumlariniGuncelle(SynthesizerState.Ready);
                    DurumGostergesiniGuncelle(
                        AktifIslemDurumu.Hazir,
                        "Metin dosyası yüklendi: " + Path.GetFileName(openDialog.FileName));
                }
                catch (Exception ex)
                {
                    DurumGostergesiniGuncelle(AktifIslemDurumu.HataDurumu, "Metin dosyası okunamadı: " + ex.Message);
                    MessageBox.Show(
                        this,
                        "Metin dosyası yüklenirken hata oluştu:\n" + ex.Message,
                        "Dosya Okuma Hatası",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private void btnTtsWavKaydet_Click(object? sender, EventArgs e)
        {
            string metin = rtbTtsMetin.Text;
            if (string.IsNullOrWhiteSpace(metin))
            {
                DurumGostergesiniGuncelle(AktifIslemDurumu.HataDurumu, "WAV olarak kaydetmek için önce metin girmelisiniz.");
                MessageBox.Show(
                    this,
                    "WAV ses dosyası oluşturmak için metin kutusunda en az bir kelime bulunmalıdır.",
                    "Metin Bulunamadı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog saveDialog = new SaveFileDialog())
            {
                saveDialog.Title = "Metni WAV Ses Dosyası Olarak Kaydet";
                saveDialog.Filter = "WAV Ses Dosyası (*.wav)|*.wav";
                saveDialog.DefaultExt = "wav";
                saveDialog.FileName = "TTS_SesKaydi_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".wav";

                if (saveDialog.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    DurumGostergesiniGuncelle(AktifIslemDurumu.SesDosyasiIsleniyor, "Metin WAV ses dosyasına dönüştürülüyor...");
                    Cursor = Cursors.WaitCursor;
                    Application.DoEvents();

                    _metinOkumaServisi.WavOlarakKaydet(metin, saveDialog.FileName);

                    DurumGostergesiniGuncelle(
                        AktifIslemDurumu.Hazir,
                        "WAV ses dosyası kaydedildi: " + Path.GetFileName(saveDialog.FileName));

                    MessageBox.Show(
                        this,
                        "Metin başarıyla WAV ses dosyası olarak kaydedildi:\n" + saveDialog.FileName + "\n\n" +
                        "İpucu: Bu dosyayı sağ bölümdeki 'WAV Dosyasından Tanı' butonu ile test edebilirsiniz.",
                        "WAV Kaydı Başarılı",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    DurumGostergesiniGuncelle(AktifIslemDurumu.HataDurumu, "WAV kaydı başarısız: " + ex.Message);
                    MessageBox.Show(
                        this,
                        "WAV ses dosyası oluşturulurken bir hata meydana geldi:\n" + ex.Message,
                        "Kaydetme Hatası",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
                finally
                {
                    Cursor = Cursors.Default;
                }
            }
        }

        private void OnTtsSpeakProgress(object? sender, SpeakProgressEventArgs e)
        {
            UiThreadCalistir(delegate
            {
                int metinUzunlugu = rtbTtsMetin.TextLength;
                if (e.CharacterPosition >= 0 && e.CharacterCount > 0 && e.CharacterPosition < metinUzunlugu)
                {
                    int kalanUzunluk = metinUzunlugu - e.CharacterPosition;
                    int secimUzunlugu = e.CharacterCount < kalanUzunluk ? e.CharacterCount : kalanUzunluk;
                    rtbTtsMetin.Select(e.CharacterPosition, secimUzunlugu);
                    rtbTtsMetin.ScrollToCaret();
                }

                string okunanKelime = string.IsNullOrWhiteSpace(e.Text) ? "-" : e.Text;
                lblOkunanKelime.Text = "Okunan Kelime: \"" + okunanKelime + "\"";
            });
        }

        private void OnTtsStateChanged(object? sender, System.Speech.Synthesis.StateChangedEventArgs e)
        {
            UiThreadCalistir(delegate
            {
                TtsButonDurumlariniGuncelle(e.State);

                if (e.State == SynthesizerState.Speaking)
                {
                    DurumGostergesiniGuncelle(AktifIslemDurumu.SesliOkunuyor);
                }
                else if (e.State == SynthesizerState.Paused)
                {
                    DurumGostergesiniGuncelle(AktifIslemDurumu.OkumaDuraklatildi);
                }
            });
        }

        private void OnTtsSpeakCompleted(object? sender, SpeakCompletedEventArgs e)
        {
            UiThreadCalistir(delegate
            {
                rtbTtsMetin.SelectionLength = 0;
                lblOkunanKelime.Text = "Okunan Kelime: -";
                TtsButonDurumlariniGuncelle(SynthesizerState.Ready);

                if (e.Error != null)
                {
                    DurumGostergesiniGuncelle(AktifIslemDurumu.HataDurumu, "Sesli okuma hatası: " + e.Error.Message);
                    return;
                }

                if (!_konusmaTanimaServisi.DinleniyorMu)
                {
                    DurumGostergesiniGuncelle(AktifIslemDurumu.Hazir);
                }
            });
        }

        private void cmbSttMotorlar_SelectedIndexChanged(object? sender, EventArgs e)
        {
            MotorSecenekOgesi? seciliMotor = cmbSttMotorlar.SelectedItem as MotorSecenekOgesi;
            if (seciliMotor != null)
            {
                _konusmaTanimaServisi.MotorSec(seciliMotor.MotorId);
                SttButonDurumlariniGuncelle(_konusmaTanimaServisi.DinleniyorMu);
            }
        }

        private async void btnSttBaslat_Click(object? sender, EventArgs e)
        {
            if (_metinOkumaServisi.MevcutDurum != SynthesizerState.Ready)
            {
                _metinOkumaServisi.Durdur();
                TtsButonDurumlariniGuncelle(SynthesizerState.Ready);
            }

            ButonDurumuAyarla(btnSttBaslat, false, RenkYesilButon, Color.White);
            ButonDurumuAyarla(btnSttWavTani, false, Color.FromArgb(29, 78, 216), Color.White);
            cmbSttMotorlar.Enabled = false;
            lblCanliTahmin.Text = "Konuşma tanıma motoru hazırlanıyor...";

            TanimaBaslatmaSonucu sonuc = await _konusmaTanimaServisi.MikrofonDinlemeyiBaslatAsync();

            if (!sonuc.Basarili)
            {
                lblCanliTahmin.Text = "Anlık Algılama: -";
                SttButonDurumlariniGuncelle(false);
                DurumGostergesiniGuncelle(AktifIslemDurumu.HataDurumu, sonuc.KisaMesaj);
                MessageBox.Show(
                    this,
                    sonuc.DetayliMesaj,
                    "Konuşma Tanıma Uyarısı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            lblCanliTahmin.Text = "Anlık Algılama: Mikrofon dinleniyor, konuşabilirsiniz...";
            SttButonDurumlariniGuncelle(true);
            DurumGostergesiniGuncelle(AktifIslemDurumu.MikrofonDinleniyor, sonuc.KisaMesaj);
        }

        private void btnSttDurdur_Click(object? sender, EventArgs e)
        {
            _konusmaTanimaServisi.DinlemeyiDurdur();
            prgMikrofonSeviyesi.Value = 0;
            lblMikrofonYuzde.Text = "%0";
            lblCanliTahmin.Text = "Anlık Algılama: -";
            SttButonDurumlariniGuncelle(false);
            DurumGostergesiniGuncelle(AktifIslemDurumu.Hazir, "Mikrofon dinleme durduruldu.");
        }

        private async void btnSttWavTani_Click(object? sender, EventArgs e)
        {
            string secilenDosyaYolu;
            using (OpenFileDialog openDialog = new OpenFileDialog())
            {
                openDialog.Title = "Konuşma Tanıma İçin WAV Ses Dosyası Seçin";
                openDialog.Filter = "WAV Ses Dosyaları (*.wav)|*.wav|Tüm Dosyalar (*.*)|*.*";

                if (openDialog.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                secilenDosyaYolu = openDialog.FileName;
            }

            if (_metinOkumaServisi.MevcutDurum != SynthesizerState.Ready)
            {
                _metinOkumaServisi.Durdur();
                TtsButonDurumlariniGuncelle(SynthesizerState.Ready);
            }

            ButonDurumuAyarla(btnSttBaslat, false, RenkYesilButon, Color.White);
            ButonDurumuAyarla(btnSttWavTani, false, Color.FromArgb(29, 78, 216), Color.White);
            cmbSttMotorlar.Enabled = false;

            TanimaBaslatmaSonucu sonuc = await _konusmaTanimaServisi.WavDosyasindanTaniAsync(secilenDosyaYolu);

            if (!sonuc.Basarili)
            {
                SttButonDurumlariniGuncelle(false);
                DurumGostergesiniGuncelle(AktifIslemDurumu.HataDurumu, sonuc.KisaMesaj);
                MessageBox.Show(
                    this,
                    sonuc.DetayliMesaj,
                    "WAV Dosyasından Tanıma Başlatılamadı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string dosyaAdi = Path.GetFileName(secilenDosyaYolu);
            lblCanliTahmin.Text = "WAV Çözümleniyor: " + dosyaAdi;
            SttButonDurumlariniGuncelle(true);
            DurumGostergesiniGuncelle(
                AktifIslemDurumu.SesDosyasiIsleniyor,
                "\"" + dosyaAdi + "\" dosyası çözümleniyor...");
        }

        private void btnSttTemizle_Click(object? sender, EventArgs e)
        {
            rtbSttMetin.Clear();
            _tanimaGecmisi.Clear();
            lstTanimaGecmisi.Items.Clear();
            lblGecmisBaslik.Text = "Zaman Damgalı Konuşma Tanıma Geçmişi (Toplam: 0):";
            lblCanliTahmin.Text = "Anlık Algılama: -";

            if (!_konusmaTanimaServisi.DinleniyorMu && _metinOkumaServisi.MevcutDurum == SynthesizerState.Ready)
            {
                DurumGostergesiniGuncelle(AktifIslemDurumu.Hazir);
            }
        }

        private void btnSttTxtKaydet_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(rtbSttMetin.Text) && _tanimaGecmisi.Count == 0)
            {
                DurumGostergesiniGuncelle(AktifIslemDurumu.HataDurumu, "Kaydedilecek dönüştürülmüş konuşma metni bulunmuyor.");
                MessageBox.Show(
                    this,
                    "TXT dosyası olarak kaydetmek için önce konuşma tanıma yapmalı veya sağdaki metin kutusuna içerik eklemelisiniz.",
                    "Kaydedilecek Metin Yok",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog saveDialog = new SaveFileDialog())
            {
                saveDialog.Title = "Dönüştürülen Konuşma Metnini TXT Olarak Kaydet";
                saveDialog.Filter = "Metin Dosyası (*.txt)|*.txt";
                saveDialog.DefaultExt = "txt";
                saveDialog.FileName = "KonusmaTanima_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".txt";

                if (saveDialog.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    _metinDosyaServisi.KonusmaMetniniKaydet(
                        saveDialog.FileName,
                        rtbSttMetin.Text,
                        _tanimaGecmisi);

                    DurumGostergesiniGuncelle(
                        AktifIslemDurumu.Hazir,
                        "Konuşma metni ve geçmiş kaydedildi: " + Path.GetFileName(saveDialog.FileName));

                    MessageBox.Show(
                        this,
                        "Dönüştürülen konuşma metni ve " + _tanimaGecmisi.Count +
                        " adet zaman damgalı geçmiş kaydı kaydedildi:\n\n" + saveDialog.FileName,
                        "Metin Dosyası Kaydedildi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    DurumGostergesiniGuncelle(AktifIslemDurumu.HataDurumu, "Metin dosyası kaydedilemedi: " + ex.Message);
                    MessageBox.Show(
                        this,
                        "Dosya kaydedilirken hata oluştu:\n" + ex.Message,
                        "Kaydetme Hatası",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private void OnSttKonusmaTanindi(object? sender, KonusmaTanimaKaydi kayit)
        {
            TanimaKaydiEkle(kayit);
        }

        private void OnSttAnlikTahminGuncellendi(object? sender, string tahmin)
        {
            UiThreadCalistir(delegate
            {
                lblCanliTahmin.Text = "Anlık Algılama: " + tahmin + "...";
            });
        }

        private void OnSttSesSeviyesiGuncellendi(object? sender, int seviye)
        {
            UiThreadCalistir(delegate
            {
                int sinirliSeviye = seviye;
                if (sinirliSeviye < 0)
                {
                    sinirliSeviye = 0;
                }
                else if (sinirliSeviye > 100)
                {
                    sinirliSeviye = 100;
                }

                prgMikrofonSeviyesi.Value = sinirliSeviye;
                lblMikrofonYuzde.Text = "%" + sinirliSeviye;
            });
        }

        private void OnSttDurumBilgisiGuncellendi(object? sender, string mesaj)
        {
            if (string.IsNullOrWhiteSpace(mesaj))
            {
                return;
            }

            UiThreadCalistir(delegate
            {
                lblCanliTahmin.Text = mesaj;
                DurumGostergesiniGuncelle(AktifIslemDurumu.SesDosyasiIsleniyor, mesaj);
            });
        }

        private void OnSttDinlemeTamamlandi(object? sender, DinlemeTamamlandiEventArgs e)
        {
            UiThreadCalistir(delegate
            {
                prgMikrofonSeviyesi.Value = 0;
                lblMikrofonYuzde.Text = "%0";
                SttButonDurumlariniGuncelle(false);

                if (!string.IsNullOrWhiteSpace(e.HataMesaji))
                {
                    DurumGostergesiniGuncelle(AktifIslemDurumu.HataDurumu, e.HataMesaji);
                    return;
                }

                if (e.Kaynak == "WAV Dosyası" && !e.IptalEdildi)
                {
                    if (e.TaninanIfadeSayisi > 0)
                    {
                        DurumGostergesiniGuncelle(
                            AktifIslemDurumu.Hazir,
                            "WAV çözümleme tamamlandı (" + e.TaninanIfadeSayisi + " ifade tanındı).");
                    }
                    else
                    {
                        lblCanliTahmin.Text = "Anlık Algılama: WAV dosyasında eşleşen konuşma bulunamadı.";
                        DurumGostergesiniGuncelle(
                            AktifIslemDurumu.HataDurumu,
                            "WAV dosyasında seçili dil motoruyla eşleşen konuşma algılanamadı (dil uyumunu kontrol edin).");
                    }
                    return;
                }

                if (_metinOkumaServisi.MevcutDurum == SynthesizerState.Ready)
                {
                    DurumGostergesiniGuncelle(AktifIslemDurumu.Hazir);
                }
            });
        }

        private void TtsButonDurumlariniGuncelle(SynthesizerState durum)
        {
            switch (durum)
            {
                case SynthesizerState.Speaking:
                    ButonDurumuAyarla(btnTtsBaslat, false, RenkMaviButon, Color.White);
                    ButonDurumuAyarla(btnTtsDuraklatDevam, true, RenkKehribarButon, Color.White);
                    btnTtsDuraklatDevam.Text = "Duraklat";
                    ButonDurumuAyarla(btnTtsDurdur, true, RenkKirmiziButon, Color.White);
                    break;

                case SynthesizerState.Paused:
                    ButonDurumuAyarla(btnTtsBaslat, false, RenkMaviButon, Color.White);
                    ButonDurumuAyarla(btnTtsDuraklatDevam, true, RenkYesilButon, Color.White);
                    btnTtsDuraklatDevam.Text = "Devam Et";
                    ButonDurumuAyarla(btnTtsDurdur, true, RenkKirmiziButon, Color.White);
                    break;

                case SynthesizerState.Ready:
                default:
                    ButonDurumuAyarla(btnTtsBaslat, true, RenkMaviButon, Color.White);
                    ButonDurumuAyarla(btnTtsDuraklatDevam, false, RenkKehribarButon, Color.White);
                    btnTtsDuraklatDevam.Text = "Duraklat";
                    ButonDurumuAyarla(btnTtsDurdur, false, RenkKirmiziButon, Color.White);
                    break;
            }
        }

        private void SttButonDurumlariniGuncelle(bool dinleniyor)
        {
            ButonDurumuAyarla(btnSttBaslat, !dinleniyor, RenkYesilButon, Color.White);
            ButonDurumuAyarla(btnSttDurdur, dinleniyor, RenkKirmiziButon, Color.White);
            ButonDurumuAyarla(btnSttWavTani, !dinleniyor, Color.FromArgb(29, 78, 216), Color.White);
            cmbSttMotorlar.Enabled = !dinleniyor;
        }

        private static void ButonDurumuAyarla(Button buton, bool etkin, Color etkinArkaPlan, Color etkinYaziRengi)
        {
            buton.Enabled = etkin;
            buton.BackColor = etkin ? etkinArkaPlan : RenkPasifArkaPlan;
            buton.ForeColor = etkin ? etkinYaziRengi : RenkPasifYazi;
        }

        private void UiThreadCalistir(Action islem)
        {
            if (IsDisposed)
            {
                return;
            }

            if (InvokeRequired)
            {
                try
                {
                    BeginInvoke(islem);
                }
                catch (ObjectDisposedException)
                {
                }
            }
            else
            {
                islem();
            }
        }

        private void ServisleriTemizle()
        {
            if (_servislerTemizlendi)
            {
                return;
            }

            _servislerTemizlendi = true;

            _metinOkumaServisi.SpeakProgress -= OnTtsSpeakProgress;
            _metinOkumaServisi.StateChanged -= OnTtsStateChanged;
            _metinOkumaServisi.SpeakCompleted -= OnTtsSpeakCompleted;
            _metinOkumaServisi.Dispose();

            _konusmaTanimaServisi.KonusmaTanindi -= OnSttKonusmaTanindi;
            _konusmaTanimaServisi.AnlikTahminGuncellendi -= OnSttAnlikTahminGuncellendi;
            _konusmaTanimaServisi.SesSeviyesiGuncellendi -= OnSttSesSeviyesiGuncellendi;
            _konusmaTanimaServisi.DurumBilgisiGuncellendi -= OnSttDurumBilgisiGuncellendi;
            _konusmaTanimaServisi.DinlemeTamamlandi -= OnSttDinlemeTamamlandi;
            _konusmaTanimaServisi.Dispose();
        }

        private class SesSecenekOgesi
        {
            public string SesAdi { get; set; }
            public string GorunenAd { get; set; }

            public SesSecenekOgesi(string sesAdi, string gorunenAd)
            {
                SesAdi = sesAdi;
                GorunenAd = gorunenAd;
            }

            public override string ToString()
            {
                return GorunenAd;
            }
        }

        private class MotorSecenekOgesi
        {
            public string MotorId { get; set; }
            public string GorunenAd { get; set; }

            public MotorSecenekOgesi(string motorId, string gorunenAd)
            {
                MotorId = motorId;
                GorunenAd = gorunenAd;
            }

            public override string ToString()
            {
                return GorunenAd;
            }
        }
    }
}
