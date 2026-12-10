using Microsoft.AspNetCore.Mvc;
namespace TurRez.Api.Controllers;

using TurRez.Api.Models;
[ApiController]
[Route("api/[controller]")]
public class OtellerController : ControllerBase
{
    private static readonly List<Otel> _oteller = [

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

    [HttpGet]
    public ActionResult<List<Otel>> GetAll()
    {
        return Ok(_oteller);
    }



    [HttpGet("{id}")]
    public ActionResult<Otel> GetById(int id)
    {

        var oteliBul = _oteller.FirstOrDefault(o => o.Id == id);

        if (oteliBul is null)
        {
            return NotFound();
        }
        return Ok(oteliBul);
    }


    [HttpPost]
    public ActionResult<Otel> Create(Otel otel)
    {
        otel.Id = _oteller.Max(o => o.Id) + 1;

        _oteller.Add(otel);

        return CreatedAtAction(nameof(GetById), new { id = otel.Id }, otel);
        
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, Otel guncelOtel)
    {
        var otel = _oteller.FirstOrDefault(o => o.Id == id);

        if(otel is null)
        {
            return NotFound();
        }

        otel.Ad = guncelOtel.Ad;
        otel.Sehir = guncelOtel.Sehir;
        otel.Yildiz = guncelOtel.Yildiz;
        otel.GecelikFiyat = guncelOtel.GecelikFiyat;

        return NoContent();


    }


    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var otel = _oteller.FirstOrDefault(o => o.Id == id);

        if(otel is null)
        {
            return NotFound();
        }

        _oteller.Remove(otel);

        return NoContent();
    }


}
