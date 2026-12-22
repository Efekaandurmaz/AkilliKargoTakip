using AkilliKargoTakip.Data;
using AkilliKargoTakip.Entities;
using Microsoft.EntityFrameworkCore;

namespace AkilliKargoTakip.Services
{
    public class KargoServisi : GenericServis<KargoBase>, IKargoServisi
    {
        public override List<KargoBase> TumunuGetir()
        {
            using KargoDbContext context = ContextOlustur();
            return context.Kargolar
                .Include(k => k.Gonderici)
                .Include(k => k.Alici)
                .Include(k => k.CikisSubesi)
                .Include(k => k.VarisSubesi)
                .Include(k => k.Kurye)
                .AsNoTracking()
                .OrderByDescending(k => k.OlusturmaTarihi)
                .ToList();
        }

        public KargoBase? DetayliGetir(int id)
        {
            using KargoDbContext context = ContextOlustur();
            return context.Kargolar
                .Include(k => k.Gonderici)
                .Include(k => k.Alici)
                .Include(k => k.CikisSubesi)
                .Include(k => k.VarisSubesi)
                .Include(k => k.Kurye)
                .Include(k => k.Hareketler.OrderByDescending(h => h.IslemTarihi))
                .AsNoTracking()
                .FirstOrDefault(k => k.Id == id);
        }

        public KargoBase? TakipNoIleGetir(string takipNo)
        {
            if (string.IsNullOrWhiteSpace(takipNo))
            {
                return null;
            }

            string temizKod = takipNo.Trim().ToUpperInvariant();
            using KargoDbContext context = ContextOlustur();
            return context.Kargolar
                .Include(k => k.Gonderici)
                .Include(k => k.Alici)
                .Include(k => k.CikisSubesi)
                .Include(k => k.VarisSubesi)
                .Include(k => k.Kurye)
                .Include(k => k.Hareketler.OrderByDescending(h => h.IslemTarihi))
                .AsNoTracking()
                .FirstOrDefault(k => k.TakipNo == temizKod);
        }

        public List<KargoListeItem> ListeGorunumuGetir(KargoDurumu? durumFiltresi = null, string? aramaMetni = null)
        {
            List<KargoBase> kargolar = TumunuGetir();

            if (durumFiltresi.HasValue)
            {
                kargolar = kargolar.Where(k => k.Durum == durumFiltresi.Value).ToList();
            }

            List<KargoListeItem> liste = kargolar.Select(k => new KargoListeItem
            {
                Id = k.Id,
                TakipNo = k.TakipNo,
                KargoTuru = k.KargoTuruAdi,
                GondericiAdi = k.Gonderici?.AdSoyad ?? "-",
                AliciAdi = k.Alici?.AdSoyad ?? "-",
                CikisSubesi = k.CikisSubesi?.SubeAdi ?? "-",
                VarisSubesi = k.VarisSubesi?.SubeAdi ?? "-",
                KuryeAdi = k.Kurye?.AdSoyad ?? "Atanmadı",
                AgirlikKg = k.AgirlikKg,
                Desi = k.Desi,
                MesafeKm = k.MesafeKm,
                Ucret = k.Ucret,
                Durum = k.Durum,
                OlusturmaTarihi = k.OlusturmaTarihi,
                TahminiTeslimTarihi = k.TahminiTeslimTarihi,
                TeslimTarihi = k.TeslimTarihi,
                Aciklama = k.Aciklama
            }).ToList();

            if (!string.IsNullOrWhiteSpace(aramaMetni))
            {
                string aranan = aramaMetni.Trim();
                liste = liste.Where(item =>
                        item.TakipNo.Contains(aranan, StringComparison.CurrentCultureIgnoreCase) ||
                        item.GondericiAdi.Contains(aranan, StringComparison.CurrentCultureIgnoreCase) ||
                        item.AliciAdi.Contains(aranan, StringComparison.CurrentCultureIgnoreCase) ||
                        item.CikisSubesi.Contains(aranan, StringComparison.CurrentCultureIgnoreCase) ||
                        item.VarisSubesi.Contains(aranan, StringComparison.CurrentCultureIgnoreCase) ||
                        item.KargoTuru.Contains(aranan, StringComparison.CurrentCultureIgnoreCase) ||
                        item.Aciklama.Contains(aranan, StringComparison.CurrentCultureIgnoreCase))
                    .ToList();
            }

            return liste;
        }

