using AkilliKargoTakip.Entities;
using DevExpress.XtraGrid;

namespace AkilliKargoTakip.Services
{
    public interface IRaporServisi
    {
        void TabloPdfAktar(GridControl gridControl, string raporBasligi, string dosyaYolu);
        void KargoFisiPdfOlustur(KargoBase kargo, string dosyaYolu);
    }
}
