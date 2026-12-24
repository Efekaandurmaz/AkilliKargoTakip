using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using AkilliKargoTakip.Data;
using AkilliKargoTakip.Entities;

namespace AkilliKargoTakip.Services
{
    public class GeminiYapayZekaServisi : IYapayZekaServisi, IDisposable
    {
        private const string BaseEndpoint = "https://generativelanguage.googleapis.com/v1beta/models/";
        private const string VarsayilanSistemTalimati =
            "Sen Akıllı Kargo ve Teslimat Takip Otomasyonu içinde çalışan bir şube operasyon asistanısın. " +
            "Yalnızca sana verilen veritabanı bağlamındaki bilgilere dayanarak kısa, net, profesyonel ve Türkçe yanıtlar ver. " +
            "Bağlamda olmayan verileri uydurma.";

        private readonly IKargoServisi _kargoServisi;
        private readonly KargoRiskAnalizcisi _riskAnalizcisi;
        private readonly HttpClient _httpClient;
        private readonly bool _httpClientSahibi;

        public GeminiYapayZekaServisi(IKargoServisi kargoServisi, HttpClient? httpClient = null)
        {
            ArgumentNullException.ThrowIfNull(kargoServisi);

            _kargoServisi = kargoServisi;
            _riskAnalizcisi = new KargoRiskAnalizcisi();

            if (httpClient == null)
            {
                _httpClient = new HttpClient
                {
                    Timeout = TimeSpan.FromSeconds(30)
                };
                _httpClientSahibi = true;
            }
            else
            {
                _httpClient = httpClient;
                _httpClientSahibi = false;
            }
        }

        public bool YapilandirildiMi()
        {
            return !string.IsNullOrWhiteSpace(AppConfig.GetAiApiKey());
        }

        public async Task<AiYanitSonucu> SoruSorAsync(string kullaniciSorusu, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(kullaniciSorusu))
            {
                return AiYanitSonucu.Basarisiz("Lütfen asistan için bir soru yazın.", AppConfig.GetAiModel());
            }

            string baglam = GenelBaglamOlustur();
            string icerik = $"GÜNCEL KARGO VERİLERİ:\n{baglam}\n\nPERSONEL SORUSU:\n{kullaniciSorusu.Trim()}";
            return await GeminiIstegiGonderAsync(VarsayilanSistemTalimati, icerik, cancellationToken);
        }

        public async Task<AiYanitSonucu> GecikmeRiskAnaliziYapAsync(CancellationToken cancellationToken = default)
        {
            List<KargoBase> kargolar = _kargoServisi.TumunuGetir();
            if (kargolar.Count == 0)
            {
                return AiYanitSonucu.Basarisiz("Analiz yapılacak kargo kaydı bulunamadı.", AppConfig.GetAiModel());
            }

            List<KargoRiskRaporu> riskRaporlari = _riskAnalizcisi.TumRiskleriHesapla(kargolar);
            StringBuilder builder = new StringBuilder();
            builder.AppendLine("KARGO GECİKME RİSK RAPORLARI:");

            foreach (KargoRiskRaporu rapor in riskRaporlari)
            {
                builder.AppendLine(
                    $"- {rapor.TakipNo} | Tür: {rapor.KargoTuru} | Durum: {rapor.Durum} | " +
                    $"Risk: {rapor.RiskPuani}/100 ({rapor.RiskSeviyesi}) | Nedenler: {rapor.OzetNeden}");
            }

            builder.AppendLine();
            builder.AppendLine(
                "Bu risk raporlarına göre şube personeli için kısa bir öncelik sıralaması ve uygulanabilir aksiyon önerileri oluştur.");

            return await GeminiIstegiGonderAsync(VarsayilanSistemTalimati, builder.ToString(), cancellationToken);
        }

        public async Task<AiYanitSonucu> MusteriBilgilendirmeMesajiUretAsync(int kargoId, CancellationToken cancellationToken = default)
        {
            KargoBase? kargo = _kargoServisi.DetayliGetir(kargoId);
            if (kargo == null)
            {
                return AiYanitSonucu.Basarisiz($"ID değeri {kargoId} olan kargo bulunamadı.", AppConfig.GetAiModel());
            }

            string detayBaglami = KargoDetayBaglamiOlustur(kargo);
            string icerik =
                $"{detayBaglami}\n\n" +
                "Yukarıdaki bilgilere göre alıcıya SMS veya e-posta olarak gönderilebilecek nazik, güven verici ve kısa bir Türkçe bilgilendirme mesajı yaz. " +
                "Gereksiz giriş cümleleri ekleme, doğrudan mesaj metnini ver.";

            return await GeminiIstegiGonderAsync(VarsayilanSistemTalimati, icerik, cancellationToken);
        }

