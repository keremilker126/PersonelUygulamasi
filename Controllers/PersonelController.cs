using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PersonelUygulamasi.Data;
using PersonelUygulamasi.Models;

namespace PersonelUygulamasi.Controllers;

public class PersonelController : Controller
{
    private readonly ILogger<PersonelController> _logger;
    private readonly AppDbContext _context;
    public PersonelController(ILogger<PersonelController> logger, AppDbContext context)
    {
        _logger = logger;
        _context = context;
    }
    public async Task<IActionResult> Index()
    {
        var personeller = await _context.Personeller.ToListAsync();
        return View(personeller);
    }
    [HttpGet]
    public IActionResult Ekle()
    {
        return View();
    }
    [HttpPost]
    public IActionResult Ekle(Personel personel)
    {
        if (ModelState.IsValid)
        {
            _context.Personeller.AddAsync(personel);
            _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        return View(personel);
    }
    [HttpGet]
    public async Task<IActionResult> Duzenle(int id)
    {
        var personel = await _context.Personeller.FindAsync(id);
        if (personel == null) return NotFound();
        return View(personel);
    }
    [HttpPost]
    public async Task<IActionResult> Duzenle(Personel personel)
    {
        if (ModelState.IsValid)
        {
            _context.Personeller.Update(personel);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        return View(personel);
    }
    public async Task<IActionResult> Sil(int id)
    {
        var personel = await _context.Personeller.FindAsync(id);
        if (personel == null) return NotFound();


        _context.Personeller.Remove(personel);
        await _context.SaveChangesAsync();
        return RedirectToAction("Index");

    }

    public async Task<IActionResult> Detay(int id)
    {
        var personel = await _context.Personeller.FindAsync(id);
        if (personel == null) return NotFound();
        return View(personel);
    }



}
