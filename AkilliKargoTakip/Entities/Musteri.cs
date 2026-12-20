using System.ComponentModel;

namespace AkilliKargoTakip.Entities
{
    /// <summary>
    /// Sistemde gönderici veya alıcı olarak yer alan bireysel/kurumsal müşteriyi temsil eder.
    /// </summary>
    public class Musteri : BaseEntity
    {
        private string _adSoyad = "Tanımsız Müşteri";
        private string _telefon = "05000000000";
        private string? _eposta;
        private string _sehir = "Belirtilmedi";
        private string _adres = "Belirtilmedi";
        private string? _vergiNo;

        /// <summary>
        /// Müşterinin adı soyadı veya firma unvanı.
        /// </summary>
        [DisplayName("Ad Soyad")]
        public string AdSoyad
        {
            get => _adSoyad;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Müşteri ad soyad bilgisi boş bırakılamaz.", nameof(AdSoyad));
                }

                _adSoyad = value.Trim();
            }
        }

        /// <summary>
        /// Müşterinin iletişim telefon numarası (en az 10 rakam içermelidir).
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
        /// Müşterinin isteğe bağlı e-posta adresi.
        /// </summary>
        [DisplayName("E-Posta")]
        public string? Eposta
        {
            get => _eposta;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    _eposta = null;
                    return;
                }

                string temiz = value.Trim();
                if (!temiz.Contains('@') || !temiz.Contains('.'))
                {
                    throw new ArgumentException("Geçerli bir e-posta adresi giriniz.", nameof(Eposta));
                }

                _eposta = temiz;
            }
        }

        /// <summary>
        /// Müşterinin bulunduğu şehir.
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
        /// Müşterinin açık teslimat/fatura adresi.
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
        /// Müşterinin kurumsal firma olup olmadığını belirtir.
        /// </summary>
        [DisplayName("Kurumsal mı?")]
        public bool KurumsalMi { get; set; }

        /// <summary>
        /// Kurumsal müşteriler için 10 veya 11 haneli vergi/TC kimlik numarası.
        /// </summary>
        [DisplayName("Vergi No")]
        public string? VergiNo
        {
            get => _vergiNo;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    _vergiNo = null;
                    return;
                }

                string temiz = value.Trim();
                if (temiz.Length != 10 && temiz.Length != 11)
                {
                    throw new ArgumentException("Vergi numarası 10 veya 11 karakter olmalıdır.", nameof(VergiNo));
                }

                _vergiNo = temiz;
            }
        }

        /// <summary>
        /// Müşterinin gönderici olduğu kargolar.
        /// </summary>
        [Browsable(false)]
        public ICollection<KargoBase> GonderilenKargolar { get; set; } = new List<KargoBase>();

        /// <summary>
        /// Müşterinin alıcı olduğu kargolar.
        /// </summary>
        [Browsable(false)]
        public ICollection<KargoBase> AlinanKargolar { get; set; } = new List<KargoBase>();

        /// <summary>
        /// Entity Framework Core ve WinForms bağlama işlemleri için parametresiz kurucu.
        /// </summary>
        public Musteri()
        {
        }

        /// <summary>
        /// Doğrulama kurallarını çalıştırarak yeni bir müşteri nesnesi oluşturur.
        /// </summary>
        public Musteri(
            string adSoyad,
            string telefon,
            string sehir,
            string adres,
            string? eposta = null,
            bool kurumsalMi = false,
            string? vergiNo = null)
        {
            AdSoyad = adSoyad;
            Telefon = telefon;
            Sehir = sehir;
            Adres = adres;
            Eposta = eposta;
            KurumsalMi = kurumsalMi;
            VergiNo = vergiNo;
        }

        public override string ToString() => $"{AdSoyad} ({Sehir})";
    }
}
