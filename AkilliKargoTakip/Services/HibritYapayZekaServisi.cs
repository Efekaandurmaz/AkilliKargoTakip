using System.Globalization;
using System.Text;
using AkilliKargoTakip.Entities;

namespace AkilliKargoTakip.Services
{
    public class HibritYapayZekaServisi : IYapayZekaServisi, IDisposable
    {
        private const string YerelModelAdi = "ML.NET SdcaLogisticRegression (Yerel)";

        private readonly IKargoServisi _kargoServisi;
        private readonly GeminiYapayZekaServisi _geminiServisi;
        private MlGecikmeTahminServisi? _mlTahminServisi;
        private KargoRiskAnalizcisi _riskAnalizcisi;
        private bool _bulutDevreDisi;

        public HibritYapayZekaServisi(
            IKargoServisi kargoServisi,
            MlGecikmeTahminServisi? mlTahminServisi = null)
        {
            ArgumentNullException.ThrowIfNull(kargoServisi);

            _kargoServisi = kargoServisi;
            _mlTahminServisi = mlTahminServisi;
            _riskAnalizcisi = new KargoRiskAnalizcisi(_mlTahminServisi);
            _geminiServisi = new GeminiYapayZekaServisi(kargoServisi);
        }

        public void MlServisiniAyarla(MlGecikmeTahminServisi servis)
        {
            ArgumentNullException.ThrowIfNull(servis);
            _mlTahminServisi = servis;
            _riskAnalizcisi = new KargoRiskAnalizcisi(servis);
        }

        public void BulutDurumunuSifirla()
        {
            _bulutDevreDisi = false;
        }

        public bool YapilandirildiMi()
        {
            return true;
        }

        public bool BulutAktifMi()
        {
            return !_bulutDevreDisi && _geminiServisi.YapilandirildiMi();
        }

        public async Task<AiYanitSonucu> SoruSorAsync(string kullaniciSorusu, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(kullaniciSorusu))
            {
                return AiYanitSonucu.Basarisiz("Lütfen asistan için bir soru yazın.", YerelModelAdi);
            }

            if (BulutAktifMi())
            {
                AiYanitSonucu bulutSonuc = await _geminiServisi.SoruSorAsync(kullaniciSorusu, cancellationToken);
                if (bulutSonuc.BasariliMi)
                {
                    return bulutSonuc;
                }
                BulutHatasiKontrolEt(bulutSonuc.HataMesaji);
            }

            string temizSoru = kullaniciSorusu.Trim();
            string yerelYanit = await Task.Run(() => YerelSoruYanitla(temizSoru), cancellationToken);
            return AiYanitSonucu.Basarili(yerelYanit, YerelModelAdi);
        }

        public async Task<AiYanitSonucu> GecikmeRiskAnaliziYapAsync(CancellationToken cancellationToken = default)
        {
            if (BulutAktifMi())
            {
                AiYanitSonucu bulutSonuc = await _geminiServisi.GecikmeRiskAnaliziYapAsync(cancellationToken);
                if (bulutSonuc.BasariliMi)
                {
                    return bulutSonuc;
                }
                BulutHatasiKontrolEt(bulutSonuc.HataMesaji);
            }

            return await Task.Run(() =>
            {
                List<KargoBase> kargolar = _kargoServisi.TumunuGetir();
                if (kargolar.Count == 0)
                {
                    return AiYanitSonucu.Basarisiz("Analiz yapılacak kargo kaydı bulunamadı.", YerelModelAdi);
                }

                List<KargoRiskRaporu> raporlar = _riskAnalizcisi.TumRiskleriHesapla(kargolar);
                StringBuilder builder = new StringBuilder();
                builder.AppendLine("ML.NET GECİKME RİSKİ ANALİZİ VE ÖNCELİK PLANI");
                builder.AppendLine(new string('-', 46));

                foreach (KargoRiskRaporu rapor in raporlar)
                {
                    string aksiyon = rapor.RiskSeviyesi switch
                    {
                        "Kritik" => "Acil müdahale: Şube/kurye ile hemen iletişime geçin ve alıcıya bilgi gönderin.",
                        "Yüksek" => "Öncelikli takip: Güzergah ve teslimat durumunu gün içinde kontrol edin.",
                        "Orta" => "Standart izleme: Tahmini teslim tarihini yakından takip edin.",
                        _ => "Normal akışta, ek müdahale gerekmiyor."
                    };

                    builder.AppendLine($"• {rapor.TakipNo} ({rapor.KargoTuru} - {rapor.Durum})");
                    builder.AppendLine($"  ML.NET Gecikme Olasılığı: %{rapor.MlGecikmeOlasiligi} | Risk Puanı: {rapor.RiskPuani}/100 ({rapor.RiskSeviyesi})");
                    builder.AppendLine($"  Nedenler: {rapor.OzetNeden}");
                    builder.AppendLine($"  Öneri: {aksiyon}");
                    builder.AppendLine();
                }

                int yuksekRisk = raporlar.Count(r => r.RiskSeviyesi == "Kritik" || r.RiskSeviyesi == "Yüksek");
                builder.AppendLine($"Özet: Toplam {raporlar.Count} kargodan {yuksekRisk} adedi yüksek/kritik gecikme riski taşıyor.");

                return AiYanitSonucu.Basarili(builder.ToString().TrimEnd(), YerelModelAdi);
            }, cancellationToken);
        }

