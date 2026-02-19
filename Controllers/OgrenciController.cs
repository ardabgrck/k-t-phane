using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using kutuphane1.Models;

namespace kutuphane1.Controllers;

public class OgrenciController : Controller
{
    public IActionResult Index()
    {
        if (Veritabani.Ogrenciler.Count == 0)
        {
            List<Ogrenci> ogrenciler = new List<Ogrenci>
        {
            new Ogrenci { Id = 1, Ad = "Ahmet", Soyad = "Yılmaz", Sinif = "10-A" },
            new Ogrenci { Id = 2, Ad = "Ayşe", Soyad = "Demir", Sinif = "11-B" },
            new Ogrenci { Id = 3, Ad = "Mehmet", Soyad = "Kara", Sinif = "12-C" },
            new Ogrenci { Id = 4, Ad = "Fatma", Soyad = "Çelik", Sinif = "10-D" },
            new Ogrenci { Id = 5, Ad = "Ali", Soyad = "Öztürk", Sinif = "11-E" }
        };
        
        Veritabani.Ogrenciler.AddRange(ogrenciler);
        }
        
        
        return View(Veritabani.Ogrenciler);
    }

    [HttpGet]
    public IActionResult Ekle()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Ekle(Ogrenci ogrenci)
    {
        Veritabani.Ogrenciler.Add(ogrenci);
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult Sil(int id)
    {
        var ogrenci = Veritabani.Ogrenciler.FirstOrDefault(o => o.Id == id);
        if (ogrenci != null)
        {
            Veritabani.Ogrenciler.Remove(ogrenci);
        }
        return RedirectToAction("Index");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
