using TurRez.Application.DTOs;
using TurRez.Domain.Entities;
namespace TurRez.Application.Interfaces
{

    public interface IOtelServisi
    {
        Task<List<Otel>> GetAllAsync();
        Task<Otel?>GetByIdAsync(int id);

        Task<Otel> AddAsync(Otel otel);

        Task<bool> UpdateAsync(int id, Otel guncelOtel);

        Task<bool> DeleteAsync(int id);


        Task<List<MusaitOdaSonucu>> MusaitOdaTipleriniGetirAsync(DateOnly giris, DateOnly cikis, int kisiSayisi);

    }
}
