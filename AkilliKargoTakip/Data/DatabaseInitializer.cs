using AkilliKargoTakip.Entities;

namespace AkilliKargoTakip.Data
{
    public static class DatabaseInitializer
    {
        public static void Initialize()
        {
            using KargoDbContext context = new KargoDbContext();
            context.Database.EnsureCreated();

            if (context.Subeler.Any())
            {
                return;
            }

            Sube elazigSube = new Sube(
                "ELZ-01",
                "Elazığ Merkez Şube",
                "Elazığ",
                "Merkez",
                "Gazi Cad. No:42",
                "04242334455");

            Sube istanbulSube = new Sube(
                "IST-01",
                "İstanbul Kadıköy Şube",
                "İstanbul",
                "Kadıköy",
                "Moda Cad. No:18",
                "02163445566");

            Sube ankaraSube = new Sube(
                "ANK-01",
                "Ankara Çankaya Şube",
                "Ankara",
                "Çankaya",
                "Tunalı Hilmi Cad. No:77",
                "03124556677");

            context.Subeler.AddRange(elazigSube, istanbulSube, ankaraSube);
            context.SaveChanges();

            Musteri musteri1 = new Musteri(
                "Ahmet Yılmaz",
                "05321112233",
                "Elazığ",
                "Üniversite Mah. Zübeyde Hanım Cad. No:12",
                "ahmet.yilmaz@example.com");

            Musteri musteri2 = new Musteri(
                "Zeynep Kaya",
                "05334445566",
                "İstanbul",
                "Caferağa Mah. Bahariye Cad. No:5",
                "zeynep.kaya@example.com");

            Musteri musteri3 = new Musteri(
                "Fırat Teknoloji A.Ş.",
                "03122223344",
                "Ankara",
                "Kızılay Mah. Atatürk Bulvarı No:90",
                "lojistik@firatteknoloji.example.com",
                true,
                "1234567890");

            Musteri musteri4 = new Musteri(
                "Mehmet Demir",
                "05447778899",
                "İstanbul",
                "Fenerbahçe Mah. Bağdat Cad. No:120",
                "mehmet.demir@example.com");

            context.Musteriler.AddRange(musteri1, musteri2, musteri3, musteri4);
            context.SaveChanges();

            Kurye kurye1 = new Kurye(
                "Emre Şahin",
                "05551112233",
                "23AB101",
                elazigSube.Id,
                "Panelvan",
                KuryeDurumu.Musait);

            Kurye kurye2 = new Kurye(
                "Burak Aydın",
                "05552223344",
                "34CD202",
                istanbulSube.Id,
                "Motosiklet",
                KuryeDurumu.Dagitimda);

            Kurye kurye3 = new Kurye(
                "Can Özkan",
                "05553334455",
                "06EF303",
                ankaraSube.Id,
                "Panelvan",
                KuryeDurumu.Dagitimda);

            context.Kuryeler.AddRange(kurye1, kurye2, kurye3);
            context.SaveChanges();

            StandartKargo kargo1 = new StandartKargo(
                musteri1.Id,
                musteri2.Id,
                elazigSube.Id,
                istanbulSube.Id,
                4.5,
                5.0,
                1220,
                true,
                "Kitap ve kırtasiye kolisi");
            kargo1.KuryeId = kurye2.Id;
            kargo1.DurumGuncelle(KargoDurumu.Yolda);

            HizliKargo kargo2 = new HizliKargo(
                musteri3.Id,
                musteri1.Id,
                ankaraSube.Id,
                elazigSube.Id,
                1.2,
                1.5,
                765,
                2,
                true,
                "Acil teknik belge ve donanım parçası");
            kargo2.KuryeId = kurye1.Id;
            kargo2.DurumGuncelle(KargoDurumu.Dagitimda);

            HassasKargo kargo3 = new HassasKargo(
                musteri2.Id,
                musteri3.Id,
                istanbulSube.Id,
                ankaraSube.Id,
                3.0,
                4.0,
                450,
                12500m,
                true,
                "Cam laboratuvar ekipmanı - Yatay taşımayınız",
                "Kalibrasyon cihazı gönderisi");
            kargo3.KuryeId = kurye3.Id;
            kargo3.DurumGuncelle(KargoDurumu.Gecikmede);

            StandartKargo kargo4 = new StandartKargo(
                musteri3.Id,
                musteri4.Id,
                ankaraSube.Id,
                istanbulSube.Id,
                2.0,
                2.5,
                450,
                false,
                "Ofis malzemeleri paketi");
            kargo4.KuryeId = kurye2.Id;
            kargo4.DurumGuncelle(KargoDurumu.TeslimEdildi);

            context.Kargolar.AddRange(kargo1, kargo2, kargo3, kargo4);
            context.SaveChanges();

            DateTime simdi = DateTime.Now;
            List<KargoHareketi> hareketler = new List<KargoHareketi>
            {
                new KargoHareketi(kargo1.Id, KargoDurumu.Hazirlaniyor, elazigSube.SubeAdi, "Gönderi kabul edildi", elazigSube.Id, simdi.AddDays(-2)),
                new KargoHareketi(kargo1.Id, KargoDurumu.Subede, elazigSube.SubeAdi, "Barkodlandı ve çıkış aracına yüklendi", elazigSube.Id, simdi.AddDays(-1).AddHours(-6)),
                new KargoHareketi(kargo1.Id, KargoDurumu.Yolda, "Malatya Aktarma Merkezi", "İstanbul yönüne sevk edildi", null, simdi.AddHours(-8)),

                new KargoHareketi(kargo2.Id, KargoDurumu.Hazirlaniyor, ankaraSube.SubeAdi, "Öncelikli gönderi kabul edildi", ankaraSube.Id, simdi.AddDays(-1)),
                new KargoHareketi(kargo2.Id, KargoDurumu.Subede, elazigSube.SubeAdi, "Varış şubesine ulaştı", elazigSube.Id, simdi.AddHours(-5)),
                new KargoHareketi(kargo2.Id, KargoDurumu.Dagitimda, elazigSube.SubeAdi, "Kurye Emre Şahin dağıtıma çıkardı", elazigSube.Id, simdi.AddHours(-2)),

                new KargoHareketi(kargo3.Id, KargoDurumu.Hazirlaniyor, istanbulSube.SubeAdi, "Özel ambalajlama yapıldı ve sigortalandı", istanbulSube.Id, simdi.AddDays(-3)),
                new KargoHareketi(kargo3.Id, KargoDurumu.Yolda, "Bolu Aktarma Merkezi", "Ankara yönüne hareket etti", null, simdi.AddDays(-2)),
                new KargoHareketi(kargo3.Id, KargoDurumu.Gecikmede, "Ankara Aktarma Merkezi", "Olumsuz hava koşulları nedeniyle bekletiliyor", ankaraSube.Id, simdi.AddHours(-6)),

                new KargoHareketi(kargo4.Id, KargoDurumu.Hazirlaniyor, ankaraSube.SubeAdi, "Gönderi şubeden teslim alındı", ankaraSube.Id, simdi.AddDays(-3)),
                new KargoHareketi(kargo4.Id, KargoDurumu.Dagitimda, istanbulSube.SubeAdi, "Kurye Burak Aydın dağıtıma çıkardı", istanbulSube.Id, simdi.AddDays(-1).AddHours(-4)),
                new KargoHareketi(kargo4.Id, KargoDurumu.TeslimEdildi, istanbulSube.SubeAdi, "Alıcı Mehmet Demir'e teslim edildi", istanbulSube.Id, simdi.AddDays(-1))
            };

            context.KargoHareketleri.AddRange(hareketler);
            context.SaveChanges();
        }
    }
}
