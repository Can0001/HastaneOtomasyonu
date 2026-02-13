using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using HastaneOtomasyonu.DataAccess.Concrete.EntityFramework; // Kendi mahallesini de ekleyelim, garanti olsun.

namespace HastaneOtomasyonu.DataAccess.Concrete.EntityFramework
{
    public class HastaneContextFactory : IDesignTimeDbContextFactory<HastaneContext>
    {
        public HastaneContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<HastaneContext>();
            optionsBuilder.UseSqlServer(@"Server=.;Database=HastaneOtomasyonDb;Trusted_Connection=true;TrustServerCertificate=true");

            return new HastaneContext(optionsBuilder.Options);
        }
    }
}