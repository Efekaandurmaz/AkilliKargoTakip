using AkilliKargoTakip.Data;
using AkilliKargoTakip.Entities;
using Microsoft.EntityFrameworkCore;

namespace AkilliKargoTakip.Services
{
    public abstract class GenericServis<T> : IGenericServis<T> where T : BaseEntity
    {
        protected KargoDbContext ContextOlustur()
        {
            return new KargoDbContext();
        }

        public virtual List<T> TumunuGetir()
        {
            using KargoDbContext context = ContextOlustur();
            return context.Set<T>().AsNoTracking().ToList();
        }

        public virtual T? IdIleGetir(int id)
        {
            using KargoDbContext context = ContextOlustur();
            return context.Set<T>().Find(id);
        }

        public virtual void Ekle(T varlik)
        {
            ArgumentNullException.ThrowIfNull(varlik);

            using KargoDbContext context = ContextOlustur();
            try
            {
                context.Set<T>().Add(varlik);
                context.SaveChanges();
            }
            catch (DbUpdateException ex)
            {
                throw VeritabaniHatasiCevir(ex, "Kayıt eklenirken bir veritabanı hatası oluştu.");
            }
        }

        public virtual void Guncelle(T varlik)
        {
            ArgumentNullException.ThrowIfNull(varlik);

            using KargoDbContext context = ContextOlustur();
            T? mevcut = context.Set<T>().Find(varlik.Id);
            if (mevcut == null)
            {
                throw new KeyNotFoundException($"ID değeri {varlik.Id} olan kayıt bulunamadı.");
            }

            try
            {
                context.Entry(mevcut).CurrentValues.SetValues(varlik);
                context.Entry(mevcut).Property(e => e.OlusturmaTarihi).IsModified = false;
                context.SaveChanges();
            }
            catch (DbUpdateException ex)
            {
                throw VeritabaniHatasiCevir(ex, "Kayıt güncellenirken bir veritabanı hatası oluştu.");
            }
        }

        public virtual void Sil(int id)
        {
            using KargoDbContext context = ContextOlustur();
            T? mevcut = context.Set<T>().Find(id);
            if (mevcut == null)
            {
                throw new KeyNotFoundException($"ID değeri {id} olan kayıt bulunamadı.");
            }

            try
            {
                context.Set<T>().Remove(mevcut);
                context.SaveChanges();
            }
            catch (DbUpdateException ex)
            {
                throw VeritabaniHatasiCevir(ex, "Kayıt silinirken bir veritabanı hatası oluştu.");
            }
        }

        protected static InvalidOperationException VeritabaniHatasiCevir(DbUpdateException ex, string varsayilanMesaj)
        {
            string mesaj = ex.InnerException?.Message ?? ex.Message;

            if (mesaj.Contains("UNIQUE", StringComparison.OrdinalIgnoreCase))
            {
                return new InvalidOperationException("Aynı benzersiz değere sahip bir kayıt zaten mevcut.", ex);
            }

            if (mesaj.Contains("FOREIGN KEY", StringComparison.OrdinalIgnoreCase))
            {
                return new InvalidOperationException("Bu kayıt başka kayıtlarla ilişkili olduğu için işlem tamamlanamadı.", ex);
            }

            return new InvalidOperationException(varsayilanMesaj, ex);
        }
    }
}
