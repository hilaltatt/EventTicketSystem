using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using EventTicketSystem.Models;

namespace EventTicketSystem.Data;

public class ApplicationDbContext : IdentityDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    // SQL Server'da tablo olarak oluşturulacak sınıflar
    public DbSet<Event> Events { get; set; }
    public DbSet<Ticket> Tickets { get; set; }

    // --- 🚀 MODEL YAPILANDIRMASI (Decimal Hatası Çözümü) ---
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Event tablosundaki Price sütununun veritabanı tipini belirliyoruz.
        // Bu satır sayesinde "No store type was specified" uyarısından kurtulursun.
        builder.Entity<Event>()
            .Property(e => e.Price)
            .HasColumnType("decimal(18,2)");
    }
}