using System.ComponentModel;

namespace AkilliKargoTakip.Entities
{
    /// <summary>
    /// Bir kargonun zaman içindeki durum değişikliklerini ve lokasyon geçmişini kaydeder.
    /// </summary>
    public class KargoHareketi : BaseEntity
    {
        private string _lokasyon = "Belirtilmedi";
        private string _aciklama = "İşlem kaydedildi";

        /// <summary>
        /// Hareketin ait olduğu kargonun kimlik numarası.
        /// </summary>
        [Browsable(false)]
        public int KargoId { get; set; }

        /// <summary>
        /// Hareketin ait olduğu kargo navigasyon özelliği.
        /// </summary>
        [Browsable(false)]
        public KargoBase? Kargo { get; set; }

        /// <summary>
        /// Hareketin gerçekleştiği şubenin isteğe bağlı kimlik numarası.
        /// </summary>
        [Browsable(false)]
        public int? SubeId { get; set; }

        /// <summary>
        /// Hareketin gerçekleştiği şube navigasyon özelliği.
        /// </summary>
        [Browsable(false)]
        public Sube? Sube { get; set; }

        /// <summary>
        /// Bu hareket sırasında kargonun aldığı durum.
        /// </summary>
        [DisplayName("Durum")]
        public KargoDurumu Durum { get; set; }

        /// <summary>
        /// Hareketin gerçekleştiği konum (şube, aktarma merkezi veya teslimat bölgesi).
        /// </summary>
        [DisplayName("Lokasyon")]
        public string Lokasyon
        {
            get => _lokasyon;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Lokasyon bilgisi boş bırakılamaz.", nameof(Lokasyon));
                }

                _lokasyon = value.Trim();
            }
        }

        /// <summary>
        /// Hareketle ilgili açıklayıcı işlem notu.
        /// </summary>
        [DisplayName("Açıklama")]
        public string Aciklama
        {
            get => _aciklama;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Hareket açıklaması boş bırakılamaz.", nameof(Aciklama));
                }

                _aciklama = value.Trim();
            }
        }

        /// <summary>
        /// Hareketin gerçekleştiği tarih ve saat.
        /// </summary>
        [DisplayName("İşlem Tarihi")]
        public DateTime IslemTarihi { get; set; } = DateTime.Now;

        /// <summary>
        /// Entity Framework Core ve WinForms bağlama işlemleri için parametresiz kurucu.
        /// </summary>
        public KargoHareketi()
        {
        }

        /// <summary>
        /// Doğrulama kurallarını çalıştırarak yeni bir kargo hareketi oluşturur.
        /// </summary>
        public KargoHareketi(
            int kargoId,
            KargoDurumu durum,
            string lokasyon,
            string aciklama,
            int? subeId = null,
            DateTime? islemTarihi = null)
        {
            KargoId = kargoId;
            Durum = durum;
            Lokasyon = lokasyon;
            Aciklama = aciklama;
            SubeId = subeId;
            IslemTarihi = islemTarihi ?? DateTime.Now;
        }

        public override string ToString() => $"{IslemTarihi:dd.MM.yyyy HH:mm} - {Lokasyon} ({Durum}): {Aciklama}";
    }
}
