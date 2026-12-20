namespace AkilliKargoTakip.Entities
{
    /// <summary>
    /// Ücret ve tahmini teslimat süresi hesaplanabilen gönderiler için sözleşme arayüzü.
    /// </summary>
    public interface IUcretlendirilebilir
    {
        /// <summary>
        /// Gönderinin toplam taşıma ücretini (₺) hesaplar.
        /// </summary>
        decimal UcretHesapla();

        /// <summary>
        /// Gönderinin tahmini teslimat süresini gün cinsinden hesaplar.
        /// </summary>
        int TahminiTeslimatGunSayisi();
    }
}