        public async Task<AiYanitSonucu> KargoOzetleAsync(int kargoId, CancellationToken cancellationToken = default)
        {
            KargoBase? kargo = _kargoServisi.DetayliGetir(kargoId);
            if (kargo == null)
            {
                return AiYanitSonucu.Basarisiz($"ID değeri {kargoId} olan kargo bulunamadı.", AppConfig.GetAiModel());
            }

            string detayBaglami = KargoDetayBaglamiOlustur(kargo);
            string icerik =
                $"{detayBaglami}\n\n" +
                "Bu kargonun güncel durumunu, hareket geçmişini ve gecikme riskini şube personeli için 3-4 maddelik kısa bir operasyon özeti halinde yaz.";

            return await GeminiIstegiGonderAsync(VarsayilanSistemTalimati, icerik, cancellationToken);
        }

        private string GenelBaglamOlustur()
        {
            List<KargoBase> kargolar = _kargoServisi.TumunuGetir();
            Dictionary<KargoDurumu, int> durumDagilimi = _kargoServisi.DurumBazliDagilimGetir();
            Dictionary<string, decimal> turGelirleri = _kargoServisi.TurBazliGelirGetir();
            decimal toplamGelir = _kargoServisi.ToplamGelirGetir();
            List<KargoRiskRaporu> riskler = _riskAnalizcisi.TumRiskleriHesapla(kargolar);

            StringBuilder builder = new StringBuilder();
            builder.AppendLine($"Toplam Kargo Sayısı: {kargolar.Count}");
            builder.AppendLine($"Toplam Gelir (İptaller Hariç): {toplamGelir:C2}");
            builder.AppendLine("Durum Dağılımı:");
            foreach (KeyValuePair<KargoDurumu, int> item in durumDagilimi)
            {
                if (item.Value > 0)
                {
                    builder.AppendLine($"- {item.Key}: {item.Value}");
                }
            }

            if (turGelirleri.Count > 0)
            {
                builder.AppendLine("Kargo Türüne Göre Gelir:");
                foreach (KeyValuePair<string, decimal> item in turGelirleri)
                {
                    builder.AppendLine($"- {item.Key}: {item.Value:C2}");
                }
            }

            builder.AppendLine("Kargo Kayıtları:");
            foreach (KargoBase kargo in kargolar)
            {
                KargoRiskRaporu? risk = riskler.FirstOrDefault(r => r.KargoId == kargo.Id);
                string gonderici = kargo.Gonderici?.AdSoyad ?? "-";
                string alici = kargo.Alici?.AdSoyad ?? "-";
                string cikis = kargo.CikisSubesi?.SubeAdi ?? "-";
                string varis = kargo.VarisSubesi?.SubeAdi ?? "-";
                string kurye = kargo.Kurye?.AdSoyad ?? "Atanmadı";

                builder.AppendLine(
                    $"- {kargo.TakipNo} | {kargo.KargoTuruAdi} | {gonderici} -> {alici} | " +
                    $"{cikis} -> {varis} | Kurye: {kurye} | Ücret: {kargo.Ucret:C2} | " +
                    $"Durum: {kargo.Durum} | Tahmini Teslim: {kargo.TahminiTeslimTarihi:dd.MM.yyyy} | " +
                    $"Risk: {(risk != null ? $"{risk.RiskPuani}/100 ({risk.RiskSeviyesi})" : "-")}");
            }

            return builder.ToString();
        }

        private string KargoDetayBaglamiOlustur(KargoBase kargo)
        {
            KargoRiskRaporu risk = _riskAnalizcisi.RiskHesapla(kargo);
            StringBuilder builder = new StringBuilder();
            builder.AppendLine(kargo.OzetBilgiGetir());
            builder.AppendLine($"Gönderici: {kargo.Gonderici?.AdSoyad ?? "-"}");
            builder.AppendLine($"Alıcı: {kargo.Alici?.AdSoyad ?? "-"}");
            builder.AppendLine($"Çıkış Şubesi: {kargo.CikisSubesi?.SubeAdi ?? "-"}");
            builder.AppendLine($"Varış Şubesi: {kargo.VarisSubesi?.SubeAdi ?? "-"}");
            builder.AppendLine($"Kurye: {kargo.Kurye?.AdSoyad ?? "Atanmadı"}");
            builder.AppendLine($"Gecikme Riski: {risk.RiskPuani}/100 ({risk.RiskSeviyesi}) - {risk.OzetNeden}");

            if (kargo.Hareketler.Count > 0)
            {
                builder.AppendLine("Hareket Geçmişi:");
                foreach (KargoHareketi hareket in kargo.Hareketler.OrderByDescending(h => h.IslemTarihi))
                {
                    builder.AppendLine($"- {hareket.IslemTarihi:dd.MM.yyyy HH:mm} | {hareket.Durum} | {hareket.Lokasyon} | {hareket.Aciklama}");
                }
            }

            return builder.ToString();
        }

