using AkilliKargoTakip.Data;
using AkilliKargoTakip.Entities;
using Microsoft.EntityFrameworkCore;

namespace AkilliKargoTakip.Services
{
    public class SubeServisi : GenericServis<Sube>, ISubeServisi
    {
        public override List<Sube> TumunuGetir()
        {
            using KargoDbContext context = ContextOlustur();
            return context.Subeler
                .AsNoTracking()
                .OrderBy(s => s.Sehir)
                .ThenBy(s => s.SubeAdi)
                .ToList();
        }

        public List<Sube> AktifSubeleriGetir()
        {
            using KargoDbContext context = ContextOlustur();
            return context.Subeler
                .AsNoTracking()
                .Where(s => s.AktifMi)
                .OrderBy(s => s.Sehir)
                .ThenBy(s => s.SubeAdi)
                .ToList();
        }

        public override void Ekle(Sube varlik)
        {
            ArgumentNullException.ThrowIfNull(varlik);

            using (KargoDbContext context = ContextOlustur())
            {
                bool kodVar = context.Subeler.Any(s => s.SubeKodu == varlik.SubeKodu);
                if (kodVar)
                {
                    throw new InvalidOperationException("Bu şube kodu zaten kayıtlı.");
                }
            }

            base.Ekle(varlik);
        }

        public override void Guncelle(Sube varlik)
        {
            ArgumentNullException.ThrowIfNull(varlik);

            using (KargoDbContext context = ContextOlustur())
            {
                bool kodBaskaSubedeVar = context.Subeler.Any(s => s.SubeKodu == varlik.SubeKodu && s.Id != varlik.Id);
                if (kodBaskaSubedeVar)
                {
                    throw new InvalidOperationException("Bu şube kodu başka bir şubede kullanılıyor.");
                }
            }

            base.Guncelle(varlik);
        }

        public override void Sil(int id)
        {
            using KargoDbContext context = ContextOlustur();
            Sube? sube = context.Subeler.Find(id);
            if (sube == null)
            {
                throw new KeyNotFoundException($"ID değeri {id} olan şube bulunamadı.");
            }

            bool kuryeVar = context.Kuryeler.Any(k => k.SubeId == id);
            bool kargoVar = context.Kargolar.Any(k => k.CikisSubesiId == id || k.VarisSubesiId == id);
            if (kuryeVar || kargoVar)
            {
                throw new InvalidOperationException("Bu şubeye bağlı kurye veya kargo kayıtları bulunduğu için silinemez.");
            }

            try
            {
                context.Subeler.Remove(sube);
                context.SaveChanges();
            }
            catch (DbUpdateException ex)
            {
                throw VeritabaniHatasiCevir(ex, "Şube silinirken bir veritabanı hatası oluştu.");
            }
        }
    }
}
