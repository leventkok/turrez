using TurRez.Api.Data;
using TurRez.Api.Models;

namespace TurRez.Api.Services


{
    public class EfOtelServisi : IOtelServisi
    {
        private readonly TurRezDbContext _context;


        public EfOtelServisi(TurRezDbContext context)
        {
            _context = context;
        }


        public Otel Add(Otel otel)
        {
            _context.Oteller.Add(otel);
            _context.SaveChanges();
            return otel;

        }

        public bool Delete(int id)
        {
            var otel = _context.Oteller.FirstOrDefault(o => o.Id == id);

            if (otel is null)
            {
                return false;
            }

            _context.Oteller.Remove(otel);
            _context.SaveChanges();
            return true;


        }

        public List<Otel> GetAll()
        {
            return _context.Oteller.ToList();
        }

        public Otel? GetById(int id)
        {
            var otel = _context.Oteller.FirstOrDefault(o => o.Id == id);

            if (otel is null)
            {
                return null;
            }

            return otel;

        }

        public bool Update(int id, Otel guncelOtel)
        {
            var otel = _context.Oteller.FirstOrDefault(o => o.Id == id);

            if(otel is null)
            {
                return false;
            }

            otel.Ad = guncelOtel.Ad;
            otel.Sehir = guncelOtel.Sehir;
            otel.Yildiz = guncelOtel.Yildiz;
            otel.GecelikFiyat = guncelOtel.GecelikFiyat;

            _context.SaveChanges();

            return true;


        }
    }
}
