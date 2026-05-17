using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventTicketSystem.Models
{
    public class Event
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Etkinlik adı zorunludur.")]
        [StringLength(100)]
        [Display(Name = "Etkinlik Başlığı")]
        public string Title { get; set; }

        [Display(Name = "Açıklama")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Etkinlik tarihi zorunludur.")]
        [Display(Name = "Tarih ve Saat")]
        public DateTime Date { get; set; }

        [Required(ErrorMessage = "Konum bilgisi zorunludur.")]
        [Display(Name = "Şehir / Mekan")]
        public string Location { get; set; }

        [Required(ErrorMessage = "Kapasite belirtilmelidir.")]
        [Range(0, 10000, ErrorMessage = "Kapasite 0 ile 10.000 arasında olmalıdır.")]
        [Display(Name = "Kapasite")]
        public int Capacity { get; set; }

        [Required(ErrorMessage = "Fiyat belirtilmelidir.")]
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Bilet Fiyatı")]
        public decimal Price { get; set; }

        // --- 🚀 KRİTİK EKLEME: Kategori Filtreleme İçin ---
        [Required(ErrorMessage = "Lütfen bir kategori seçiniz.")]
        [Display(Name = "Kategori")]
        public string Category { get; set; }
    }
}