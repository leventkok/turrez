using Microsoft.EntityFrameworkCore;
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


        public async Task<Otel> AddAsync(Otel otel)
        {
            _context.Oteller.Add(otel);
            await _context.SaveChangesAsync();
            return otel;

        }

        public async Task<bool> DeleteAsync(int id)
        {
            var otel = await _context.Oteller.FirstOrDefaultAsync(o => o.Id == id);

            if (otel is null)
            {
                return false;
            }

            _context.Oteller.Remove(otel);
            await _context.SaveChangesAsync();
            return true;


        }

        public async Task<List<Otel>> GetAllAsync()
        {
            var oteller = await _context.Oteller
                .Include(y => y.OdaTipleri)
                .ToListAsync();

            return oteller;
        }

        public async Task<Otel?> GetByIdAsync(int id)
        {
            var otel = await _context.Oteller.Include(y => y.OdaTipleri)
                .ThenInclude(k => k.SezonFiyatlari)
                .FirstOrDefaultAsync(y => y.Id == id);

            
            return otel;

        }

        public async Task<bool> UpdateAsync(int id, Otel guncelOtel)
        {
            var otel = await _context.Oteller.FirstOrDefaultAsync(o => o.Id == id);

            if(otel is null)
            {
                return false;
            }

            otel.Ad = guncelOtel.Ad;
            otel.Sehir = guncelOtel.Sehir;
            otel.Yildiz = guncelOtel.Yildiz;
            otel.GecelikFiyat = guncelOtel.GecelikFiyat;

            await _context.SaveChangesAsync();

            return true;


        }
    }
}
