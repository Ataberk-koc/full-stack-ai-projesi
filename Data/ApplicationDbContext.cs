using KonusarakOgrenBackend.Models;
using Microsoft.EntityFrameworkCore;
namespace KonusarakOgrenBackend.Data
{
    // DbContext sınıfından kalıtım alarak veritabanı bağlamını tanımlarız
    public class ApplicationDbContext : DbContext
    {
        // Bağlantı seçeneklerini yapılandırıcı metot (constructor) ile alır
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Veritabanındaki Users tablosunu temsil eder
        public DbSet<User> Users { get; set; }
        
        // Veritabanındaki Messages tablosunu temsil eder
        public DbSet<Message> Messages { get; set; }
    }
}