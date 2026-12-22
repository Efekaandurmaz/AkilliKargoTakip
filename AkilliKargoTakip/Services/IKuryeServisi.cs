using AkilliKargoTakip.Entities;

namespace AkilliKargoTakip.Services
{
    public interface IKuryeServisi : IGenericServis<Kurye>
    {
        List<Kurye> SubeyeGoreGetir(int subeId);
        List<Kurye> MusaitKuryeleriGetir(int? subeId = null);
        void DurumGuncelle(int kuryeId, KuryeDurumu yeniDurum);
    }
}
