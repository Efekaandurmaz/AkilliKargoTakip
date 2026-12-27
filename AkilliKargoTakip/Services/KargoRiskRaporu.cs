using System.ComponentModel;
using AkilliKargoTakip.Entities;

namespace AkilliKargoTakip.Services
{
    public class KargoRiskRaporu
    {
        [Browsable(false)]
        public int KargoId { get; init; }

        [DisplayName("Takip No")]
        public string TakipNo { get; init; } = string.Empty;

        [DisplayName("Kargo Türü")]
        public string KargoTuru { get; init; } = string.Empty;

        [DisplayName("Durum")]
        public KargoDurumu Durum { get; init; }

        [DisplayName("Risk Puanı")]
        public int RiskPuani { get; init; }

        [DisplayName("ML.NET Olasılık (%)")]
        public int MlGecikmeOlasiligi { get; init; }

        [DisplayName("Risk Seviyesi")]
        public string RiskSeviyesi { get; init; } = "Düşük";

        [Browsable(false)]
        public List<string> Nedenler { get; init; } = new List<string>();

        [DisplayName("Risk Nedenleri")]
        public string OzetNeden { get; init; } = string.Empty;
    }
}
