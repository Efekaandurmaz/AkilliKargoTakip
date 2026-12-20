using System.ComponentModel;

namespace AkilliKargoTakip.Entities
{
    /// <summary>
    /// Tüm kargo türlerinin türediği soyut temel sınıf.
    /// Kalıtım, kapsülleme ve çok biçimlilik (polymorphism) yapısının merkezidir.
    /// </summary>
    public abstract class KargoBase : BaseEntity, IUcretlendirilebilir
    {
        private string _takipNo;
        private double _agirlikKg = 1.0;
        private double _desi = 1.0;
        private double _mesafeKm = 10.0;
        private string _aciklama = string.Empty;

        /// <summary>
        /// Sistem tarafından otomatik üretilen benzersiz kargo takip numarası.
        /// Dışarıdan doğrudan değiştirilemez (kapsülleme).
        /// </summary>
        [DisplayName("Takip No")]
        public string TakipNo
        {
            get => _takipNo;
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Takip numarası boş olamaz.", nameof(TakipNo));
                }

                _takipNo = value.Trim().ToUpperInvariant();
            }
        }

        /// <summary>
        /// Kargonun kilogram cinsinden ağırlığı (0'dan büyük, en fazla 1000 kg).
        /// </summary>
        [DisplayName("Ağırlık (kg)")]
        public double AgirlikKg
        {
            get => _agirlikKg;
            set
            {
                if (value <= 0 || value > 1000)
                {
                    throw new ArgumentOutOfRangeException(
                        nameof(AgirlikKg),
                        "Kargo ağırlığı 0'dan büyük ve en fazla 1000 kg olmalıdır.");
                }

                _agirlikKg = value;
            }
        }

        /// <summary>
        /// Kargonun hacimsel ağırlık (desi) değeri (0'dan büyük, en fazla 1000).
        /// </summary>
        [DisplayName("Desi")]
        public double Desi
        {
            get => _desi;
            set
            {
                if (value <= 0 || value > 1000)
                {
                    throw new ArgumentOutOfRangeException(
                        nameof(Desi),
                        "Desi değeri 0'dan büyük ve en fazla 1000 olmalıdır.");
                }

                _desi = value;
            }
        }

        /// <summary>
        /// Çıkış ve varış şubesi arasındaki kilometre cinsinden mesafe (0'dan büyük, en fazla 5000 km).
        /// </summary>
        [DisplayName("Mesafe (km)")]
        public double MesafeKm
        {
            get => _mesafeKm;
            set
            {
                if (value <= 0 || value > 5000)
                {
                    throw new ArgumentOutOfRangeException(
                        nameof(MesafeKm),
                        "Mesafe 0'dan büyük ve en fazla 5000 km olmalıdır.");
                }

                _mesafeKm = value;
            }
        }

        /// <summary>
        /// Gönderi içeriği veya özel notlar (en fazla 500 karakter).
        /// </summary>
        [DisplayName("Açıklama")]
        public string Aciklama
        {
            get => _aciklama;
            set
            {
                string temiz = (value ?? string.Empty).Trim();
                if (temiz.Length > 500)
                {
                    throw new ArgumentException("Açıklama en fazla 500 karakter olabilir.", nameof(Aciklama));
                }

                _aciklama = temiz;
            }
        }

        /// <summary>
        /// Kargonun güncel taşıma/teslimat durumu.
        /// </summary>
        [DisplayName("Durum")]
        public KargoDurumu Durum { get; set; } = KargoDurumu.Hazirlaniyor;

        /// <summary>
        /// Alt sınıfın <see cref="UcretHesapla"/> metoduna göre hesaplanan toplam ücret (₺).
        /// </summary>
        [DisplayName("Ücret (₺)")]
        public decimal Ucret { get; protected set; }

        /// <summary>
        /// Alt sınıfın <see cref="TahminiTeslimatGunSayisi"/> metoduna göre hesaplanan tahmini teslim tarihi.
        /// </summary>
        [DisplayName("Tahmini Teslim")]
        public DateTime TahminiTeslimTarihi { get; protected set; }

        /// <summary>
        /// Kargo teslim edildiğinde kaydedilen gerçek teslim tarih ve saati.
        /// </summary>
        [DisplayName("Teslim Tarihi")]
        public DateTime? TeslimTarihi { get; protected set; }

        /// <summary>
        /// Gönderici müşterinin kimlik numarası.
        /// </summary>
        [Browsable(false)]
        public int GondericiId { get; set; }

        /// <summary>
        /// Gönderici müşteri navigasyon özelliği.
        /// </summary>
        [Browsable(false)]
        public Musteri? Gonderici { get; set; }

        /// <summary>
        /// Alıcı müşterinin kimlik numarası.
        /// </summary>
        [Browsable(false)]
        public int AliciId { get; set; }

        /// <summary>
        /// Alıcı müşteri navigasyon özelliği.
        /// </summary>
        [Browsable(false)]
        public Musteri? Alici { get; set; }

        /// <summary>
        /// Çıkış şubesinin kimlik numarası.
        /// </summary>
        [Browsable(false)]
        public int CikisSubesiId { get; set; }

        /// <summary>
        /// Çıkış şubesi navigasyon özelliği.
        /// </summary>
        [Browsable(false)]
        public Sube? CikisSubesi { get; set; }

        /// <summary>
        /// Varış şubesinin kimlik numarası.
        /// </summary>
        [Browsable(false)]
        public int VarisSubesiId { get; set; }

        /// <summary>
        /// Varış şubesi navigasyon özelliği.
        /// </summary>
        [Browsable(false)]
        public Sube? VarisSubesi { get; set; }

        /// <summary>
        /// Kargonun atandığı kuryenin isteğe bağlı kimlik numarası.
        /// </summary>
        [Browsable(false)]
        public int? KuryeId { get; set; }

        /// <summary>
        /// Kargonun atandığı kurye navigasyon özelliği.
        /// </summary>
        [Browsable(false)]
        public Kurye? Kurye { get; set; }

        /// <summary>
        /// Kargoya ait tüm takip hareketleri.
        /// </summary>
        [Browsable(false)]
        public ICollection<KargoHareketi> Hareketler { get; set; } = new List<KargoHareketi>();

        /// <summary>
        /// Ücretlendirmede esas alınan ağırlık veya desi değerinden büyük olanı döndürür.
        /// </summary>
        protected double FaturalandirilacakBirim => Math.Max(AgirlikKg, Desi);

        /// <summary>
        /// Alt sınıfın görünen kargo türü adı.
        /// </summary>
        [DisplayName("Kargo Türü")]
        public abstract string KargoTuruAdi { get; }

        /// <summary>
        /// Entity Framework Core için parametresiz korumalı kurucu.
        /// </summary>
        protected KargoBase()
        {
            _takipNo = TakipNoUret();
            TahminiTeslimTarihi = OlusturmaTarihi.AddDays(2);
        }

        /// <summary>
        /// Temel kargo bilgilerini doğrulayarak başlatan korumalı kurucu.
        /// </summary>
        protected KargoBase(
            int gondericiId,
            int aliciId,
            int cikisSubesiId,
            int varisSubesiId,
            double agirlikKg,
            double desi,
            double mesafeKm,
            string aciklama = "") : this()
        {
            GondericiId = gondericiId;
            AliciId = aliciId;
            CikisSubesiId = cikisSubesiId;
            VarisSubesiId = varisSubesiId;
            AgirlikKg = agirlikKg;
            Desi = desi;
            MesafeKm = mesafeKm;
            Aciklama = aciklama;
        }

        /// <summary>
        /// Tarih ve rastgele benzersiz kod içeren yeni bir takip numarası üretir.
        /// </summary>
        public static string TakipNoUret()
        {
            return $"AKG-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";
        }

        /// <summary>
        /// Her kargo türüne özgü ücret hesaplama metodunu tanımlar (çok biçimlilik).
        /// </summary>
        public abstract decimal UcretHesapla();

        /// <summary>
        /// Mesafeye göre varsayılan tahmini teslimat gün sayısını hesaplar.
        /// </summary>
        public virtual int TahminiTeslimatGunSayisi()
        {
            return MesafeKm <= 300 ? 2 : MesafeKm <= 700 ? 3 : 4;
        }

        /// <summary>
        /// Alt sınıfın kurallarına göre ücret ve tahmini teslim tarihini yeniden hesaplar.
        /// </summary>
        public void UcretVeTeslimatHesapla()
        {
            Ucret = Math.Round(UcretHesapla(), 2);
            TahminiTeslimTarihi = OlusturmaTarihi.AddDays(TahminiTeslimatGunSayisi());
        }

        /// <summary>
        /// Kargo durumunu iş kurallarını kontrol ederek günceller.
        /// </summary>
        public virtual void DurumGuncelle(KargoDurumu yeniDurum)
        {
            if (Durum == KargoDurumu.TeslimEdildi || Durum == KargoDurumu.IptalEdildi)
            {
                throw new InvalidOperationException(
                    $"'{Durum}' durumundaki bir kargonun durumu değiştirilemez.");
            }

            Durum = yeniDurum;
            GuncellemeTarihi = DateTime.Now;

            if (yeniDurum == KargoDurumu.TeslimEdildi)
            {
                TeslimTarihi = DateTime.Now;
            }
        }

        /// <summary>
        /// Kargonun temel bilgilerini içeren okunabilir bir özet metin döndürür.
        /// </summary>
        public virtual string OzetBilgiGetir()
        {
            return $"Takip No: {TakipNo} | Tür: {KargoTuruAdi} | " +
                   $"Ağırlık/Desi: {AgirlikKg:0.##} kg / {Desi:0.##} desi | " +
                   $"Mesafe: {MesafeKm:0.##} km | Ücret: {Ucret:C2} | " +
                   $"Durum: {Durum} | Tahmini Teslim: {TahminiTeslimTarihi:dd.MM.yyyy}";
        }

        public override string ToString() => $"{TakipNo} - {KargoTuruAdi} ({Durum})";
    }
}
