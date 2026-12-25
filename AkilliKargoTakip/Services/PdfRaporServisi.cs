using System.Drawing;
using System.IO;
using AkilliKargoTakip.Entities;
using DevExpress.Drawing;
using DevExpress.Drawing.Printing;
using DevExpress.XtraGrid;
using DevExpress.XtraPrinting;

namespace AkilliKargoTakip.Services
{
    public class PdfRaporServisi : IRaporServisi
    {
        public void TabloPdfAktar(GridControl gridControl, string raporBasligi, string dosyaYolu)
        {
            ArgumentNullException.ThrowIfNull(gridControl);
            if (string.IsNullOrWhiteSpace(dosyaYolu))
            {
                throw new ArgumentException("Geçerli bir PDF dosya yolu belirtiniz.", nameof(dosyaYolu));
            }

            string? klasor = Path.GetDirectoryName(dosyaYolu);
            if (!string.IsNullOrEmpty(klasor) && !Directory.Exists(klasor))
            {
                Directory.CreateDirectory(klasor);
            }

            using PrintingSystem printingSystem = new PrintingSystem();
            using PrintableComponentLink link = new PrintableComponentLink(printingSystem)
            {
                Component = gridControl,
                PaperKind = DXPaperKind.A4,
                Landscape = true,
                Margins = new DXMargins(40, 40, 60, 50)
            };

            if (link.PageHeaderFooter is PageHeaderFooter headerFooter)
            {
                headerFooter.Header.Content.Clear();
                headerFooter.Header.Content.AddRange(new[]
                {
                    "Akıllı Kargo Takip Otomasyonu",
                    raporBasligi,
                    DateTime.Now.ToString("dd.MM.yyyy HH:mm")
                });
                headerFooter.Header.LineAlignment = BrickAlignment.Center;

                headerFooter.Footer.Content.Clear();
                headerFooter.Footer.Content.AddRange(new[]
                {
                    string.Empty,
                    "Sayfa [Page # / Pages #]",
                    string.Empty
                });
            }

            link.CreateDocument();
            printingSystem.Document.AutoFitToPagesWidth = 1;
            link.ExportToPdf(dosyaYolu);
        }

        public void KargoFisiPdfOlustur(KargoBase kargo, string dosyaYolu)
        {
            ArgumentNullException.ThrowIfNull(kargo);
            if (string.IsNullOrWhiteSpace(dosyaYolu))
            {
                throw new ArgumentException("Geçerli bir PDF dosya yolu belirtiniz.", nameof(dosyaYolu));
            }

            string? klasor = Path.GetDirectoryName(dosyaYolu);
            if (!string.IsNullOrEmpty(klasor) && !Directory.Exists(klasor))
            {
                Directory.CreateDirectory(klasor);
            }

            using PrintingSystem printingSystem = new PrintingSystem();
            using Link link = new Link(printingSystem)
            {
                PaperKind = DXPaperKind.A4,
                Landscape = false,
                Margins = new DXMargins(45, 45, 45, 45)
            };

            link.CreateDetailArea += (_, e) => KargoFisiCiz(e.Graph, kargo);
            link.CreateDocument();
            link.ExportToPdf(dosyaYolu);
        }

