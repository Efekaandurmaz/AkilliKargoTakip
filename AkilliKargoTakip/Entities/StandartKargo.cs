using System.ComponentModel;

namespace AkilliKargoTakip.Entities
{
    /// <summary>
    /// Ekonomik ve standart teslimat süresine sahip kargo gönderisini temsil eder.
    /// </summary>
    public class StandartKargo : KargoBase
    {
        /// <summary>
        /// Ödemenin teslimat sırasında alıcıdan tahsil edilip edilmeyeceğini belirtir.
        /// </summary>
        [DisplayName("Kapıda Ödeme")]
        public bool KapidaOdemeMi { get; set; }

        /// <inheritdoc />
        [DisplayName("Kargo Türü")]
        public override string KargoTuruAdi => "Standart Kargo";

        /// <summary>
        /// Entity Framework Core için parametresiz kurucu.
        /// </summary>
        public StandartKargo()
        {
        }

        /// <summary>
        /// Yeni bir standart kargo oluşturur ve ücret/teslim tarihini hesaplar.
        /// </summary>
        public StandartKargo(
            int gondericiId,
            int aliciId,
            int cikisSubesiId,
            int varisSubesiId,
            double agirlikKg,
            double desi,
            double mesafeKm,
            bool kapidaOdemeMi = false,
            string aciklama = "")
            : base(gondericiId, aliciId, cikisSubesiId, varisSubesiId, agirlikKg, desi, mesafeKm, aciklama)
        {
            KapidaOdemeMi = kapidaOdemeMi;
            UcretVeTeslimatHesapla();
        }

        /// <inheritdoc />
        public override decimal UcretHesapla()
        {
            decimal bazUcret = 45m;
            decimal birimUcret = (decimal)FaturalandirilacakBirim * 12m;
            decimal mesafeUcreti = (decimal)MesafeKm * 0.15m;
            decimal kapidaOdemeUcreti = KapidaOdemeMi ? 25m : 0m;

            return bazUcret + birimUcret + mesafeUcreti + kapidaOdemeUcreti;
        }

        /// <inheritdoc />
        public override int TahminiTeslimatGunSayisi()
        {
            return base.TahminiTeslimatGunSayisi();
        }

        /// <inheritdoc />
        public override string OzetBilgiGetir()
        {
            string kapidaOdemeMetni = KapidaOdemeMi ? "Evet (+25 ₺)" : "Hayır";
            return $"{base.OzetBilgiGetir()} | Kapıda Ödeme: {kapidaOdemeMetni}";
        }
    }
}
