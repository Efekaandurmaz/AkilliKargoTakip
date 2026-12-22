using System.ComponentModel;
using AkilliKargoTakip.Entities;

namespace AkilliKargoTakip.Services
{
    public class KargoListeItem
    {
        [DisplayName("ID")]
        public int Id { get; set; }

        [DisplayName("Takip No")]
        public string TakipNo { get; set; } = string.Empty;

        [DisplayName("Kargo Türü")]
        public string KargoTuru { get; set; } = string.Empty;

        [DisplayName("Gönderici")]
        public string GondericiAdi { get; set; } = string.Empty;

        [DisplayName("Alıcı")]
        public string AliciAdi { get; set; } = string.Empty;

        [DisplayName("Çıkış Şubesi")]
        public string CikisSubesi { get; set; } = string.Empty;

        [DisplayName("Varış Şubesi")]
        public string VarisSubesi { get; set; } = string.Empty;

        [DisplayName("Kurye")]
        public string KuryeAdi { get; set; } = "Atanmadı";

        [DisplayName("Ağırlık (kg)")]
        public double AgirlikKg { get; set; }

        [DisplayName("Desi")]
        public double Desi { get; set; }

        [DisplayName("Mesafe (km)")]
        public double MesafeKm { get; set; }

        [DisplayName("Ücret (₺)")]
        public decimal Ucret { get; set; }

        [DisplayName("Durum")]
        public KargoDurumu Durum { get; set; }

        [DisplayName("Oluşturma Tarihi")]
        public DateTime OlusturmaTarihi { get; set; }

        [DisplayName("Tahmini Teslim")]
        public DateTime TahminiTeslimTarihi { get; set; }

        [DisplayName("Teslim Tarihi")]
        public DateTime? TeslimTarihi { get; set; }

        [DisplayName("Açıklama")]
        public string Aciklama { get; set; } = string.Empty;
    }
}