        private async Task<AiYanitSonucu> GeminiIstegiGonderAsync(
            string sistemTalimati,
            string kullaniciIcerigi,
            CancellationToken cancellationToken)
        {
            string model = AppConfig.GetAiModel();
            string? apiKey = AppConfig.GetAiApiKey();

            if (string.IsNullOrWhiteSpace(apiKey))
            {
                return AiYanitSonucu.Basarisiz(
                    "Gemini API anahtarı bulunamadı. appsettings.json içindeki AiSettings:ApiKey alanını doldurun veya AKILLIKARGO_AI_API_KEY ortam değişkenini tanımlayın.",
                    model);
            }

            string endpoint = $"{BaseEndpoint}{Uri.EscapeDataString(model)}:generateContent";

            var istekGovdesi = new
            {
                system_instruction = new
                {
                    parts = new[] { new { text = sistemTalimati } }
                },
                contents = new[]
                {
                    new
                    {
                        role = "user",
                        parts = new[] { new { text = kullaniciIcerigi } }
                    }
                },
                generationConfig = new
                {
                    temperature = 0.3
                }
            };

            string jsonGovde = JsonSerializer.Serialize(istekGovdesi);

            using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, endpoint);
            request.Headers.Add("x-goog-api-key", apiKey);
            request.Content = new StringContent(jsonGovde, Encoding.UTF8, "application/json");

            try
            {
                using HttpResponseMessage response = await _httpClient.SendAsync(request, cancellationToken);
                string yanitIcerigi = await response.Content.ReadAsStringAsync(cancellationToken);

                if (!response.IsSuccessStatusCode)
                {
                    return AiYanitSonucu.Basarisiz(HttpHatasiMesajiOlustur(response.StatusCode, yanitIcerigi), model);
                }

                string? uretilenMetin = YanitMetniAyikla(yanitIcerigi);
                if (string.IsNullOrWhiteSpace(uretilenMetin))
                {
                    return AiYanitSonucu.Basarisiz("Yapay zeka servisinden boş bir yanıt döndü.", model);
                }

                return AiYanitSonucu.Basarili(uretilenMetin.Trim(), model);
            }
            catch (TaskCanceledException)
            {
                return AiYanitSonucu.Basarisiz("İstek zaman aşımına uğradı veya iptal edildi. İnternet bağlantınızı kontrol edip tekrar deneyin.", model);
            }
            catch (HttpRequestException ex)
            {
                return AiYanitSonucu.Basarisiz($"Gemini API bağlantısı kurulamadı: {ex.Message}", model);
            }
            catch (JsonException)
            {
                return AiYanitSonucu.Basarisiz("Gemini API yanıtı çözümlenemedi.", model);
            }
            catch (Exception ex)
            {
                return AiYanitSonucu.Basarisiz($"Yapay zeka işlemi sırasında beklenmeyen bir hata oluştu: {ex.Message}", model);
            }
        }

        private static string HttpHatasiMesajiOlustur(HttpStatusCode statusCode, string yanitIcerigi)
        {
            string? detayMesaj = HataMesajiAyikla(yanitIcerigi);

            string temelMesaj = statusCode switch
            {
                HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden =>
                    "API anahtarı geçersiz veya bu model için yetkisiz.",
                HttpStatusCode.TooManyRequests =>
                    "Gemini API istek limiti aşıldı. Kısa bir süre bekleyip tekrar deneyin.",
                _ =>
                    $"Gemini API hatası ({(int)statusCode})."
            };

            return string.IsNullOrWhiteSpace(detayMesaj)
                ? temelMesaj
                : $"{temelMesaj} Detay: {detayMesaj}";
        }

        private static string? HataMesajiAyikla(string yanitIcerigi)
        {
            if (string.IsNullOrWhiteSpace(yanitIcerigi))
            {
                return null;
            }

            try
            {
                using JsonDocument document = JsonDocument.Parse(yanitIcerigi);
                if (document.RootElement.TryGetProperty("error", out JsonElement errorElement) &&
                    errorElement.TryGetProperty("message", out JsonElement messageElement))
                {
                    return messageElement.GetString();
                }
            }
            catch (JsonException)
            {
                return null;
            }

            return null;
        }

        private static string? YanitMetniAyikla(string yanitIcerigi)
        {
            using JsonDocument document = JsonDocument.Parse(yanitIcerigi);
            if (!document.RootElement.TryGetProperty("candidates", out JsonElement candidates) ||
                candidates.ValueKind != JsonValueKind.Array ||
                candidates.GetArrayLength() == 0)
            {
                return null;
            }

            JsonElement ilkAday = candidates[0];
            if (!ilkAday.TryGetProperty("content", out JsonElement content) ||
                !content.TryGetProperty("parts", out JsonElement parts) ||
                parts.ValueKind != JsonValueKind.Array)
            {
                return null;
            }

            StringBuilder builder = new StringBuilder();
            foreach (JsonElement part in parts.EnumerateArray())
            {
                if (part.TryGetProperty("text", out JsonElement textElement))
                {
                    string? parca = textElement.GetString();
                    if (!string.IsNullOrEmpty(parca))
                    {
                        builder.Append(parca);
                    }
                }
            }

            return builder.ToString();
        }

        public void Dispose()
        {
            if (_httpClientSahibi)
            {
                _httpClient.Dispose();
            }
        }
    }
}
