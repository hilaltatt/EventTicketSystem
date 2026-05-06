using System.ComponentModel.DataAnnotations;

namespace EventTicketSystem.Models
{
    public class Ticket
    {
        public int Id { get; set; }
        public int EventId { get; set; }
        public string UserId { get; set; }

        // Görseldeki VARBINARY(MAX) karşılığı burasıdır:
        public byte[] QrCodeImage { get; set; }

        public DateTime PurchaseDate { get; set; } = DateTime.Now;

        // İlişki
        public virtual Event Event { get; set; }
    }
}