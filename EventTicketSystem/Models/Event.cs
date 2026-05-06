using System;
using System.ComponentModel.DataAnnotations;

namespace EventTicketSystem.Models
{
    public class Event
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        public string Description { get; set; }

        [Required]
        public DateTime Date { get; set; }

        [Required]
        public string Location { get; set; }

        public int Capacity { get; set; }

        public decimal Price { get; set; }

        // BU SATIR EKSİK OLDUĞU İÇİN HATA ALIYORSUN:
        public string? Category { get; set; }
    }
}