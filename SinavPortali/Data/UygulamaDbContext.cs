using Microsoft.EntityFrameworkCore;
using SinavPortali.Models;

namespace SinavPortali.Data
{
    // DbContext: Entity Framework'ün veritabanı ile konuşan sınıfı.
    public class UygulamaDbContext : DbContext
    {
        // Ayarlar (connection string) Program.cs'den buraya gelir
        public UygulamaDbContext(DbContextOptions<UygulamaDbContext> options) : base(options)
        {
        }

        // Her DbSet veritabanında bir tabloya karşılık gelir
        public DbSet<Yonetici> Yoneticiler { get; set; }
        public DbSet<Sinav> Sinavlar { get; set; }
        public DbSet<Soru> Sorular { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Aynı kullanıcı adı iki kez kaydedilemesin
            modelBuilder.Entity<Yonetici>().HasIndex(y => y.KullaniciAdi).IsUnique();
        }
    }
}
