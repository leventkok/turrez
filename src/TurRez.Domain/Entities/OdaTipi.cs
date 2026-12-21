using System.ComponentModel.DataAnnotations;
namespace TurRez.Domain.Entities

{
    public class OdaTipi
    {

        public int Id { get; set; }

        [StringLength(50, MinimumLength =2, ErrorMessage ="Oda tipi adı 2 ile 50 karakter arasında olmalıdır")]
        public required string Ad { get; set; }

        [Range(1, 10, ErrorMessage ="Kapasite 1 ile 10 arasında olmalıdır")]
        public int Kapasite { get; set; }

        public int OtelId { get; set; }
        public Otel? Otel { get; set; }

        public List<SezonFiyati> SezonFiyatlari { get; set; } = [];

        public List<Rezervasyon> Rezervasyonlar { get; set; } = [];

    }
}
