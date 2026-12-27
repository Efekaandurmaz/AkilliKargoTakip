using AkilliKargoTakip.Entities;

namespace AkilliKargoTakip.Services
{
    public class KargoRiskAnalizcisi
    {
        private readonly MlGecikmeTahminServisi? _mlTahminServisi;

        public KargoRiskAnalizcisi(MlGecikmeTahminServisi? mlTahminServisi = null)
        {
            _mlTahminServisi = mlTahminServisi;
        }

        public KargoRiskRaporu RiskHesapla(KargoBase kargo)
        {
            ArgumentNullException.ThrowIfNull(kargo);

            if (kargo.Durum == KargoDurumu.TeslimEdildi || kargo.Durum == KargoDurumu.IptalEdildi)
            {
                List<string> kapaliNedenler = new List<string> { "Teslimat tamamlandı veya iptal edildi." };
                return new KargoRiskRaporu
                {
                    KargoId = kargo.Id,
                    TakipNo = kargo.TakipNo,
                    KargoTuru = kargo.KargoTuruAdi,
                    Durum = kargo.Durum,
                    RiskPuani = 0,
                    MlGecikmeOlasiligi = 0,
                    RiskSeviyesi = "Düşük",
                    Nedenler = kapaliNedenler,
                    OzetNeden = kapaliNedenler[0]
                };
            }

            int puan = 0;
            List<string> nedenler = new List<string>();
            DateTime simdi = DateTime.Now;

            if (kargo.Durum == KargoDurumu.Gecikmede)
            {
                puan += 55;
                nedenler.Add("Kargo aktif olarak gecikmede");
            }

            if (kargo.TahminiTeslimTarihi < simdi)
            {
                puan += 35;
                nedenler.Add("Tahmini teslim tarihi geçti");
            }
            else if ((kargo.TahminiTeslimTarihi - simdi).TotalHours <= 24 && kargo.Durum != KargoDurumu.Dagitimda)
            {
                puan += 20;
                nedenler.Add("Teslimata 24 saatten az kaldı ancak dağıtıma çıkmadı");
            }

            if (kargo.KuryeId == null)
            {
                puan += 15;
                nedenler.Add("Henüz kurye atanmadı");
            }

            if (kargo.MesafeKm >= 800)
            {
                puan += 15;
                nedenler.Add("Uzun mesafe güzergahı (800 km ve üzeri)");
            }

            if (kargo is HassasKargo)
            {
                puan += 10;
                nedenler.Add("Hassas kargo özel taşıma gerektiriyor");
            }

            if (kargo is HizliKargo hizli && hizli.OncelikSeviyesi == 1)
            {
                puan += 10;
                nedenler.Add("Aynı gün teslimat önceliği");
            }

            int sinirliPuan = Math.Clamp(puan, 0, 100);
            string seviye = sinirliPuan switch
            {
                >= 80 => "Kritik",
                >= 55 => "Yüksek",
                >= 30 => "Orta",
                _ => "Düşük"
            };

            if (nedenler.Count == 0)
            {
                nedenler.Add("Belirgin gecikme riski tespit edilmedi.");
            }

            int mlOlasilik = _mlTahminServisi != null
                ? _mlTahminServisi.TahminEt(kargo).GecikmeOlasiligiYuzde
                : sinirliPuan;

            return new KargoRiskRaporu
            {
                KargoId = kargo.Id,
                TakipNo = kargo.TakipNo,
                KargoTuru = kargo.KargoTuruAdi,
                Durum = kargo.Durum,
                RiskPuani = sinirliPuan,
                MlGecikmeOlasiligi = mlOlasilik,
                RiskSeviyesi = seviye,
                Nedenler = nedenler,
                OzetNeden = string.Join("; ", nedenler)
            };
        }

        public List<KargoRiskRaporu> TumRiskleriHesapla(IEnumerable<KargoBase> kargolar)
        {
            ArgumentNullException.ThrowIfNull(kargolar);

            return kargolar
                .Select(RiskHesapla)
                .OrderByDescending(r => r.RiskPuani)
                .ThenBy(r => r.TakipNo)
                .ToList();
        }
    }
}
