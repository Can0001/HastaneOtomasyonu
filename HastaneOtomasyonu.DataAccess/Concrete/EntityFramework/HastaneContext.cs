using Microsoft.EntityFrameworkCore;
using HastaneOtomasyonu.Entities.Concrete;

namespace HastaneOtomasyonu.DataAccess.Concrete.EntityFramework
{
    public class HastaneContext : DbContext
    {
        public HastaneContext(DbContextOptions<HastaneContext> options) : base(options)
        {
        }

        public HastaneContext()
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(@"Server=.;Database=HastaneOtomasyonDb;Trusted_Connection=true;TrustServerCertificate=true");
            }
        }

        public DbSet<Doktor> Doktorlar { get; set; }
        public DbSet<Poliklinik> Poliklinikler { get; set; }
        public DbSet<Hasta> Hastalar { get; set; }
        public DbSet<Randevu> Randevular { get; set; }

        public DbSet<Kullanici> Kullanicilar { get; set; }
    }
}