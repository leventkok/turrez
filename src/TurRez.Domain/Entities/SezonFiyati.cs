using System.ComponentModel.DataAnnotations;
namespace TurRez.Domain.Entities

{
    public class SezonFiyati
    {
        public int Id { get; set; }
        public DateOnly Baslangic { get; set; }
        public DateOnly Bitis { get; set; }

        [Range(1, 1_000_000, ErrorMessage ="Fiyat 1 ile 1.000.000 arasında olmalıdır")]
        public decimal GecelikFiyat { get; set; }

        public int OdaTipiId { get; set; }

        public OdaTipi? OdaTipi { get; set; }
    }
}
