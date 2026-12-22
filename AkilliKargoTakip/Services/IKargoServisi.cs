using AkilliKargoTakip.Entities;

namespace AkilliKargoTakip.Services
{
    public interface IKargoServisi : IGenericServis<KargoBase>
    {
        List<KargoListeItem> ListeGorunumuGetir(KargoDurumu? durumFiltresi = null, string? aramaMetni = null);
        KargoBase? TakipNoIleGetir(string takipNo);
        KargoBase? DetayliGetir(int id);
        KargoBase KargoOlustur(KargoBase kargo, string? ilkHareketAciklamasi = null);
        void KargoDurumGuncelle(int kargoId, KargoDurumu yeniDurum, string lokasyon, string aciklama, int? subeId = null);
        void KuryeAta(int kargoId, int? kuryeId);
        List<KargoHareketi> HareketleriGetir(int kargoId);
        Dictionary<KargoDurumu, int> DurumBazliDagilimGetir();
        Dictionary<string, decimal> TurBazliGelirGetir();
        decimal ToplamGelirGetir();
        List<KargoBase> GecikenKargolariGetir();
    }
}
