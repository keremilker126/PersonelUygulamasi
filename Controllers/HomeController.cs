using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PersonelUygulamasi.Models;

namespace PersonelUygulamasi.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
     public IActionResult Hakkinda()
    {
        return View();
    }

}
