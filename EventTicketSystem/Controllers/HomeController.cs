using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using EventTicketSystem.Models;
using EventTicketSystem.Data; // DbContext için gerekli
using Microsoft.AspNetCore.Authorization; // Yetkilendirme için

namespace EventTicketSystem.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly ApplicationDbContext _context; // Veritabaný baðlantýsý eklendi

    public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
    {
        _logger = logger;
        _context = context;
    }

    public IActionResult Index()
    {
        return View();
    }

    // --- YÜZLÜK DOKUNUÞ: ADMIN DASHBOARD ---
    [Authorize] // Sadece giriþ yapanlar görebilsin
    public IActionResult Dashboard()
    {
        // 1. Toplam Bilet Sayýsý
        var toplamBilet = _context.Tickets.Count();

        // 2. Toplam Etkinlik Sayýsý
        var toplamEtkinlik = _context.Events.Count();

        // 3. Toplam Ciro Hesaplama (Biletler ile Etkinlik Fiyatlarýný birleþtiriyoruz)
        var toplamCiro = _context.Tickets
            .Join(_context.Events,
                t => t.EventId,
                e => e.Id,
                (t, e) => e.Price)
            .Sum();

        // Verileri View'a taþýmak için ViewBag kullanýyoruz
        ViewBag.ToplamBilet = toplamBilet;
        ViewBag.ToplamEtkinlik = toplamEtkinlik;
        ViewBag.ToplamCiro = toplamCiro;

        // 4. En Popüler 5 Etkinliði Getir (Bilet satýþý en yüksek olanlar)
        var populerEtkinlikler = _context.Events
            .OrderByDescending(e => _context.Tickets.Count(t => t.EventId == e.Id))
            .Take(5)
            .ToList();

        return View(populerEtkinlikler);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}