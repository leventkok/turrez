using TurRez.Api.Models;

namespace TurRez.Api.Services
{

    public interface IOtelServisi
    {
        List<Otel> GetAll();
        Otel? GetById(int id);

        Otel Add(Otel otel);

        bool Update(int id, Otel guncelOtel);

        bool Delete(int id);




    }
}
