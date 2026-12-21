namespace AracKiralamaAPI.Models
{
    public enum FuelType
    {
        Benzin = 0,
        Dizel = 1,
        LPG = 2,
        Hibrit = 3,
        Elektrik = 4
    }

    public enum TransmissionType
    {
        Manuel = 0,
        Otomatik = 1
    }

    public enum ReservationStatus
    {
        Beklemede = 0,
        Onaylandi = 1,
        Kirada = 2,
        Tamamlandi = 3,
        IptalEdildi = 4,
        Reddedildi = 5
    }
}