        public override void Ekle(KargoBase varlik)
        {
            KargoOlustur(varlik);
        }

        public KargoBase KargoOlustur(KargoBase kargo, string? ilkHareketAciklamasi = null)
        {
            ArgumentNullException.ThrowIfNull(kargo);

            using KargoDbContext context = ContextOlustur();
            Sube cikisSubesi = IliskileriDogrula(context, kargo);

            kargo.UcretVeTeslimatHesapla();

            try
            {
                context.Kargolar.Add(kargo);
                context.SaveChanges();

                string aciklama = string.IsNullOrWhiteSpace(ilkHareketAciklamasi)
                    ? "Gönderi kabul edildi ve kayıt oluşturuldu."
                    : ilkHareketAciklamasi.Trim();

                KargoHareketi ilkHareket = new KargoHareketi(
                    kargo.Id,
                    kargo.Durum,
                    cikisSubesi.SubeAdi,
                    aciklama,
                    cikisSubesi.Id);

                context.KargoHareketleri.Add(ilkHareket);
                context.SaveChanges();

                return kargo;
            }
            catch (DbUpdateException ex)
            {
                throw VeritabaniHatasiCevir(ex, "Kargo oluşturulurken bir veritabanı hatası oluştu.");
            }
        }

        public override void Guncelle(KargoBase varlik)
        {
            ArgumentNullException.ThrowIfNull(varlik);

            using KargoDbContext context = ContextOlustur();
            KargoBase? existing = context.Kargolar.Find(varlik.Id);
            if (existing == null)
            {
                throw new KeyNotFoundException($"ID değeri {varlik.Id} olan kargo bulunamadı.");
            }

            if (existing.GetType() != varlik.GetType())
            {
                throw new InvalidOperationException("Mevcut bir kargonun türü değiştirilemez.");
            }

            IliskileriDogrula(context, varlik);

            varlik.OlusturmaTarihi = existing.OlusturmaTarihi;
            varlik.UcretVeTeslimatHesapla();

            try
            {
                context.Entry(existing).CurrentValues.SetValues(varlik);
                context.Entry(existing).Property(k => k.TakipNo).IsModified = false;
                context.Entry(existing).Property(k => k.OlusturmaTarihi).IsModified = false;
                context.SaveChanges();
            }
            catch (DbUpdateException ex)
            {
                throw VeritabaniHatasiCevir(ex, "Kargo güncellenirken bir veritabanı hatası oluştu.");
            }
        }

        public void KargoDurumGuncelle(int kargoId, KargoDurumu yeniDurum, string lokasyon, string aciklama, int? subeId = null)
        {
            using KargoDbContext context = ContextOlustur();
            KargoBase? kargo = context.Kargolar.Find(kargoId);
            if (kargo == null)
            {
                throw new KeyNotFoundException($"ID değeri {kargoId} olan kargo bulunamadı.");
            }

            if (subeId.HasValue && !context.Subeler.Any(s => s.Id == subeId.Value))
            {
                throw new InvalidOperationException("Seçilen hareket şubesi bulunamadı.");
            }

            kargo.DurumGuncelle(yeniDurum);

            KargoHareketi hareket = new KargoHareketi(kargo.Id, yeniDurum, lokasyon, aciklama, subeId);
            context.KargoHareketleri.Add(hareket);

            try
            {
                context.SaveChanges();
            }
            catch (DbUpdateException ex)
            {
                throw VeritabaniHatasiCevir(ex, "Kargo durumu güncellenirken bir veritabanı hatası oluştu.");
            }
        }

        public void KuryeAta(int kargoId, int? kuryeId)
        {
            using KargoDbContext context = ContextOlustur();
            KargoBase? kargo = context.Kargolar.Find(kargoId);
            if (kargo == null)
            {
                throw new KeyNotFoundException($"ID değeri {kargoId} olan kargo bulunamadı.");
            }

            if (kuryeId.HasValue && context.Kuryeler.Find(kuryeId.Value) == null)
            {
                throw new InvalidOperationException("Seçilen kurye bulunamadı.");
            }

            try
            {
                kargo.KuryeId = kuryeId;
                context.SaveChanges();
            }
            catch (DbUpdateException ex)
            {
                throw VeritabaniHatasiCevir(ex, "Kargo kurye ataması yapılırken bir veritabanı hatası oluştu.");
            }
        }

