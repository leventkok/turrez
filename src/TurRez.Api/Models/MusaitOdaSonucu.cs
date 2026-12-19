namespace TurRez.Api.Models
{
    public record MusaitOdaSonucu(
        int OdaTipiId,
        string OtelAdi,
        string Sehir,
        string OdaTipiAdi,
        int Kapasite,
        int GeceSayisi,
        decimal ToplamFiyat);
}