        public async Task<AiYanitSonucu> MusteriBilgilendirmeMesajiUretAsync(int kargoId, CancellationToken cancellationToken = default)
        {
            if (BulutAktifMi())
            {
                AiYanitSonucu bulutSonuc = await _geminiServisi.MusteriBilgilendirmeMesajiUretAsync(kargoId, cancellationToken);
                if (bulutSonuc.BasariliMi)
                {
                    return bulutSonuc;
                }
                BulutHatasiKontrolEt(bulutSonuc.HataMesaji);
            }

            return await Task.Run(() =>
            {
                KargoBase? kargo = _kargoServisi.DetayliGetir(kargoId);
                if (kargo == null)
                {
                    return AiYanitSonucu.Basarisiz($"ID değeri {kargoId} olan kargo bulunamadı.", YerelModelAdi);
                }

                string alici = kargo.Alici?.AdSoyad ?? "Değerli Müşterimiz";
                KargoHareketi? sonHareket = kargo.Hareketler.OrderByDescending(h => h.IslemTarihi).FirstOrDefault();
                int olasilik = _mlTahminServisi != null
                    ? _mlTahminServisi.TahminEt(kargo).GecikmeOlasiligiYuzde
                    : _riskAnalizcisi.RiskHesapla(kargo).RiskPuani;

                string durumMesaji = kargo.Durum switch
                {
                    KargoDurumu.TeslimEdildi =>
                        $"Sayın {alici},\r\n\r\n{kargo.TakipNo} takip numaralı {kargo.KargoTuruAdi} gönderiniz başarıyla teslim edilmiştir. Bizi tercih ettiğiniz için teşekkür eder, iyi günler dileriz.",
                    KargoDurumu.Gecikmede =>
                        $"Sayın {alici},\r\n\r\n{kargo.TakipNo} takip numaralı {kargo.KargoTuruAdi} gönderiniz {(sonHareket != null ? $"{sonHareket.Lokasyon} noktasında ({sonHareket.Aciklama})" : "aktarma sürecinde")} kısa süreli bir gecikme yaşamaktadır. Gönderiniz en kısa sürede teslim edilecektir. Anlayışınız için teşekkür ederiz.",
                    KargoDurumu.Dagitimda =>
                        $"Sayın {alici},\r\n\r\n{kargo.TakipNo} takip numaralı {kargo.KargoTuruAdi} gönderiniz kuryemiz {kargo.Kurye?.AdSoyad ?? ""} tarafından dağıtıma çıkarılmıştır. Bugün içerisinde adresinize teslim edilmesi planlanmaktadır.",
                    KargoDurumu.IptalEdildi =>
                        $"Sayın {alici},\r\n\r\n{kargo.TakipNo} takip numaralı gönderiniz iptal edilmiştir. Detaylı bilgi için şubemizle iletişime geçebilirsiniz.",
                    _ =>
                        $"Sayın {alici},\r\n\r\n{kargo.TakipNo} takip numaralı {kargo.KargoTuruAdi} gönderiniz şu an '{kargo.Durum}' durumundadır. Tahmini teslimat tarihi: {kargo.TahminiTeslimTarihi:dd.MM.yyyy} (ML.NET gecikme riski: %{olasilik}). İyi günler dileriz."
                };

                return AiYanitSonucu.Basarili(durumMesaji, YerelModelAdi);
            }, cancellationToken);
        }

