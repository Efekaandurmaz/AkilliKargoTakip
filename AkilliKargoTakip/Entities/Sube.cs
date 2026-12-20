using System.ComponentModel;

namespace AkilliKargoTakip.Entities
{
    /// <summary>
    /// Kargo kabul, aktarma ve teslimat işlemlerinin yürütüldüğü şubeyi temsil eder.
    /// </summary>
    public class Sube : BaseEntity
    {
        private string _subeKodu = "SB000";
        private string _subeAdi = "Merkez Şube";
        private string _sehir = "Belirtilmedi";
        private string _ilce = "Belirtilmedi";
        private string _adres = "Belirtilmedi";
        private string _telefon = "02120000000";

        /// <summary>
        /// Şubeye ait benzersiz kısa kod (otomatik büyük harfe çevrilir).
        /// </summary>
        [DisplayName("Şube Kodu")]
        public string SubeKodu
        {
            get => _subeKodu;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Şube kodu boş bırakılamaz.", nameof(SubeKodu));
                }

                _subeKodu = value.Trim().ToUpperInvariant();
            }
        }

        /// <summary>
        /// Şubenin görünen adı.
        /// </summary>
        [DisplayName("Şube Adı")]
        public string SubeAdi
        {
            get => _subeAdi;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Şube adı boş bırakılamaz.", nameof(SubeAdi));
                }

                _subeAdi = value.Trim();
            }
        }

        /// <summary>
        /// Şubenin bulunduğu şehir.
        /// </summary>
        [DisplayName("Şehir")]
        public string Sehir
        {
            get => _sehir;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Şehir bilgisi boş bırakılamaz.", nameof(Sehir));
                }

                _sehir = value.Trim();
            }
        }

        /// <summary>
        /// Şubenin bulunduğu ilçe.
        /// </summary>
        [DisplayName("İlçe")]
        public string Ilce
        {
            get => _ilce;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("İlçe bilgisi boş bırakılamaz.", nameof(Ilce));
                }

                _ilce = value.Trim();
            }
        }

        /// <summary>
        /// Şubenin açık adresi.
        /// </summary>
        [DisplayName("Adres")]
        public string Adres
        {
            get => _adres;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Adres bilgisi boş bırakılamaz.", nameof(Adres));
                }

                _adres = value.Trim();
            }
        }

        /// <summary>
        /// Şubenin iletişim telefon numarası (en az 10 rakam içermelidir).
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
        /// Şubenin aktif hizmet verip vermediğini belirtir.
        /// </summary>
        [DisplayName("Aktif")]
        public bool AktifMi { get; set; } = true;

        /// <summary>
        /// Şubeye bağlı çalışan kuryeler.
        /// </summary>
        [Browsable(false)]
        public ICollection<Kurye> Kuryeler { get; set; } = new List<Kurye>();

        /// <summary>
        /// Bu şubeden çıkış yapan kargolar.
        /// </summary>
        [Browsable(false)]
        public ICollection<KargoBase> CikisKargolari { get; set; } = new List<KargoBase>();

        /// <summary>
        /// Bu şubeye varan kargolar.
        /// </summary>
        [Browsable(false)]
        public ICollection<KargoBase> VarisKargolari { get; set; } = new List<KargoBase>();

        /// <summary>
        /// Entity Framework Core ve WinForms bağlama işlemleri için parametresiz kurucu.
        /// </summary>
        public Sube()
        {
        }

        /// <summary>
        /// Doğrulama kurallarını çalıştırarak yeni bir şube nesnesi oluşturur.
        /// </summary>
        public Sube(
            string subeKodu,
            string subeAdi,
            string sehir,
            string ilce,
            string adres,
            string telefon,
            bool aktifMi = true)
        {
            SubeKodu = subeKodu;
            SubeAdi = subeAdi;
            Sehir = sehir;
            Ilce = ilce;
            Adres = adres;
            Telefon = telefon;
            AktifMi = aktifMi;
        }

        public override string ToString() => $"{SubeKodu} - {SubeAdi} ({Sehir})";
    }
}
