using Microsoft.ML.Data;

namespace AkilliKargoTakip.Services
{
    public class MlGecikmeGirdisi
    {
        public float AgirlikKg { get; set; }
        public float Desi { get; set; }
        public float MesafeKm { get; set; }
        public float KargoTuruKodu { get; set; }
        public float KuryeAtandiMi { get; set; }
        public float KalanGun { get; set; }

        [ColumnName("Label")]
        public bool GeciktiMi { get; set; }
    }

    public class MlGecikmeTahmini
    {
        [ColumnName("PredictedLabel")]
        public bool GecikmeBekleniyor { get; set; }

        public float Probability { get; set; }
        public float Score { get; set; }
    }
}
