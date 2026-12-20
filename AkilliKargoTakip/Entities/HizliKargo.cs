using System.ComponentModel;

namespace AkilliKargoTakip.Entities
{
    /// <summary>
    /// Öncelikli taşıma ve kısa teslimat süresine sahip ekspres kargo gönderisini temsil eder.
    /// </summary>
    public class HizliKargo : KargoBase
    {
        private int _oncelikSeviyesi = 2;

        /// <summary>
        /// Teslimat öncelik seviyesi (1: Aynı Gün, 2: Ertesi Gün, 3: Ekspres).
        /// </summary>
        [DisplayName("Öncelik Seviyesi")]
        public int OncelikSeviyesi
        {
            get => _oncelikSeviyesi;
            set
            {
                if (value < 1 || value > 3)
                {
                    throw new ArgumentOutOfRangeException(
                        nameof(OncelikSeviyesi),
                        "Öncelik seviyesi 1 (Aynı Gün), 2 (Ertesi Gün) veya 3 (Ekspres) olmalıdır.");
                }

                _oncelikSeviyesi = value;
            }
        }

        /// <summary>
        /// Alıcıya SMS bildirim gönderilip gönderilmeyeceğini belirtir.
        /// </summary>
        [DisplayName("SMS Bildirimi")]
        public bool SmsBildirimiAktifMi { get; set; } = true;

        /// <inheritdoc />
        [DisplayName("Kargo Türü")]
        public override string KargoTuruAdi => "Hızlı Kargo";

        /// <summary>
        /// Entity Framework Core için parametresiz kurucu.
        /// </summary>
        public HizliKargo()
        {
        }

        /// <summary>
        /// Yeni bir hızlı kargo oluşturur ve ücret/teslim tarihini hesaplar.
        /// </summary>
        public HizliKargo(
            int gondericiId,
            int aliciId,
            int cikisSubesiId,
            int varisSubesiId,
            double agirlikKg,
            double desi,
            double mesafeKm,
            int oncelikSeviyesi = 2,
            bool smsBildirimiAktifMi = true,
            string aciklama = "")
            : base(gondericiId, aliciId, cikisSubesiId, varisSubesiId, agirlikKg, desi, mesafeKm, aciklama)
        {
            OncelikSeviyesi = oncelikSeviyesi;
            SmsBildirimiAktifMi = smsBildirimiAktifMi;
            UcretVeTeslimatHesapla();
        }

        /// <inheritdoc />
        public override decimal UcretHesapla()
        {
            decimal bazUcret = 90m;
            decimal birimUcret = (decimal)FaturalandirilacakBirim * 18m;
            decimal mesafeUcreti = (decimal)MesafeKm * 0.25m;
            decimal oncelikEkUcreti = OncelikSeviyesi switch
            {
                1 => 80m,
                2 => 45m,
                _ => 20m
            };

            return bazUcret + birimUcret + mesafeUcreti + oncelikEkUcreti;
        }

        /// <inheritdoc />
        public override int TahminiTeslimatGunSayisi()
        {
            return OncelikSeviyesi switch
            {
                1 => 0,
                2 => 1,
                _ => 2
            };
        }

        /// <inheritdoc />
        public override string OzetBilgiGetir()
        {
            string oncelikAdi = OncelikSeviyesi switch
            {
                1 => "Aynı Gün",
                2 => "Ertesi Gün",
                _ => "Ekspres"
            };
            string smsMetni = SmsBildirimiAktifMi ? "Aktif" : "Pasif";

            return $"{base.OzetBilgiGetir()} | Öncelik: {oncelikAdi} | SMS: {smsMetni}";
        }
    }
}
