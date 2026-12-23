namespace AkilliKargoTakip.Services
{
    public interface IYapayZekaServisi
    {
        bool YapilandirildiMi();
        Task<AiYanitSonucu> SoruSorAsync(string kullaniciSorusu, CancellationToken cancellationToken = default);
        Task<AiYanitSonucu> GecikmeRiskAnaliziYapAsync(CancellationToken cancellationToken = default);
        Task<AiYanitSonucu> MusteriBilgilendirmeMesajiUretAsync(int kargoId, CancellationToken cancellationToken = default);
        Task<AiYanitSonucu> KargoOzetleAsync(int kargoId, CancellationToken cancellationToken = default);
    }
}