        public List<KargoHareketi> HareketleriGetir(int kargoId)
        {
            using KargoDbContext context = ContextOlustur();
            return context.KargoHareketleri
                .Include(h => h.Sube)
                .AsNoTracking()
                .Where(h => h.KargoId == kargoId)
                .OrderByDescending(h => h.IslemTarihi)
                .ToList();
        }

        public Dictionary<KargoDurumu, int> DurumBazliDagilimGetir()
        {
            Dictionary<KargoDurumu, int> dagilim = new Dictionary<KargoDurumu, int>();
            foreach (KargoDurumu durum in Enum.GetValues<KargoDurumu>())
            {
                dagilim[durum] = 0;
            }

            using KargoDbContext context = ContextOlustur();
            var gruplar = context.Kargolar
                .AsNoTracking()
                .GroupBy(k => k.Durum)
                .Select(g => new { Durum = g.Key, Sayi = g.Count() })
                .ToList();

            foreach (var grup in gruplar)
            {
                dagilim[grup.Durum] = grup.Sayi;
            }

            return dagilim;
        }

        public Dictionary<string, decimal> TurBazliGelirGetir()
        {
            using KargoDbContext context = ContextOlustur();
            List<KargoBase> kargolar = context.Kargolar
                .AsNoTracking()
                .Where(k => k.Durum != KargoDurumu.IptalEdildi)
                .ToList();

            return kargolar
                .GroupBy(k => k.KargoTuruAdi)
                .ToDictionary(g => g.Key, g => g.Sum(k => k.Ucret));
        }

        public decimal ToplamGelirGetir()
        {
            using KargoDbContext context = ContextOlustur();
            return context.Kargolar
                .AsNoTracking()
                .Where(k => k.Durum != KargoDurumu.IptalEdildi)
                .Select(k => k.Ucret)
                .AsEnumerable()
                .Sum();
        }

        public List<KargoBase> GecikenKargolariGetir()
        {
            DateTime simdi = DateTime.Now;
            using KargoDbContext context = ContextOlustur();
            return context.Kargolar
                .Include(k => k.Gonderici)
                .Include(k => k.Alici)
                .Include(k => k.CikisSubesi)
                .Include(k => k.VarisSubesi)
                .Include(k => k.Kurye)
                .AsNoTracking()
                .Where(k => k.Durum == KargoDurumu.Gecikmede ||
                            (k.Durum != KargoDurumu.TeslimEdildi &&
                             k.Durum != KargoDurumu.IptalEdildi &&
                             k.TahminiTeslimTarihi < simdi))
                .OrderBy(k => k.TahminiTeslimTarihi)
                .ToList();
        }

        private static Sube IliskileriDogrula(KargoDbContext context, KargoBase kargo)
        {
            if (!context.Musteriler.Any(m => m.Id == kargo.GondericiId))
            {
                throw new InvalidOperationException("Seçilen gönderici müşteri bulunamadı.");
            }

            if (!context.Musteriler.Any(m => m.Id == kargo.AliciId))
            {
                throw new InvalidOperationException("Seçilen alıcı müşteri bulunamadı.");
            }

            Sube? cikisSubesi = context.Subeler.Find(kargo.CikisSubesiId);
            if (cikisSubesi == null)
            {
                throw new InvalidOperationException("Seçilen çıkış şubesi bulunamadı.");
            }

            if (!context.Subeler.Any(s => s.Id == kargo.VarisSubesiId))
            {
                throw new InvalidOperationException("Seçilen varış şubesi bulunamadı.");
            }

            if (kargo.KuryeId.HasValue && !context.Kuryeler.Any(k => k.Id == kargo.KuryeId.Value))
            {
                throw new InvalidOperationException("Seçilen kurye bulunamadı.");
            }

            return cikisSubesi;
        }
    }
}
