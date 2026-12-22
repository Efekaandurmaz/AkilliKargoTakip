using AkilliKargoTakip.Data;
using AkilliKargoTakip.Entities;
using Microsoft.EntityFrameworkCore;

namespace AkilliKargoTakip.Services
{
    public class KuryeServisi : GenericServis<Kurye>, IKuryeServisi
    {
        public override List<Kurye> TumunuGetir()
        {
            using KargoDbContext context = ContextOlustur();
            return context.Kuryeler
                .Include(k => k.Sube)
                .AsNoTracking()
                .OrderBy(k => k.AdSoyad)
                .ToList();
        }

        public List<Kurye> SubeyeGoreGetir(int subeId)
        {
            using KargoDbContext context = ContextOlustur();
            return context.Kuryeler
                .Include(k => k.Sube)
                .AsNoTracking()
                .Where(k => k.SubeId == subeId)
                .OrderBy(k => k.AdSoyad)
                .ToList();
        }

        public List<Kurye> MusaitKuryeleriGetir(int? subeId = null)
        {
            using KargoDbContext context = ContextOlustur();
            IQueryable<Kurye> sorgu = context.Kuryeler
                .Include(k => k.Sube)
                .AsNoTracking()
                .Where(k => k.Durum == KuryeDurumu.Musait);

            if (subeId.HasValue)
            {
                sorgu = sorgu.Where(k => k.SubeId == subeId.Value);
            }

            return sorgu.OrderBy(k => k.AdSoyad).ToList();
        }

        public override void Ekle(Kurye varlik)
        {
            ArgumentNullException.ThrowIfNull(varlik);

            using (KargoDbContext context = ContextOlustur())
            {
                if (!context.Subeler.Any(s => s.Id == varlik.SubeId))
                {
                    throw new InvalidOperationException("Seçilen şube bulunamadı.");
                }

                if (context.Kuryeler.Any(k => k.AracPlaka == varlik.AracPlaka))
                {
                    throw new InvalidOperationException("Bu araç plakası başka bir kuryede zaten kayıtlı.");
                }
            }

            base.Ekle(varlik);
        }

        public override void Guncelle(Kurye varlik)
        {
            ArgumentNullException.ThrowIfNull(varlik);

            using (KargoDbContext context = ContextOlustur())
            {
                if (!context.Subeler.Any(s => s.Id == varlik.SubeId))
                {
                    throw new InvalidOperationException("Seçilen şube bulunamadı.");
                }

                if (context.Kuryeler.Any(k => k.AracPlaka == varlik.AracPlaka && k.Id != varlik.Id))
                {
                    throw new InvalidOperationException("Bu araç plakası başka bir kuryede kullanılıyor.");
                }
            }

            base.Guncelle(varlik);
        }

        public void DurumGuncelle(int kuryeId, KuryeDurumu yeniDurum)
        {
            using KargoDbContext context = ContextOlustur();
            Kurye? kurye = context.Kuryeler.Find(kuryeId);
            if (kurye == null)
            {
                throw new KeyNotFoundException($"ID değeri {kuryeId} olan kurye bulunamadı.");
            }

            try
            {
                kurye.Durum = yeniDurum;
                context.SaveChanges();
            }
            catch (DbUpdateException ex)
            {
                throw VeritabaniHatasiCevir(ex, "Kurye durumu güncellenirken bir veritabanı hatası oluştu.");
            }
        }
    }
}
