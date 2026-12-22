using AkilliKargoTakip.Entities;

namespace AkilliKargoTakip.Services
{
    public interface IGenericServis<T> where T : BaseEntity
    {
        List<T> TumunuGetir();
        T? IdIleGetir(int id);
        void Ekle(T varlik);
        void Guncelle(T varlik);
        void Sil(int id);
    }
}
