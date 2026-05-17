using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventTicketSystem.Models
{
    public class Ticket
    {
        public int Id { get; set; }

        // İlişkili Etkinlik ID'si
        public int EventId { get; set; }

        // Satın Alan Kullanıcı ID'si (IdentityUser ID'si string tutulur)
        public string UserId { get; set; }

        // --- 💳 ÖDEME BİLGİLERİ ---
        [Required]
        [Display(Name = "Kart Sahibi")]
        public string CardHolderName { get; set; }

        [Display(Name = "Ödeme Durumu")]
        public string PaymentStatus { get; set; } = "Başarılı";

        [Display(Name = "Ödeme Tarihi")]
        public DateTime PaymentDate { get; set; } = DateTime.Now;
        // --------------------------

        // QR Kod (Veritabanında VARBINARY(MAX) olarak tutulur)
        public byte[] QrCodeImage { get; set; }

        // Biletin oluşturulma tarihi
        public DateTime PurchaseDate { get; set; } = DateTime.Now;

        // --- NAVIGATION PROPERTIES (İlişkiler) ---
        // virtual kullanmamız Lazy Loading (ihtiyaç anında yükleme) sağlar
        public virtual Event Event { get; set; }
    }
}