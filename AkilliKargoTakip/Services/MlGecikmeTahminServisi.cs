using AkilliKargoTakip.Entities;
using Microsoft.ML;

namespace AkilliKargoTakip.Services
{
    public class MlGecikmeTahminServisi
    {
        private readonly object _kilit = new object();
        private readonly PredictionEngine<MlGecikmeGirdisi, MlGecikmeTahmini> _tahminMotoru;

        public MlGecikmeTahminServisi()
        {
            MLContext mlContext = new MLContext(seed: 42);
            IDataView egitimVerisi = mlContext.Data.LoadFromEnumerable(EgitimVerileriniOlustur());

            var pipeline = mlContext.Transforms.Concatenate(
                    "Features",
                    nameof(MlGecikmeGirdisi.AgirlikKg),
                    nameof(MlGecikmeGirdisi.Desi),
                    nameof(MlGecikmeGirdisi.MesafeKm),
                    nameof(MlGecikmeGirdisi.KargoTuruKodu),
                    nameof(MlGecikmeGirdisi.KuryeAtandiMi),
                    nameof(MlGecikmeGirdisi.KalanGun))
                .Append(mlContext.Transforms.NormalizeMinMax("Features"))
                .Append(mlContext.BinaryClassification.Trainers.SdcaLogisticRegression(
                    labelColumnName: "Label",
                    featureColumnName: "Features"));

            ITransformer model = pipeline.Fit(egitimVerisi);
            _tahminMotoru = mlContext.Model.CreatePredictionEngine<MlGecikmeGirdisi, MlGecikmeTahmini>(model);
        }

        public (bool GecikmeRiskiVar, int GecikmeOlasiligiYuzde) TahminEt(KargoBase kargo)
        {
            ArgumentNullException.ThrowIfNull(kargo);

            if (kargo.Durum == KargoDurumu.TeslimEdildi || kargo.Durum == KargoDurumu.IptalEdildi)
            {
                return (false, 0);
            }

            float turKodu = kargo switch
            {
                HizliKargo => 1f,
                HassasKargo => 2f,
                _ => 0f
            };

            float kalanGun = (float)(kargo.TahminiTeslimTarihi - DateTime.Now).TotalDays;

            MlGecikmeGirdisi girdi = new MlGecikmeGirdisi
            {
                AgirlikKg = (float)kargo.AgirlikKg,
                Desi = (float)kargo.Desi,
                MesafeKm = (float)kargo.MesafeKm,
                KargoTuruKodu = turKodu,
                KuryeAtandiMi = kargo.KuryeId.HasValue ? 1f : 0f,
                KalanGun = Math.Clamp(kalanGun, -5f, 10f)
            };

            MlGecikmeTahmini tahmin;
            lock (_kilit)
            {
                tahmin = _tahminMotoru.Predict(girdi);
            }

            int yuzde = (int)Math.Round(Math.Clamp(tahmin.Probability, 0f, 1f) * 100f);

            if (kargo.Durum == KargoDurumu.Gecikmede)
            {
                yuzde = Math.Max(yuzde, 85);
            }

            return (yuzde >= 50 || tahmin.GecikmeBekleniyor, yuzde);
        }

