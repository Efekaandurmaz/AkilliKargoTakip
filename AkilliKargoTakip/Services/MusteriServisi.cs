using AkilliKargoTakip.Data;
using AkilliKargoTakip.Entities;
using Microsoft.EntityFrameworkCore;

namespace AkilliKargoTakip.Services
{
    public class MusteriServisi : GenericServis<Musteri>, IMusteriServisi
    {
        public override List<Musteri> TumunuGetir()
        {
            using KargoDbContext context = ContextOlustur();
            return context.Musteriler
                .AsNoTracking()
                .OrderBy(m => m.AdSoyad)
                .ToList();
        }

        public List<Musteri> Ara(string aramaMetni)
        {
            if (string.IsNullOrWhiteSpace(aramaMetni))
            {
                return TumunuGetir();
            }

            string aranan = aramaMetni.Trim();
            List<Musteri> tumu = TumunuGetir();

            return tumu.Where(m =>
                    m.AdSoyad.Contains(aranan, StringComparison.CurrentCultureIgnoreCase) ||
                    m.Telefon.Contains(aranan, StringComparison.CurrentCultureIgnoreCase) ||
                    m.Sehir.Contains(aranan, StringComparison.CurrentCultureIgnoreCase) ||
                    (m.Eposta != null && m.Eposta.Contains(aranan, StringComparison.CurrentCultureIgnoreCase)) ||
                    (m.VergiNo != null && m.VergiNo.Contains(aranan, StringComparison.CurrentCultureIgnoreCase)))
                .ToList();
        }

        public override void Sil(int id)
        {
            using KargoDbContext context = ContextOlustur();
            Musteri? musteri = context.Musteriler.Find(id);
            if (musteri == null)
            {
                throw new KeyNotFoundException($"ID değeri {id} olan müşteri bulunamadı.");
            }

            bool kargoVar = context.Kargolar.Any(k => k.GondericiId == id || k.AliciId == id);
            if (kargoVar)
            {
                throw new InvalidOperationException("Bu müşteriye ait kargo kayıtları bulunduğu için silinemez.");
            }

            try
            {
                context.Musteriler.Remove(musteri);
                context.SaveChanges();
            }
            catch (DbUpdateException ex)
            {
                throw VeritabaniHatasiCevir(ex, "Müşteri silinirken bir veritabanı hatası oluştu.");
            }
        }
    }
}