        private static void KargoFisiCiz(BrickGraphics graph, KargoBase kargo)
        {
            float genislik = graph.ClientPageSize.Width;
            float y = 0;

            graph.BackColor = Color.FromArgb(30, 58, 95);
            graph.Font = new DXFont("Segoe UI", 14, DXFontStyle.Bold);
            graph.StringFormat = new BrickStringFormat(DXStringAlignment.Near, DXStringAlignment.Center);
            graph.DrawString("  AKILLI KARGO — GÖNDERİ FİŞİ", Color.White, new RectangleF(0, y, genislik, 38), BorderSide.None);

            graph.Font = new DXFont("Segoe UI", 10, DXFontStyle.Bold);
            graph.StringFormat = new BrickStringFormat(DXStringAlignment.Far, DXStringAlignment.Center);
            graph.DrawString($"{kargo.TakipNo}  ", Color.White, new RectangleF(0, y, genislik, 38), BorderSide.None);
            y += 48;

            graph.BackColor = Color.FromArgb(242, 245, 249);
            graph.BorderColor = Color.LightGray;
            graph.Font = new DXFont("Segoe UI", 9.5f, DXFontStyle.Bold);
            graph.StringFormat = new BrickStringFormat(DXStringAlignment.Near, DXStringAlignment.Center);
            string ustOzet = $"  Tür: {kargo.KargoTuruAdi}   |   Durum: {kargo.Durum}   |   Kayıt: {kargo.OlusturmaTarihi:dd.MM.yyyy HH:mm}   |   Ücret: {kargo.Ucret:C2}";
            graph.DrawString(ustOzet, Color.Black, new RectangleF(0, y, genislik, 28), BorderSide.All);
            y += 38;

            float yariGenislik = (genislik - 12) / 2f;
            KutuCiz(
                graph,
                0,
                y,
                yariGenislik,
                115,
                "GÖNDERİCİ BİLGİLERİ",
                $"Ad Soyad: {kargo.Gonderici?.AdSoyad ?? "-"}\n" +
                $"Telefon: {kargo.Gonderici?.Telefon ?? "-"}\n" +
                $"Şehir: {kargo.Gonderici?.Sehir ?? "-"}\n" +
                $"Çıkış Şubesi: {kargo.CikisSubesi?.SubeAdi ?? "-"}\n" +
                $"Adres: {kargo.Gonderici?.Adres ?? "-"}");

            KutuCiz(
                graph,
                yariGenislik + 12,
                y,
                yariGenislik,
                115,
                "ALICI BİLGİLERİ",
                $"Ad Soyad: {kargo.Alici?.AdSoyad ?? "-"}\n" +
                $"Telefon: {kargo.Alici?.Telefon ?? "-"}\n" +
                $"Şehir: {kargo.Alici?.Sehir ?? "-"}\n" +
                $"Varış Şubesi: {kargo.VarisSubesi?.SubeAdi ?? "-"}\n" +
                $"Adres: {kargo.Alici?.Adres ?? "-"}");
            y += 128;

            string turDetay = TurOzelDetayGetir(kargo);
            string teslimMetni = kargo.TeslimTarihi.HasValue
                ? kargo.TeslimTarihi.Value.ToString("dd.MM.yyyy HH:mm")
                : "Henüz teslim edilmedi";

            KutuCiz(
                graph,
                0,
                y,
                genislik,
                110,
                "GÖNDERİ VE ÜCRET DETAYLARI",
                $"Ağırlık / Desi / Mesafe: {kargo.AgirlikKg:0.##} kg  |  {kargo.Desi:0.##} desi  |  {kargo.MesafeKm:0.##} km\n" +
                $"Kurye: {kargo.Kurye?.AdSoyad ?? "Atanmadı"}   |   Tahmini Teslim: {kargo.TahminiTeslimTarihi:dd.MM.yyyy}   |   Teslim Tarihi: {teslimMetni}\n" +
                $"Türe Özel Bilgiler: {turDetay}\n" +
                $"Açıklama: {(string.IsNullOrWhiteSpace(kargo.Aciklama) ? "-" : kargo.Aciklama)}");
            y += 124;

            graph.BackColor = Color.FromArgb(30, 58, 95);
            graph.Font = new DXFont("Segoe UI", 9.5f, DXFontStyle.Bold);
            graph.StringFormat = new BrickStringFormat(DXStringAlignment.Near, DXStringAlignment.Center);
            graph.DrawString("  KARGO HAREKET GEÇMİŞİ", Color.White, new RectangleF(0, y, genislik, 26), BorderSide.All);
            y += 26;

            float col1 = 115;
            float col2 = 95;
            float col3 = 170;
            float col4 = genislik - col1 - col2 - col3;

            graph.BackColor = Color.FromArgb(232, 238, 245);
            graph.BorderColor = Color.Gray;
            graph.Font = new DXFont("Segoe UI", 8.5f, DXFontStyle.Bold);
            graph.DrawString(" Tarih", Color.Black, new RectangleF(0, y, col1, 22), BorderSide.All);
            graph.DrawString(" Durum", Color.Black, new RectangleF(col1, y, col2, 22), BorderSide.All);
            graph.DrawString(" Lokasyon", Color.Black, new RectangleF(col1 + col2, y, col3, 22), BorderSide.All);
            graph.DrawString(" Açıklama", Color.Black, new RectangleF(col1 + col2 + col3, y, col4, 22), BorderSide.All);
            y += 22;

            List<KargoHareketi> hareketler = kargo.Hareketler
                .OrderByDescending(h => h.IslemTarihi)
                .ToList();

            graph.BackColor = Color.White;
            graph.Font = new DXFont("Segoe UI", 8.5f, DXFontStyle.Regular);

            if (hareketler.Count == 0)
            {
                graph.DrawString(" Kayıtlı hareket bulunmuyor.", Color.DimGray, new RectangleF(0, y, genislik, 24), BorderSide.All);
                y += 24;
            }
            else
            {
                foreach (KargoHareketi hareket in hareketler)
                {
                    graph.DrawString($" {hareket.IslemTarihi:dd.MM.yyyy HH:mm}", Color.Black, new RectangleF(0, y, col1, 24), BorderSide.All);
                    graph.DrawString($" {hareket.Durum}", Color.Black, new RectangleF(col1, y, col2, 24), BorderSide.All);
                    graph.DrawString($" {hareket.Lokasyon}", Color.Black, new RectangleF(col1 + col2, y, col3, 24), BorderSide.All);
                    graph.DrawString($" {hareket.Aciklama}", Color.Black, new RectangleF(col1 + col2 + col3, y, col4, 24), BorderSide.All);
                    y += 24;
                }
            }

            y += 14;
            graph.BackColor = Color.Transparent;
            graph.Font = new DXFont("Segoe UI", 8f, DXFontStyle.Italic);
            graph.StringFormat = new BrickStringFormat(DXStringAlignment.Far, DXStringAlignment.Center);
            graph.DrawString($"Belge Oluşturma: {DateTime.Now:dd.MM.yyyy HH:mm}", Color.DimGray, new RectangleF(0, y, genislik, 20), BorderSide.None);
        }

