# YMH 219 - Metinden Sese ve Sesten Metne Masaüstü Uygulaması

## 1. Proje Adı ve Kısa Açıklama

**YMH219-SpeechApp**, Fırat Üniversitesi Teknoloji Fakültesi Yazılım Mühendisliği Bölümü **YMH 219 - Nesne Tabanlı Programlama** dersi kapsamında C# ve Windows Forms kullanılarak geliştirilmiş bir masaüstü uygulamasıdır.

Uygulama, tek bir ana form üzerinde iki temel işlevi bir arada sunmaktadır:

- **Metinden Sese (Text-to-Speech / TTS):** Kullanıcının metin kutusuna yazdığı veya `.txt` dosyasından yüklediği metinleri seçilen ses profili, hız ve ses seviyesi ayarlarıyla seslendirir; istendiğinde `16 kHz 16-bit Mono PCM` `.wav` ses dosyası olarak kaydeder.
- **Sesten Metne (Speech-to-Text / STT):** **Türkçe (`tr-TR`)** ve **İngilizce (`en-US`)** çevrimdışı Vosk konuşma tanıma modelleri (ve varsa Windows SAPI motorları) ile mikrofon üzerinden canlı konuşmaları veya seçilen `.wav` ses dosyasındaki ifadeleri metne dönüştürür, güven skoru ve zaman bilgisiyle geçmiş listesine ekler ve `.txt` dosyası olarak dışa aktarır.

Proje yapısı nesne tabanlı programlama ilkelerine uygun şekilde `Models`, `Services` ve `Forms` katmanlarına ayrılarak düzenlenmiştir.

### Proje Klasör Yapısı

```text
YMH219-SpeechApp/
├── YMH219-SpeechApp.sln
├── README.md
├── screenshots/
│   ├── tts-sesli-okuma.png
│   ├── stt-konusma-tanima.png
│   └── hata-ve-dosya-kayit.png
└── YMH219-SpeechApp/
    ├── YMH219-SpeechApp.csproj
    ├── Program.cs
    ├── Models/
    │   ├── AktifIslemDurumu.cs
    │   ├── KonusmaTanimaKaydi.cs
    │   └── TanimaMotorBilgisi.cs
    ├── Services/
    │   ├── MetinOkumaServisi.cs
    │   ├── KonusmaTanimaServisi.cs
    │   └── MetinDosyaServisi.cs
    └── Forms/
        ├── MainForm.cs
        └── MainForm.Designer.cs
```

---

## 2. Kullanılan Teknoloji ve NuGet Paketleri

