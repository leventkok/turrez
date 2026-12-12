using Microsoft.AspNetCore.Mvc;

using TurRez.Api.Models;
using TurRez.Api.Services;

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
    public ActionResult<List<Otel>> GetAll()
    {
        return Ok(_servis.GetAll());
    }



    [HttpGet("{id}")]
    public ActionResult<Otel> GetById(int id)
    {

        var bulunan = _servis.GetById(id);

        if (bulunan is null)
        {
            return NotFound();
        }
        return Ok(bulunan);

        
    }


    [HttpPost]
    public ActionResult<Otel> Create(Otel otel)
    {
        var eklenen = _servis.Add(otel);

        return CreatedAtAction(nameof(GetById), new { id = eklenen.Id }, eklenen);
        
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, Otel guncelOtel)
    {
        bool basarili = _servis.Update(id, guncelOtel);


        if(!basarili)
        {
            return NotFound();
        }

        
        return NoContent();


    }


    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var silinen = _servis.Delete(id);

        if(!silinen)
        {
            return NotFound();
        }

        return NoContent();
    }


}
