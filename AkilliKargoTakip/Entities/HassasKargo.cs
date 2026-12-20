using System.ComponentModel;

namespace AkilliKargoTakip.Entities
{
    /// <summary>
    /// Özel ambalaj ve sigorta gerektiren kırılabilir/değerli kargo gönderisini temsil eder.
    /// </summary>
    public class HassasKargo : KargoBase
    {
        private decimal _sigortaBedeli;
        private string _kirilganlikNotu = "Kırılabilir ürün - Dikkatli taşıyınız";

        /// <summary>
        /// Kargonun güvence altına alınan beyan/sigorta bedeli (₺). Negatif olamaz.
        /// </summary>
        [DisplayName("Sigorta Bedeli (₺)")]
        public decimal SigortaBedeli
        {
            get => _sigortaBedeli;
            set
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException(
                        nameof(SigortaBedeli),
                        "Sigorta bedeli negatif olamaz.");
                }

                _sigortaBedeli = value;
            }
        }

        /// <summary>
        /// Koruyucu/özel ambalajlama hizmetinin gerekli olup olmadığını belirtir.
        /// </summary>
        [DisplayName("Özel Ambalaj")]
        public bool OzelAmbalajGerekliMi { get; set; } = true;

        /// <summary>
        /// Kurye ve aktarma personeline gösterilecek taşıma uyarı notu (en fazla 250 karakter).
        /// </summary>
        [DisplayName("Kırılganlık Notu")]
        public string KirilganlikNotu
        {
            get => _kirilganlikNotu;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Kırılganlık notu boş bırakılamaz.", nameof(KirilganlikNotu));
                }

                string temiz = value.Trim();
                if (temiz.Length > 250)
                {
                    throw new ArgumentException("Kırılganlık notu en fazla 250 karakter olabilir.", nameof(KirilganlikNotu));
                }

                _kirilganlikNotu = temiz;
            }
        }

        /// <inheritdoc />
        [DisplayName("Kargo Türü")]
        public override string KargoTuruAdi => "Hassas Kargo";

        /// <summary>
        /// Entity Framework Core için parametresiz kurucu.
        /// </summary>
        public HassasKargo()
        {
        }

        /// <summary>
        /// Yeni bir hassas kargo oluşturur ve ücret/teslim tarihini hesaplar.
        /// </summary>
        public HassasKargo(
            int gondericiId,
            int aliciId,
            int cikisSubesiId,
            int varisSubesiId,
            double agirlikKg,
            double desi,
            double mesafeKm,
            decimal sigortaBedeli,
            bool ozelAmbalajGerekliMi = true,
            string kirilganlikNotu = "Kırılabilir ürün - Dikkatli taşıyınız",
            string aciklama = "")
            : base(gondericiId, aliciId, cikisSubesiId, varisSubesiId, agirlikKg, desi, mesafeKm, aciklama)
        {
            SigortaBedeli = sigortaBedeli;
            OzelAmbalajGerekliMi = ozelAmbalajGerekliMi;
            KirilganlikNotu = kirilganlikNotu;
            UcretVeTeslimatHesapla();
        }

        /// <inheritdoc />
        public override decimal UcretHesapla()
        {
            decimal bazUcret = 75m;
            decimal birimUcret = (decimal)FaturalandirilacakBirim * 16m;
            decimal mesafeUcreti = (decimal)MesafeKm * 0.20m;
            decimal ambalajUcreti = OzelAmbalajGerekliMi ? 40m : 0m;
            decimal sigortaPrimi = SigortaBedeli * 0.02m;

            return bazUcret + birimUcret + mesafeUcreti + ambalajUcreti + sigortaPrimi;
        }

        /// <inheritdoc />
        public override int TahminiTeslimatGunSayisi()
        {
            return MesafeKm <= 400 ? 3 : 4;
        }

        /// <inheritdoc />
        public override string OzetBilgiGetir()
        {
            string ambalajMetni = OzelAmbalajGerekliMi ? "Var (+40 ₺)" : "Yok";
            return $"{base.OzetBilgiGetir()} | Sigorta: {SigortaBedeli:C2} | " +
                   $"Özel Ambalaj: {ambalajMetni} | Not: {KirilganlikNotu}";
        }
    }
}
