using AkilliKargoTakip.Entities;
using Microsoft.EntityFrameworkCore;

namespace AkilliKargoTakip.Data
{
    public class KargoDbContext : DbContext
    {
        public DbSet<Musteri> Musteriler => Set<Musteri>();
        public DbSet<Sube> Subeler => Set<Sube>();
        public DbSet<Kurye> Kuryeler => Set<Kurye>();
        public DbSet<KargoBase> Kargolar => Set<KargoBase>();
        public DbSet<KargoHareketi> KargoHareketleri => Set<KargoHareketi>();

        public KargoDbContext()
        {
        }

        public KargoDbContext(DbContextOptions<KargoDbContext> options)
            : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlite(AppConfig.GetConnectionString());
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Musteri>(entity =>
            {
                entity.ToTable("Musteriler");
                entity.HasKey(m => m.Id);
                entity.Property(m => m.AdSoyad).IsRequired().HasMaxLength(120);
                entity.Property(m => m.Telefon).IsRequired().HasMaxLength(25);
                entity.Property(m => m.Eposta).HasMaxLength(120);
                entity.Property(m => m.Sehir).IsRequired().HasMaxLength(60);
                entity.Property(m => m.Adres).IsRequired().HasMaxLength(300);
                entity.Property(m => m.VergiNo).HasMaxLength(11);
            });

            modelBuilder.Entity<Sube>(entity =>
            {
                entity.ToTable("Subeler");
                entity.HasKey(s => s.Id);
                entity.HasIndex(s => s.SubeKodu).IsUnique();
                entity.Property(s => s.SubeKodu).IsRequired().HasMaxLength(20);
                entity.Property(s => s.SubeAdi).IsRequired().HasMaxLength(100);
                entity.Property(s => s.Sehir).IsRequired().HasMaxLength(60);
                entity.Property(s => s.Ilce).IsRequired().HasMaxLength(60);
                entity.Property(s => s.Adres).IsRequired().HasMaxLength(300);
                entity.Property(s => s.Telefon).IsRequired().HasMaxLength(25);
            });

            modelBuilder.Entity<Kurye>(entity =>
            {
                entity.ToTable("Kuryeler");
                entity.HasKey(k => k.Id);
                entity.HasIndex(k => k.AracPlaka).IsUnique();
                entity.Property(k => k.AdSoyad).IsRequired().HasMaxLength(120);
                entity.Property(k => k.Telefon).IsRequired().HasMaxLength(25);
                entity.Property(k => k.AracPlaka).IsRequired().HasMaxLength(20);
                entity.Property(k => k.AracTipi).IsRequired().HasMaxLength(50);

                entity.HasOne(k => k.Sube)
                    .WithMany(s => s.Kuryeler)
                    .HasForeignKey(k => k.SubeId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<KargoBase>(entity =>
            {
                entity.ToTable("Kargolar");
                entity.HasKey(k => k.Id);
                entity.HasDiscriminator<string>("KargoTipi")
                    .HasValue<StandartKargo>("Standart")
                    .HasValue<HizliKargo>("Hizli")
                    .HasValue<HassasKargo>("Hassas");

                entity.HasIndex(k => k.TakipNo).IsUnique();
                entity.Property(k => k.TakipNo).IsRequired().HasMaxLength(32);
                entity.Property(k => k.Aciklama).HasMaxLength(500);
                entity.Property(k => k.Ucret).HasPrecision(18, 2);
                entity.Ignore(k => k.KargoTuruAdi);

                entity.HasOne(k => k.Gonderici)
                    .WithMany(m => m.GonderilenKargolar)
                    .HasForeignKey(k => k.GondericiId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(k => k.Alici)
                    .WithMany(m => m.AlinanKargolar)
                    .HasForeignKey(k => k.AliciId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(k => k.CikisSubesi)
                    .WithMany(s => s.CikisKargolari)
                    .HasForeignKey(k => k.CikisSubesiId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(k => k.VarisSubesi)
                    .WithMany(s => s.VarisKargolari)
                    .HasForeignKey(k => k.VarisSubesiId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(k => k.Kurye)
                    .WithMany(c => c.AtananKargolar)
                    .HasForeignKey(k => k.KuryeId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<HassasKargo>(entity =>
            {
                entity.Property(k => k.SigortaBedeli).HasPrecision(18, 2);
                entity.Property(k => k.KirilganlikNotu).HasMaxLength(250);
            });

            modelBuilder.Entity<KargoHareketi>(entity =>
            {
                entity.ToTable("KargoHareketleri");
                entity.HasKey(h => h.Id);
                entity.Property(h => h.Lokasyon).IsRequired().HasMaxLength(150);
                entity.Property(h => h.Aciklama).IsRequired().HasMaxLength(300);

                entity.HasOne(h => h.Kargo)
                    .WithMany(k => k.Hareketler)
                    .HasForeignKey(h => h.KargoId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(h => h.Sube)
                    .WithMany()
                    .HasForeignKey(h => h.SubeId)
                    .OnDelete(DeleteBehavior.SetNull);
            });
        }

        public override int SaveChanges()
        {
            TarihleriGuncelle();
            return base.SaveChanges();
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            TarihleriGuncelle();
            return base.SaveChangesAsync(cancellationToken);
        }

        private void TarihleriGuncelle()
        {
            foreach (var entry in ChangeTracker.Entries<BaseEntity>())
            {
                if (entry.State == EntityState.Added && entry.Entity.OlusturmaTarihi == default)
                {
                    entry.Entity.OlusturmaTarihi = DateTime.Now;
                }
                else if (entry.State == EntityState.Modified)
                {
                    entry.Entity.GuncellemeTarihi = DateTime.Now;
                }
            }
        }
    }
}
