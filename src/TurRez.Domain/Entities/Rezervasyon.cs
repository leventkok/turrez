using System.ComponentModel.DataAnnotations;
namespace TurRez.Domain.Entities

{
    public class Rezervasyon
    {
        public int Id { get; set; }
        public DateOnly GirisTarihi { get; set; }
        public DateOnly CikisTarihi { get; set; }

        [Range(1, 10, ErrorMessage ="Kişi sayısı 1 ile 10 kişi arasında olmalıdır")]
        public int KisiSayisi { get; set; }

        public int OdaTipiId { get; set; }

        public OdaTipi? OdaTipi { get; set; }
    }
}