        private static List<MlGecikmeGirdisi> EgitimVerileriniOlustur()
        {
            return new List<MlGecikmeGirdisi>
            {
                new MlGecikmeGirdisi { AgirlikKg = 1.0f, Desi = 1.0f, MesafeKm = 120f, KargoTuruKodu = 0f, KuryeAtandiMi = 1f, KalanGun = 2.0f, GeciktiMi = false },
                new MlGecikmeGirdisi { AgirlikKg = 2.0f, Desi = 2.0f, MesafeKm = 250f, KargoTuruKodu = 0f, KuryeAtandiMi = 1f, KalanGun = 2.5f, GeciktiMi = false },
                new MlGecikmeGirdisi { AgirlikKg = 1.5f, Desi = 2.0f, MesafeKm = 300f, KargoTuruKodu = 1f, KuryeAtandiMi = 1f, KalanGun = 1.5f, GeciktiMi = false },
                new MlGecikmeGirdisi { AgirlikKg = 3.0f, Desi = 3.5f, MesafeKm = 400f, KargoTuruKodu = 0f, KuryeAtandiMi = 1f, KalanGun = 3.0f, GeciktiMi = false },
                new MlGecikmeGirdisi { AgirlikKg = 0.8f, Desi = 1.0f, MesafeKm = 180f, KargoTuruKodu = 1f, KuryeAtandiMi = 1f, KalanGun = 1.0f, GeciktiMi = false },
                new MlGecikmeGirdisi { AgirlikKg = 2.5f, Desi = 3.0f, MesafeKm = 450f, KargoTuruKodu = 0f, KuryeAtandiMi = 1f, KalanGun = 2.0f, GeciktiMi = false },
                new MlGecikmeGirdisi { AgirlikKg = 1.2f, Desi = 1.5f, MesafeKm = 500f, KargoTuruKodu = 1f, KuryeAtandiMi = 1f, KalanGun = 2.0f, GeciktiMi = false },
                new MlGecikmeGirdisi { AgirlikKg = 4.0f, Desi = 4.5f, MesafeKm = 320f, KargoTuruKodu = 0f, KuryeAtandiMi = 1f, KalanGun = 3.5f, GeciktiMi = false },
                new MlGecikmeGirdisi { AgirlikKg = 1.8f, Desi = 2.2f, MesafeKm = 210f, KargoTuruKodu = 2f, KuryeAtandiMi = 1f, KalanGun = 3.0f, GeciktiMi = false },
                new MlGecikmeGirdisi { AgirlikKg = 2.2f, Desi = 2.5f, MesafeKm = 350f, KargoTuruKodu = 2f, KuryeAtandiMi = 1f, KalanGun = 2.8f, GeciktiMi = false },
                new MlGecikmeGirdisi { AgirlikKg = 3.5f, Desi = 4.0f, MesafeKm = 600f, KargoTuruKodu = 0f, KuryeAtandiMi = 1f, KalanGun = 3.2f, GeciktiMi = false },
                new MlGecikmeGirdisi { AgirlikKg = 1.0f, Desi = 1.2f, MesafeKm = 90f, KargoTuruKodu = 0f, KuryeAtandiMi = 1f, KalanGun = 1.8f, GeciktiMi = false },
                new MlGecikmeGirdisi { AgirlikKg = 5.0f, Desi = 5.5f, MesafeKm = 280f, KargoTuruKodu = 0f, KuryeAtandiMi = 1f, KalanGun = 3.0f, GeciktiMi = false },
                new MlGecikmeGirdisi { AgirlikKg = 1.4f, Desi = 1.8f, MesafeKm = 700f, KargoTuruKodu = 1f, KuryeAtandiMi = 1f, KalanGun = 2.5f, GeciktiMi = false },
                new MlGecikmeGirdisi { AgirlikKg = 2.0f, Desi = 2.5f, MesafeKm = 450f, KargoTuruKodu = 0f, KuryeAtandiMi = 1f, KalanGun = 2.2f, GeciktiMi = false },
                new MlGecikmeGirdisi { AgirlikKg = 3.0f, Desi = 3.0f, MesafeKm = 520f, KargoTuruKodu = 0f, KuryeAtandiMi = 1f, KalanGun = 4.0f, GeciktiMi = false },
                new MlGecikmeGirdisi { AgirlikKg = 0.5f, Desi = 0.8f, MesafeKm = 150f, KargoTuruKodu = 1f, KuryeAtandiMi = 1f, KalanGun = 1.2f, GeciktiMi = false },
                new MlGecikmeGirdisi { AgirlikKg = 2.8f, Desi = 3.2f, MesafeKm = 380f, KargoTuruKodu = 2f, KuryeAtandiMi = 1f, KalanGun = 3.5f, GeciktiMi = false },
                new MlGecikmeGirdisi { AgirlikKg = 6.0f, Desi = 6.5f, MesafeKm = 220f, KargoTuruKodu = 0f, KuryeAtandiMi = 1f, KalanGun = 2.7f, GeciktiMi = false },
                new MlGecikmeGirdisi { AgirlikKg = 1.7f, Desi = 2.0f, MesafeKm = 640f, KargoTuruKodu = 0f, KuryeAtandiMi = 1f, KalanGun = 3.8f, GeciktiMi = false },
                new MlGecikmeGirdisi { AgirlikKg = 12.0f, Desi = 14.0f, MesafeKm = 1250f, KargoTuruKodu = 2f, KuryeAtandiMi = 0f, KalanGun = 0.3f, GeciktiMi = true },
                new MlGecikmeGirdisi { AgirlikKg = 8.5f, Desi = 10.0f, MesafeKm = 1100f, KargoTuruKodu = 0f, KuryeAtandiMi = 0f, KalanGun = 0.5f, GeciktiMi = true },
                new MlGecikmeGirdisi { AgirlikKg = 6.0f, Desi = 7.5f, MesafeKm = 950f, KargoTuruKodu = 2f, KuryeAtandiMi = 0f, KalanGun = -0.5f, GeciktiMi = true },
                new MlGecikmeGirdisi { AgirlikKg = 15.0f, Desi = 18.0f, MesafeKm = 1400f, KargoTuruKodu = 0f, KuryeAtandiMi = 1f, KalanGun = 0.2f, GeciktiMi = true },
                new MlGecikmeGirdisi { AgirlikKg = 4.5f, Desi = 6.0f, MesafeKm = 1220f, KargoTuruKodu = 2f, KuryeAtandiMi = 0f, KalanGun = 0.1f, GeciktiMi = true },
                new MlGecikmeGirdisi { AgirlikKg = 9.0f, Desi = 11.0f, MesafeKm = 880f, KargoTuruKodu = 0f, KuryeAtandiMi = 0f, KalanGun = -1.0f, GeciktiMi = true },
                new MlGecikmeGirdisi { AgirlikKg = 3.0f, Desi = 4.0f, MesafeKm = 450f, KargoTuruKodu = 2f, KuryeAtandiMi = 0f, KalanGun = -0.8f, GeciktiMi = true },
                new MlGecikmeGirdisi { AgirlikKg = 10.0f, Desi = 12.0f, MesafeKm = 1050f, KargoTuruKodu = 1f, KuryeAtandiMi = 0f, KalanGun = 0.0f, GeciktiMi = true },
                new MlGecikmeGirdisi { AgirlikKg = 7.0f, Desi = 8.0f, MesafeKm = 1350f, KargoTuruKodu = 2f, KuryeAtandiMi = 1f, KalanGun = -0.2f, GeciktiMi = true },
                new MlGecikmeGirdisi { AgirlikKg = 14.0f, Desi = 16.0f, MesafeKm = 900f, KargoTuruKodu = 0f, KuryeAtandiMi = 0f, KalanGun = 0.4f, GeciktiMi = true },
                new MlGecikmeGirdisi { AgirlikKg = 5.5f, Desi = 7.0f, MesafeKm = 1180f, KargoTuruKodu = 2f, KuryeAtandiMi = 0f, KalanGun = 0.2f, GeciktiMi = true },
                new MlGecikmeGirdisi { AgirlikKg = 20.0f, Desi = 22.0f, MesafeKm = 1500f, KargoTuruKodu = 0f, KuryeAtandiMi = 1f, KalanGun = -1.5f, GeciktiMi = true },
                new MlGecikmeGirdisi { AgirlikKg = 4.0f, Desi = 5.0f, MesafeKm = 820f, KargoTuruKodu = 2f, KuryeAtandiMi = 0f, KalanGun = 0.3f, GeciktiMi = true },
                new MlGecikmeGirdisi { AgirlikKg = 11.0f, Desi = 13.0f, MesafeKm = 980f, KargoTuruKodu = 1f, KuryeAtandiMi = 0f, KalanGun = -0.4f, GeciktiMi = true },
                new MlGecikmeGirdisi { AgirlikKg = 6.5f, Desi = 8.5f, MesafeKm = 1300f, KargoTuruKodu = 0f, KuryeAtandiMi = 0f, KalanGun = 0.1f, GeciktiMi = true },
                new MlGecikmeGirdisi { AgirlikKg = 3.5f, Desi = 4.5f, MesafeKm = 760f, KargoTuruKodu = 2f, KuryeAtandiMi = 0f, KalanGun = -0.6f, GeciktiMi = true },
                new MlGecikmeGirdisi { AgirlikKg = 18.0f, Desi = 20.0f, MesafeKm = 1420f, KargoTuruKodu = 2f, KuryeAtandiMi = 0f, KalanGun = -2.0f, GeciktiMi = true },
                new MlGecikmeGirdisi { AgirlikKg = 8.0f, Desi = 9.0f, MesafeKm = 1120f, KargoTuruKodu = 0f, KuryeAtandiMi = 1f, KalanGun = -0.3f, GeciktiMi = true },
                new MlGecikmeGirdisi { AgirlikKg = 2.5f, Desi = 3.5f, MesafeKm = 600f, KargoTuruKodu = 1f, KuryeAtandiMi = 0f, KalanGun = -0.2f, GeciktiMi = true },
                new MlGecikmeGirdisi { AgirlikKg = 13.0f, Desi = 15.0f, MesafeKm = 1280f, KargoTuruKodu = 2f, KuryeAtandiMi = 1f, KalanGun = 0.0f, GeciktiMi = true }
            };
        }
    }
}
