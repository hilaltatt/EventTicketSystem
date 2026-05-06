using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using EventTicketSystem.Data;

var builder = WebApplication.CreateBuilder(args);

// 1. Veritabanı Bağlantısı (SQL Server)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// 2. Kimlik ve Rol Yönetimi (Identity & Roles)
// .AddRoles<IdentityRole>() eklendi; bu sayede rütbe sistemi aktif hale gelir.
builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = false)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages(); // Kayıt sayfaları (Identity) için şart

var app = builder.Build();

// 3. HTTP İstek Hattı (Middleware) Yapılandırması
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Önce Authentication (Oturum), sonra Authorization (Yetki) gelmeli.
app.UseAuthentication();
app.UseAuthorization();

// --- 🚀 4. SEED DATA & MIGRATION TETİKLEYİCİ ---
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();

        // Veritabanı yoksa oluşturur, varsa eksik tabloları (Migration) tamamlar.
        if (context.Database.GetPendingMigrations().Any())
        {
            context.Database.Migrate();
        }

        // Rollerin (Admin/User) veritabanına eklenmesini sağlar.
        await SeedData.Initialize(services);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Uygulama başlatılırken veritabanı hatası oluştu!");
    }
}
// --------------------------------------------------

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();

app.Run();