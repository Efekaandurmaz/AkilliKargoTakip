using System.ComponentModel;

namespace AkilliKargoTakip.Entities
{
    /// <summary>
    /// Şubeye bağlı olarak dağıtım yapan kurye personelini temsil eder.
    /// </summary>
    public class Kurye : BaseEntity
    {
        private string _adSoyad = "Tanımsız Kurye";
        private string _telefon = "05000000000";
        private string _aracPlaka = "34AAA00";
        private string _aracTipi = "Panelvan";

        /// <summary>
        /// Kuryenin adı ve soyadı.
        /// </summary>
        [DisplayName("Kurye Ad Soyad")]
        public string AdSoyad
        {
            get => _adSoyad;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Kurye ad soyad bilgisi boş bırakılamaz.", nameof(AdSoyad));
                }

                _adSoyad = value.Trim();
            }
        }

        /// <summary>
        /// Kuryenin iletişim telefon numarası (en az 10 rakam içermelidir).
        /// </summary>
        [DisplayName("Telefon")]
        public string Telefon
        {
            get => _telefon;
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Count(char.IsDigit) < 10)
                {
                    throw new ArgumentException("Telefon numarası en az 10 rakam içermelidir.", nameof(Telefon));
                }

                _telefon = value.Trim();
            }
        }

        /// <summary>
        /// Kuryenin kullandığı aracın plakası (otomatik büyük harfe çevrilir).
        /// </summary>
        [DisplayName("Araç Plakası")]
        public string AracPlaka
        {
            get => _aracPlaka;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Araç plakası boş bırakılamaz.", nameof(AracPlaka));
                }

                _aracPlaka = value.Trim().ToUpperInvariant();
            }
        }

        /// <summary>
        /// Kuryenin kullandığı araç tipi (Panelvan, Motosiklet vb.).
        /// </summary>
        [DisplayName("Araç Tipi")]
        public string AracTipi
        {
            get => _aracTipi;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Araç tipi boş bırakılamaz.", nameof(AracTipi));
                }

                _aracTipi = value.Trim();
            }
        }

        /// <summary>
        /// Kuryenin güncel müsaitlik/görev durumu.
        /// </summary>
        [DisplayName("Durum")]
        public KuryeDurumu Durum { get; set; } = KuryeDurumu.Musait;

        /// <summary>
        /// Kuryenin bağlı olduğu şubenin kimlik numarası.
        /// </summary>
        [Browsable(false)]
        public int SubeId { get; set; }

        /// <summary>
        /// Kuryenin bağlı olduğu şube navigasyon özelliği.
        /// </summary>
        [Browsable(false)]
        public Sube? Sube { get; set; }

        /// <summary>
        /// Kuryeye atanmış kargolar.
        /// </summary>
        [Browsable(false)]
        public ICollection<KargoBase> AtananKargolar { get; set; } = new List<KargoBase>();

        /// <summary>
        /// Entity Framework Core ve WinForms bağlama işlemleri için parametresiz kurucu.
        /// </summary>
        public Kurye()
        {
        }

        /// <summary>
        /// Doğrulama kurallarını çalıştırarak yeni bir kurye nesnesi oluşturur.
        /// </summary>
        public Kurye(
            string adSoyad,
            string telefon,
            string aracPlaka,
            int subeId,
            string aracTipi = "Panelvan",
            KuryeDurumu durum = KuryeDurumu.Musait)
        {
            AdSoyad = adSoyad;
            Telefon = telefon;
            AracPlaka = aracPlaka;
            SubeId = subeId;
            AracTipi = aracTipi;
            Durum = durum;
        }

        public override string ToString() => $"{AdSoyad} ({AracPlaka})";
    }
}
