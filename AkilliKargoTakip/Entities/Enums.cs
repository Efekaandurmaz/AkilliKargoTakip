namespace AkilliKargoTakip.Entities
{
    /// <summary>
    /// Bir kargonun yaşam döngüsündeki güncel durumunu temsil eder.
    /// </summary>
    public enum KargoDurumu
    {
        Hazirlaniyor = 0,
        Subede = 1,
        Yolda = 2,
        Dagitimda = 3,
        TeslimEdildi = 4,
        Gecikmede = 5,
        IptalEdildi = 6
    }

    /// <summary>
    /// Bir kuryenin çalışma/müsaitlik durumunu temsil eder.
    /// </summary>
    public enum KuryeDurumu
    {
        Musait = 0,
        Dagitimda = 1,
        Izinli = 2,
        Pasif = 3
    }

    /// <summary>
    /// Sistemde desteklenen kargo hizmet türlerini temsil eder.
    /// </summary>
    public enum KargoTuru
    {
        Standart = 0,
        Hizli = 1,
        Hassas = 2
    }
}
