using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EventTicketSystem.Data;
using EventTicketSystem.Models;
using QRCoder;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;

namespace EventTicketSystem.Controllers
{
    [Authorize] // Sadece giriş yapanlar bilet alabilir
    public class BiletController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public BiletController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // 1. ÖDEME SAYFASI: Kredi kartı formunu gösterir
        [HttpGet]
        public async Task<IActionResult> SatinAl(int etkinlikId)
        {
            // Veritabanından etkinliği bul
            var etkinlik = await _context.Events.FirstOrDefaultAsync(e => e.Id == etkinlikId);

            // Güvenlik kontrolleri
            if (etkinlik == null)
            {
                return NotFound("Etkinlik bulunamadı.");
            }

            if (etkinlik.Capacity <= 0)
            {
                TempData["Hata"] = "Bu etkinliğin kontenjanı dolmuştur!";
                return RedirectToAction("Index", "Home");
            }

            // View'a 'Event' modelini gönderiyoruz
            return View(etkinlik);
        }

        // 2. ÖDEME İŞLEMİ: Formdan gelen veriyi işler ve bilet keser
        [HttpPost]
        [ValidateAntiForgeryToken] // Güvenlik için şart
        public async Task<IActionResult> OdemeYap(int etkinlikId, string CardHolderName)
        {
            // Bilgileri tazele
            var etkinlik = await _context.Events.FindAsync(etkinlikId);
            var user = await _userManager.GetUserAsync(User);

            if (etkinlik == null || user == null || etkinlik.Capacity <= 0)
            {
                return BadRequest("İşlem sırasında bir hata oluştu veya kontenjan doldu.");
            }

            try
            {
                // --- 🚀 QR KOD ÜRETİMİ ---
                string biletNo = Guid.NewGuid().ToString().Substring(0, 8).ToUpper();
                string qrMetni = $"BiletNo: {biletNo} | Etkinlik: {etkinlik.Title} | Katilimci: {CardHolderName}";

                using (QRCodeGenerator qrGenerator = new QRCodeGenerator())
                using (QRCodeData qrCodeData = qrGenerator.CreateQrCode(qrMetni, QRCodeGenerator.ECCLevel.Q))
                using (PngByteQRCode qrCode = new PngByteQRCode(qrCodeData))
                {
                    byte[] qrResimByte = qrCode.GetGraphic(20);

                    // --- 🚀 BİLETİ OLUŞTUR VE KAYDET ---
                    var yeniBilet = new Ticket
                    {
                        EventId = etkinlikId,
                        UserId = user.Id,
                        CardHolderName = CardHolderName ?? "İsimsiz Katılımcı",
                        PaymentStatus = "Başarılı",
                        PaymentDate = DateTime.Now,
                        QrCodeImage = qrResimByte,
                        PurchaseDate = DateTime.Now
                    };

                    // Kapasiteyi düşür
                    etkinlik.Capacity -= 1;

                    _context.Tickets.Add(yeniBilet);
                    await _context.SaveChangesAsync();

                    // Görünümde hata almamak için biletin içindeki Event nesnesini doldur
                    yeniBilet.Event = etkinlik;

                    // Başarılı sayfasına (QR Kodlu sayfa) yönlendir
                    return View("SatinAlSonuc", yeniBilet);
                }
            }
            catch (Exception ex)
            {
                // Bir hata olursa logla veya mesaj göster
                return StatusCode(500, "Bilet oluşturulurken bir hata oluştu.");
            }
        }

        // 3. BİLETLERİM: Kullanıcının geçmiş biletlerini listeler
        public async Task<IActionResult> Biletlerim()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var biletler = await _context.Tickets
                .Include(t => t.Event) // Biletin hangi etkinliğe ait olduğunu da çek
                .Where(t => t.UserId == user.Id)
                .OrderByDescending(t => t.PurchaseDate)
                .ToListAsync();

            return View(biletler);
        }
    }
}