        public async Task<AiYanitSonucu> KargoOzetleAsync(int kargoId, CancellationToken cancellationToken = default)
        {
            if (BulutAktifMi())
            {
                AiYanitSonucu bulutSonuc = await _geminiServisi.KargoOzetleAsync(kargoId, cancellationToken);
                if (bulutSonuc.BasariliMi)
                {
                    return bulutSonuc;
                }
                BulutHatasiKontrolEt(bulutSonuc.HataMesaji);
            }

            return await Task.Run(() =>
            {
                KargoBase? kargo = _kargoServisi.DetayliGetir(kargoId);
                if (kargo == null)
                {
                    return AiYanitSonucu.Basarisiz($"ID değeri {kargoId} olan kargo bulunamadı.", YerelModelAdi);
                }

                KargoRiskRaporu risk = _riskAnalizcisi.RiskHesapla(kargo);
                KargoHareketi? sonHareket = kargo.Hareketler.OrderByDescending(h => h.IslemTarihi).FirstOrDefault();

                StringBuilder builder = new StringBuilder();
                builder.AppendLine($"• Temel Bilgi: {kargo.TakipNo} | {kargo.KargoTuruAdi} | {kargo.Durum} | Ücret: {kargo.Ucret:C2}");
                builder.AppendLine($"• Güzergah: {kargo.CikisSubesi?.SubeAdi ?? "-"} ({kargo.Gonderici?.AdSoyad ?? "-"}) → {kargo.VarisSubesi?.SubeAdi ?? "-"} ({kargo.Alici?.AdSoyad ?? "-"})");
                builder.AppendLine($"• ML.NET Gecikme Tahmini: %{risk.MlGecikmeOlasiligi} | Risk Puanı: {risk.RiskPuani}/100 ({risk.RiskSeviyesi})");
                builder.AppendLine($"• Son Hareket: {(sonHareket != null ? $"{sonHareket.IslemTarihi:dd.MM.yyyy HH:mm} - {sonHareket.Lokasyon}: {sonHareket.Aciklama}" : "Henüz hareket yok.")}");
                builder.AppendLine($"• Kurye: {kargo.Kurye?.AdSoyad ?? "Atanmadı"} | Risk Nedenleri: {risk.OzetNeden}");

                return AiYanitSonucu.Basarili(builder.ToString().TrimEnd(), YerelModelAdi);
            }, cancellationToken);
        }

        private void BulutHatasiKontrolEt(string? hataMesaji)
        {
            if (string.IsNullOrWhiteSpace(hataMesaji))
            {
                return;
            }

            if (hataMesaji.Contains("yetkisiz", StringComparison.OrdinalIgnoreCase) ||
                hataMesaji.Contains("geçersiz", StringComparison.OrdinalIgnoreCase) ||
                hataMesaji.Contains("free tier", StringComparison.OrdinalIgnoreCase) ||
                hataMesaji.Contains("billing", StringComparison.OrdinalIgnoreCase) ||
                hataMesaji.Contains("403", StringComparison.OrdinalIgnoreCase) ||
                hataMesaji.Contains("401", StringComparison.OrdinalIgnoreCase))
            {
                _bulutDevreDisi = true;
            }
        }

