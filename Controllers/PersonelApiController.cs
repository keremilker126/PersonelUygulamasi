using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PersonelUygulamasi.Data;
using PersonelUygulamasi.Models;

namespace PersonelUygulamasi.Controllers;

[ApiController]
[Route("api/PersonelApi")]
public class PersonelApiController : ControllerBase
{
    private readonly AppDbContext _context;

    public PersonelApiController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/personel
    [HttpGet]
    public async Task<ActionResult<IEnumerable<PersonelDto>>> GetPersoneller()
    {
        return await _context.Personeller
            .Select(p => new PersonelDto
            {
                Id = p.Id,
                Ad = p.Ad,
                Soyad = p.Soyad,
                Departman = p.Departman,
                Maas = p.Maas
            }).ToListAsync();
    }

    // GET: api/personel/5
    [HttpGet("{id}")]
    public async Task<ActionResult<PersonelDto>> GetPersonel(int id)
    {
        var personel = await _context.Personeller.FindAsync(id);
        if (personel == null) return NotFound();

        return new PersonelDto
        {
            Id = personel.Id,
            Ad = personel.Ad,
            Soyad = personel.Soyad,
            Departman = personel.Departman,
            Maas = personel.Maas
        };
    }

    // POST: api/personel
    [HttpPost]
    public async Task<ActionResult<PersonelDto>> PostPersonel(PersonelDto dto)
    {
        var personel = new Personel
        {
            Ad = dto.Ad,
            Soyad = dto.Soyad,
            Departman = dto.Departman,
            Maas = dto.Maas
        };

        _context.Personeller.Add(personel);
        await _context.SaveChangesAsync();

        dto.Id = personel.Id;
        return CreatedAtAction(nameof(GetPersonel), new { id = personel.Id }, dto);
    }

    // PUT: api/personel/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutPersonel(int id, PersonelDto dto)
    {
        var personel = await _context.Personeller.FindAsync(id);
        if (personel == null) return NotFound();

        personel.Ad = dto.Ad;
        personel.Soyad = dto.Soyad;
        personel.Departman = dto.Departman;
        personel.Maas = dto.Maas;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    // DELETE: api/personel/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePersonel(int id)
    {
        var personel = await _context.Personeller.FindAsync(id);
        if (personel == null) return NotFound();

        _context.Personeller.Remove(personel);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}