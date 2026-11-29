namespace YMH219_SpeechApp.Models
{
    // Konuşma tanıma (STT) dil motoru seçenek bilgilerini tutan sınıf
    public class TanimaMotorBilgisi
    {
        public string MotorId { get; set; }
        public string KulturKodu { get; set; }
        public string GorunenAd { get; set; }
        public bool VoskTabanliMi { get; set; }

        public TanimaMotorBilgisi(string motorId, string kulturKodu, string gorunenAd, bool voskTabanliMi)
        {
            MotorId = motorId != null ? motorId : string.Empty;
            KulturKodu = kulturKodu != null ? kulturKodu : string.Empty;
            GorunenAd = gorunenAd != null ? gorunenAd : string.Empty;
            VoskTabanliMi = voskTabanliMi;
        }

        public override string ToString()
        {
            return GorunenAd;
        }
    }
}
