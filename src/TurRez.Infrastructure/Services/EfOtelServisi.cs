using Microsoft.EntityFrameworkCore;
using TurRez.Application.DTOs;
using TurRez.Application.Interfaces;
using TurRez.Domain.Entities;
using TurRez.Infrastructure.Persistence;    

namespace TurRez.Infrastructure.Services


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

            if (otel is null)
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


        public async Task<List<MusaitOdaSonucu>> MusaitOdaTipleriniGetirAsync(DateOnly giris, DateOnly cikis, int kisisayisi)
        {
            var odaTipleri = await _context.OdaTipleri
                .Where(o => o.Kapasite >= kisisayisi)
                .Where(o => !o.Rezervasyonlar.Any(r => r.GirisTarihi < cikis && r.CikisTarihi > giris))
                .Include(y => y.Otel)
                .Include(y => y.SezonFiyatlari)
                .ToListAsync();


            var sonuclar = new List<MusaitOdaSonucu>();

            foreach(var odaTipi in odaTipleri)
            {

                var toplamFiyat = ToplamFiyatHesapla(odaTipi.SezonFiyatlari, giris, cikis);

                if(toplamFiyat is null)
                {
                    continue;
                }

                var kart = new MusaitOdaSonucu(
                        OdaTipiId: odaTipi.Id,
                        OtelAdi: odaTipi.Otel!.Ad,
                        Sehir: odaTipi.Otel.Sehir,
                        OdaTipiAdi: odaTipi.Ad,
                        Kapasite: odaTipi.Kapasite,
                        GeceSayisi: cikis.DayNumber - giris.DayNumber,
                        ToplamFiyat: toplamFiyat.Value
                    );

                sonuclar.Add(kart);
            }
            return sonuclar;
        }



        private static decimal? ToplamFiyatHesapla(List<SezonFiyati>sezonFiyatlari, DateOnly giris, DateOnly cikis)
        {
            decimal toplam = 0;

            for(var gece = giris; gece < cikis; gece = gece.AddDays(1))
            {
                var sezonFiyati = sezonFiyatlari.FirstOrDefault(t => t.Baslangic <= gece && gece <= t.Bitis);

                if (sezonFiyati is null)
                {
                    return null;
                }

                toplam += sezonFiyati.GecelikFiyat;

                
            }

            return toplam;
        }

    }
}
