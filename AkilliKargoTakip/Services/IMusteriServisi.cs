using AkilliKargoTakip.Entities;

namespace AkilliKargoTakip.Services
{
    public interface IMusteriServisi : IGenericServis<Musteri>
    {
        List<Musteri> Ara(string aramaMetni);
    }
}
