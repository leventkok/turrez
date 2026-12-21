namespace TurRez.Application.DTOs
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