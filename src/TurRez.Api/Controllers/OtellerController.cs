using Microsoft.AspNetCore.Mvc;
using TurRez.Application.DTOs;
using TurRez.Application.Interfaces;
using TurRez.Domain.Entities;


namespace TurRez.Api.Controllers;




[ApiController]
[Route("api/[controller]")]
public class OtellerController : ControllerBase
{
    private readonly IOtelServisi _servis;

    public OtellerController(IOtelServisi servis)
    {
        _servis = servis;
    }



    [HttpGet]
    public  async Task<ActionResult<List<Otel>>> GetAll()
    {
        return Ok(await _servis.GetAllAsync());
    }



    [HttpGet("{id}")]
    public async Task<ActionResult<Otel>> GetById(int id)
    {

        var bulunan = await _servis.GetByIdAsync(id);

        if (bulunan is null)
        {
            return NotFound();
        }
        return Ok(bulunan);

        
    }


    [HttpPost]
    public async Task<ActionResult<Otel>> Create(Otel otel)
    {
        var eklenen = await _servis.AddAsync(otel);

        return CreatedAtAction(nameof(GetById), new { id = eklenen.Id }, eklenen);
        
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Otel guncelOtel)
    {
        bool basarili = await _servis.UpdateAsync(id, guncelOtel);


        if(!basarili)
        {
            return NotFound();
        }

        
        return NoContent();


    }


    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var silinen = await _servis.DeleteAsync(id);

        if(!silinen)
        {
            return NotFound();
        }

        return NoContent();
    }


    [HttpGet("musaitlik")]
    public async Task<ActionResult<List<OdaTipi>>> Musaitlik(DateOnly giris, DateOnly cikis, int kisi)
    {
        var oteller = await _servis.MusaitOdaTipleriniGetirAsync(giris, cikis, kisi);

        return Ok(oteller);
    }

}