        private static void KutuCiz(
            BrickGraphics graph,
            float x,
            float y,
            float genislik,
            float yukseklik,
            string baslik,
            string icerik)
        {
            graph.BackColor = Color.FromArgb(232, 238, 245);
            graph.BorderColor = Color.Gray;
            graph.Font = new DXFont("Segoe UI", 9f, DXFontStyle.Bold);
            graph.StringFormat = new BrickStringFormat(DXStringAlignment.Near, DXStringAlignment.Center);
            graph.DrawString($"  {baslik}", Color.Black, new RectangleF(x, y, genislik, 24), BorderSide.All);

            graph.BackColor = Color.White;
            graph.Font = new DXFont("Segoe UI", 8.5f, DXFontStyle.Regular);
            graph.StringFormat = new BrickStringFormat(DXStringAlignment.Near, DXStringAlignment.Near);
            graph.DrawString(icerik, Color.Black, new RectangleF(x, y + 24, genislik, yukseklik - 24), BorderSide.All);
        }

        private static string TurOzelDetayGetir(KargoBase kargo)
        {
            if (kargo is StandartKargo standart)
            {
                return standart.KapidaOdemeMi ? "Kapıda Ödeme: Evet (+25 ₺)" : "Kapıda Ödeme: Hayır";
            }

            if (kargo is HizliKargo hizli)
            {
                string oncelik = hizli.OncelikSeviyesi switch
                {
                    1 => "Aynı Gün",
                    2 => "Ertesi Gün",
                    _ => "Ekspres"
                };
                return $"Öncelik: {oncelik} | SMS Bildirimi: {(hizli.SmsBildirimiAktifMi ? "Aktif" : "Pasif")}";
            }

            if (kargo is HassasKargo hassas)
            {
                return $"Sigorta Bedeli: {hassas.SigortaBedeli:C2} | Özel Ambalaj: {(hassas.OzelAmbalajGerekliMi ? "Var" : "Yok")} | Not: {hassas.KirilganlikNotu}";
            }

            return "-";
        }
    }
}
