namespace AkilliKargoTakip.Services
{
    public class AiYanitSonucu
    {
        public bool BasariliMi { get; init; }
        public string YanitMetni { get; init; } = string.Empty;
        public string ModelAdi { get; init; } = string.Empty;
        public string? HataMesaji { get; init; }
        public DateTime OlusturmaTarihi { get; init; } = DateTime.Now;

        public static AiYanitSonucu Basarili(string yanitMetni, string modelAdi)
        {
            return new AiYanitSonucu
            {
                BasariliMi = true,
                YanitMetni = yanitMetni,
                ModelAdi = modelAdi
            };
        }

        public static AiYanitSonucu Basarisiz(string hataMesaji, string modelAdi = "")
        {
            return new AiYanitSonucu
            {
                BasariliMi = false,
                HataMesaji = hataMesaji,
                ModelAdi = modelAdi
            };
        }
    }
}
