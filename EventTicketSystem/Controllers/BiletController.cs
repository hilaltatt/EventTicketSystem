using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EventTicketSystem.Data;
using EventTicketSystem.Models;
using QRCoder;
using Microsoft.AspNetCore.Authorization;

namespace EventTicketSystem.Controllers
{
    // Sadece giriş yapmış kullanıcıların bilet alabilmesi için Authorize ekledik
    [Authorize]
    public class BiletController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BiletController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. Bilet Satın Alma Aksiyonu
        public IActionResult SatinAl(int etkinlikId)
        {
            var etkinlik = _context.Events.Find(etkinlikId);

            // İş Mantığı: Kapasite Kontrolü
            if (etkinlik == null || etkinlik.Capacity <= 0)
            {
                return Content("Üzgünüz, bu etkinlik için biletler tükendi!");
            }

            // QR Kod Üretme
            string biletNo = Guid.NewGuid().ToString();
            string qrMetni = $"BiletNo: {biletNo} | Etkinlik: {etkinlik.Title} | Kullanici: {User.Identity.Name}";

            QRCodeGenerator qrGenerator = new QRCodeGenerator();
            QRCodeData qrCodeData = qrGenerator.CreateQrCode(qrMetni, QRCodeGenerator.ECCLevel.Q);
            PngByteQRCode qrCode = new PngByteQRCode(qrCodeData);
            byte[] qrResimByte = qrCode.GetGraphic(20);

            // Veritabanına Kaydetme
            var yeniBilet = new Ticket
            {
                EventId = etkinlikId,
                UserId = User.Identity.Name, // ARTIK GERÇEK KULLANICI ADI KAYDEDİLİYOR
                QrCodeImage = qrResimByte,
                PurchaseDate = DateTime.Now
            };

            // Kapasiteyi Azalt
            etkinlik.Capacity -= 1;

            _context.Tickets.Add(yeniBilet);
            _context.SaveChanges();

            // İlişkili etkinlik verisini de yükleyerek sayfaya gönderiyoruz
            yeniBilet.Event = etkinlik;

            return View(yeniBilet);
        }

        // 2. Kullanıcının Kendi Biletlerini Listeleme Aksiyonu
        public IActionResult Biletlerim()
        {
            var userName = User.Identity.Name;

            // Giriş yapan kullanıcının biletlerini etkinlik bilgileriyle birlikte çekiyoruz
            var biletler = _context.Tickets
                .Include(t => t.Event) // Etkinlik detaylarını (Başlık, Tarih vb.) dahil et
                .Where(t => t.UserId == userName)
                .OrderByDescending(t => t.PurchaseDate)
                .ToList();

            return View(biletler);
        }
    }
}