        private string YerelSoruYanitla(string soru)
        {
            string kucuk = soru.ToLower(new CultureInfo("tr-TR"));
            List<KargoBase> kargolar = _kargoServisi.TumunuGetir();
            List<KargoRiskRaporu> riskler = _riskAnalizcisi.TumRiskleriHesapla(kargolar);

            KargoBase? takipEslenen = kargolar.FirstOrDefault(k => kucuk.Contains(k.TakipNo.ToLowerInvariant()));
            if (takipEslenen != null)
            {
                KargoRiskRaporu risk = _riskAnalizcisi.RiskHesapla(takipEslenen);
                return
                    $"{takipEslenen.TakipNo} numaralı kargo bilgisi:\r\n" +
                    $"• Tür: {takipEslenen.KargoTuruAdi} | Durum: {takipEslenen.Durum}\r\n" +
                    $"• Güzergah: {takipEslenen.CikisSubesi?.SubeAdi ?? "-"} → {takipEslenen.VarisSubesi?.SubeAdi ?? "-"}\r\n" +
                    $"• Ücret: {takipEslenen.Ucret:C2} | Kurye: {takipEslenen.Kurye?.AdSoyad ?? "Atanmadı"}\r\n" +
                    $"• ML.NET Gecikme Olasılığı: %{risk.MlGecikmeOlasiligi} ({risk.RiskSeviyesi})";
            }

            if (kucuk.Contains("gecik") || kucuk.Contains("risk") || kucuk.Contains("sorun"))
            {
                List<KargoRiskRaporu> riskli = riskler.Where(r => r.RiskPuani >= 30 || r.Durum == KargoDurumu.Gecikmede).ToList();
                if (riskli.Count == 0)
                {
                    return "ML.NET tahminlerine göre şu anda gecikmede veya yüksek riskli kargo bulunmuyor.";
                }

                StringBuilder sb = new StringBuilder();
                sb.AppendLine($"{riskli.Count} adet gecikme riski yüksek/orta kargo tespit edildi:");
                foreach (KargoRiskRaporu r in riskli)
                {
                    sb.AppendLine($"• {r.TakipNo} ({r.KargoTuru}, {r.Durum}) — ML.NET Olasılık: %{r.MlGecikmeOlasiligi}, Risk: {r.RiskPuani}/100 ({r.OzetNeden})");
                }
                return sb.ToString().TrimEnd();
            }

            if (kucuk.Contains("gelir") || kucuk.Contains("ciro") || kucuk.Contains("ücret") || kucuk.Contains("para") || kucuk.Contains("kazanç"))
            {
                Dictionary<string, decimal> turGelirleri = _kargoServisi.TurBazliGelirGetir();
                decimal toplam = _kargoServisi.ToplamGelirGetir();
                StringBuilder sb = new StringBuilder();
                sb.AppendLine($"Toplam Gelir (İptaller Hariç): {toplam:C2}");
                foreach (KeyValuePair<string, decimal> item in turGelirleri)
                {
                    sb.AppendLine($"• {item.Key}: {item.Value:C2}");
                }
                return sb.ToString().TrimEnd();
            }

            if (kucuk.Contains("hassas") || kucuk.Contains("hızlı") || kucuk.Contains("standart"))
            {
                List<KargoBase> filtre = kucuk.Contains("hassas")
                    ? kargolar.Where(k => k is HassasKargo).ToList()
                    : kucuk.Contains("hızlı")
                        ? kargolar.Where(k => k is HizliKargo).ToList()
                        : kargolar.Where(k => k is StandartKargo).ToList();

                if (filtre.Count == 0)
                {
                    return "Aradığınız türde kayıtlı kargo bulunamadı.";
                }

                StringBuilder sb = new StringBuilder();
                sb.AppendLine($"Bulunan kargo sayısı: {filtre.Count}");
                foreach (KargoBase k in filtre)
                {
                    int olasilik = _mlTahminServisi != null
                        ? _mlTahminServisi.TahminEt(k).GecikmeOlasiligiYuzde
                        : _riskAnalizcisi.RiskHesapla(k).RiskPuani;
                    sb.AppendLine($"• {k.TakipNo} | {k.Durum} | {k.Ucret:C2} | ML.NET Gecikme Riski: %{olasilik}");
                }
                return sb.ToString().TrimEnd();
            }

            Dictionary<KargoDurumu, int> dagilim = _kargoServisi.DurumBazliDagilimGetir();
            decimal toplamGelir = _kargoServisi.ToplamGelirGetir();
            KargoRiskRaporu? enRiskli = riskler.FirstOrDefault();

            StringBuilder genel = new StringBuilder();
            genel.AppendLine($"Genel Sistem Özeti ({kargolar.Count} kargo, Toplam Gelir: {toplamGelir:C2}):");
            foreach (KeyValuePair<KargoDurumu, int> item in dagilim.Where(d => d.Value > 0))
            {
                genel.AppendLine($"• {item.Key}: {item.Value} adet");
            }
            if (enRiskli != null)
            {
                genel.AppendLine($"• En yüksek ML.NET gecikme riski: {enRiskli.TakipNo} (%{enRiskli.MlGecikmeOlasiligi}, {enRiskli.RiskSeviyesi})");
            }
            genel.AppendLine();
            genel.AppendLine("Örnek sorular: 'Geciken kargolar hangileri?', 'Toplam gelir ne kadar?', 'Hassas kargoları listele'");
            return genel.ToString().TrimEnd();
        }

        public void Dispose()
        {
            _geminiServisi.Dispose();
        }
    }
}
