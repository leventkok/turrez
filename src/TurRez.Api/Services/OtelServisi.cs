
using TurRez.Api.Models;

namespace TurRez.Api.Services
{
    public class OtelServisi : IOtelServisi
    {
        private readonly List<Otel> _oteller = [

            new Otel{
                Id = 1,
                Ad = "Kremlin Palace",
                Sehir = "Antalya",
                Yildiz = 5,
                GecelikFiyat = 25000m
            },

            new Otel{
                Id = 2,
                Ad = "Rixos",
                Sehir = "Antalya",
                Yildiz = 5,
                GecelikFiyat = 35000m
            },

            new Otel{
                Id = 3,
                Ad = "Lara Barut Otel",
                Sehir = "Antalya",
                Yildiz = 5,
                GecelikFiyat = 20000m
            }

        ];

        public Otel Add(Otel otel)
        {
            otel.Id = _oteller.Max(o => o.Id) + 1;

            _oteller.Add(otel);
            return otel;
        }

        public bool Delete(int id)
        {
            var otel = _oteller.FirstOrDefault(o=> o.Id == id);

            if(otel is null)
            {
                return false; 
            }

            _oteller.Remove(otel);

            return true;
        }

        public List<Otel> GetAll()
        {
            return _oteller;
        }

        public Otel? GetById(int id)
        {
            var oteliBul = _oteller.FirstOrDefault(o => o.Id == id);

            if(oteliBul is null)
            {
                return null;
            }
            return oteliBul;
        }

        public bool Update(int id, Otel guncelOtel)
        {
            var otel = _oteller.FirstOrDefault(o => o.Id == id);

            if(otel is null)
            {
                return false;
            }

            otel.Ad = guncelOtel.Ad;
            otel.Sehir = guncelOtel.Sehir;
            otel.Yildiz = guncelOtel.Yildiz;
            otel.GecelikFiyat = guncelOtel.GecelikFiyat;

            return true;
        }
    }


}