| Bileşen | Detay |
| --- | --- |
| **Programlama Dili** | C# |
| **Hedef Çerçeve** | `.NET 10.0` (`net10.0-windows`) |
| **Arayüz Teknolojisi** | Windows Forms (`UseWindowsForms`) |
| **NuGet Paketleri** | [`System.Speech`](https://www.nuget.org/packages/System.Speech) (`10.0.0`), [`Vosk`](https://www.nuget.org/packages/Vosk) (`0.3.38`), [`NAudio.WinMM`](https://www.nuget.org/packages/NAudio.WinMM) (`2.2.1`) |
| **Kullanılan Temel Sınıflar** | `SpeechSynthesizer`, `VoskRecognizer`, `Model`, `WaveInEvent`, `WaveFileReader`, `SpeechRecognitionEngine` |

---

## 3. Kurulum ve Çalıştırma Adımları

### Ön Gereksinimler

- **İşletim Sistemi:** Windows 10 veya Windows 11.
- **SDK / IDE:** [.NET 10 SDK](https://dotnet.microsoft.com/download) veya Visual Studio 2022 / 2026.
- **Türkçe Konuşma Tanıma Modeli:** Windows'un yerleşik SAPI altyapısında Türkçe konuşma tanıma motoru bulunmadığı için uygulama **Vosk Türkçe (`vosk-model-small-tr-0.3`)** ve **İngilizce (`vosk-model-small-en-us-0.15`)** çevrimdışı modellerini destekler. Model dosyası bilgisayarda yoksa ilk kullanımda otomatik olarak `%LocalAppData%\YMH219-SpeechApp\Models` klasörüne indirilir ve sonraki çalışmalarda internet gerektirmeden doğrudan çevrimdışı çalışır.

### Komut Satırı ile Çalıştırma

```powershell
cd YMH219-SpeechApp
dotnet restore YMH219-SpeechApp.sln
dotnet build YMH219-SpeechApp.sln -c Release
dotnet run --project .\YMH219-SpeechApp\YMH219-SpeechApp.csproj
```

Visual Studio üzerinden çalıştırmak için `YMH219-SpeechApp.sln` dosyasını açıp **F5** tuşuna basmak yeterlidir.

---

## 4. Uygulamanın Temel Özellikleri

### Metinden Sese (Text-to-Speech) Bölümü
- **Ses Seçimi:** Sistemde kurulu olan ses profillerini (`SpeechSynthesizer.GetInstalledVoices()`) otomatik listeler; Türkçe ses (*Microsoft Tolga*) kuruluysa öncelikli olarak seçer.
- **Hız ve Ses Seviyesi Kontrolü:** `-10` ile `+10` aralığında konuşma hızı (`Rate`) ve `0` ile `100` aralığında ses seviyesi (`Volume`) `TrackBar` kontrolleriyle ayarlanabilir.
- **Okuma Kontrolleri:** **Seslendir**, **Duraklat** / **Devam Et**, **Durdur** ve **Metni Temizle** butonları okuma durumuna göre aktif veya pasif hale gelir.
- **Kelime Takibi:** Sesli okuma sırasında o anda okunan kelime metin kutusu içinde seçilerek vurgulanır ve alt etikette gösterilir.
- **TXT Yükleme ve WAV Kaydetme:** **TXT Yükle** butonu ile dışarıdan `.txt` dosyası metin kutusuna aktarılabilir; **WAV Kaydet** butonu ile metin `.wav` ses dosyasına dönüştürülebilir.

### Sesten Metne (Speech-to-Text) Bölümü
- **Türkçe ve İngilizce Çevrimdışı Konuşma Tanıma:** Varsayılan olarak **Türkçe (`tr-TR`)** Vosk konuşma modeli seçili gelir; ek Windows dil paketi kurulumuna ihtiyaç duymadan serbest Türkçe ve İngilizce konuşmaları metne dönüştürür.
- **Mikrofon ile Canlı Dinleme:** `WaveInEvent` üzerinden mikrofon sesini dinler, `ProgressBar` ile ses seviyesini ve ara konuşma tahminlerini anlık olarak ekranda gösterir.
- **WAV Dosyasından Konuşma Tanıma:** Mikrofon bulunmayan bilgisayarlarda da test yapılabilmesi için **WAV Dosyasından Tanı** butonu ile `.wav` dosyalarındaki konuşmaları metne çevirir.
- **Zaman Damgalı Tanıma Geçmişi:** Tanınan her ifadeyi saat, yüzde güven skoru ve kaynak bilgisiyle (`[SS:DD:sn] (%Güven - Kaynak): Metin`) geçmiş listesine ekler.
- **TXT Olarak Kaydetme:** **TXT Kaydet** butonu ile dönüştürülen konuşma metni ve geçmiş listesi UTF-8 kodlamalı `.txt` dosyasına kaydedilir.

### Durum Göstergesi ve Hata Yönetimi
- Formun üst kısmındaki durum şeridi o anki işleme göre (*Hazır*, *Metinden Sese Aktif*, *Okuma Duraklatıldı*, *Sesten Metne Aktif*, *Ses Dosyası İşleniyor*, *Uyarı / Hata*) renk ve açıklama değiştirir.
- Mikrofon takılı olmadığında, mikrofon erişim izni kapalı olduğunda veya ilk model indirmesi sırasında bağlantı kurulamadığında uygulama kapanmaz; kullanıcıya anlaşılır Türkçe uyarı ve çözüm adımlarını gösterir.
- Form yerleşimi `TableLayoutPanel` kullanılarak hazırlandığı için pencere boyutu değiştirildiğinde veya farklı ekran ölçeklerinde (örneğin %150 DPI) kontroller düzenli kalır.

---

## 5. Ekran Görüntüleri

### 1. Metinden Sese (Text-to-Speech) - Sesli Okuma ve Kelime Vurgulama
![Text-to-Speech Sesli Okuma Ekranı](screenshots/tts-sesli-okuma.png)

### 2. Sesten Metne (Speech-to-Text) - Türkçe Konuşma Tanıma ve Zaman Damgalı Geçmiş
![Speech-to-Text Konuşma Tanıma Ekranı](screenshots/stt-konusma-tanima.png)

### 3. Hata Yönetimi ve Dosya Kayıt İşlemleri
![Hata Yönetimi ve Dosya Kayıt Ekranı](screenshots/hata-ve-dosya-kayit.png)

---

## 6. Bilinen Sınırlamalar ve Geliştirme Notları

- **Windows Platform Bağımlılığı:** Windows Forms, `System.Speech` ve `NAudio.WinMM` kullanıldığı için uygulama yalnızca Windows işletim sisteminde çalışır.
- **İlk Kullanım Model İndirmesi:** Yaklaşık 36 MB boyutundaki çevrimdışı Vosk konuşma modeli kaynak kod deposunu şişirmemek için `.gitignore` ile hariç tutulmuştur; model yerel önbellekte (`%LocalAppData%\YMH219-SpeechApp\Models`) yoksa yalnızca ilk kullanımda otomatik indirilir.
- **Ses Dosyası Formatı:** `WAV Dosyasından Tanı` özelliği standart PCM / IEEE-Float `.wav` dosyalarıyla çalışmaktadır. Uygulamanın sol bölümündeki `WAV Kaydet` çıktıları doğrudan uyumludur.

---

## 7. Öğrenci Bilgileri

| Bilgi | Detay |
| --- | --- |
| **Ad Soyad** | Ozan Diyar Ay |
| **Öğrenci Numarası** | 250541062 |
| **Üniversite / Bölüm** | Fırat Üniversitesi - Teknoloji Fakültesi, Yazılım Mühendisliği |
| **Ders** | YMH 219 - Nesne Tabanlı Programlama |
