using AkilliKargoTakip.Entities;

namespace AkilliKargoTakip.Services
{
    public interface ISubeServisi : IGenericServis<Sube>
    {
        List<Sube> AktifSubeleriGetir();
    }
}
