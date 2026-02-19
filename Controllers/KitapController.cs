using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using kutuphane1.Models;

namespace kutuphane1.Controllers;

public class KitapController : Controller
{
    public IActionResult Index()
    {
        
        if (Veritabani.Kitaplar.Count == 0)
        {
            List<Kitap> kitaplar = new List<Kitap>
            {
                new Kitap { Id = 1, Ad = "Suç ve Ceza", Yazar = "Fyodor Dostoyevski", Kategori = 1, SayfaSayisi = "200" },
                new Kitap { Id = 2, Ad = "Karamazov Kardeşler", Yazar = "Fyodor Dostoyevski", Kategori = 2, SayfaSayisi = "300" },
                new Kitap { Id = 3, Ad = "Beyaz Diş", Yazar = "Jack London", Kategori = 3, SayfaSayisi = "400" },
                new Kitap { Id = 4, Ad = "Sefiller", Yazar = "Victor Hugo", Kategori = 4, SayfaSayisi = "500" },
                new Kitap { Id = 5, Ad = "Savaş ve Barış", Yazar = "Lev Tolstoy", Kategori = 5, SayfaSayisi = "600" }
            };

            Veritabani.Kitaplar.AddRange(kitaplar);
        }

        return View(Veritabani.Kitaplar);
    }


    [HttpGet]
    public IActionResult Ekle()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Ekle(Kitap kitap)
    {
        Veritabani.Kitaplar.Add(kitap);
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult Sil(int id)
    {
        var kitap = Veritabani.Kitaplar.FirstOrDefault(k => k.Id == id);
        if (kitap != null)
        {
            Veritabani.Kitaplar.Remove(kitap);
        }
        return RedirectToAction("Index");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
