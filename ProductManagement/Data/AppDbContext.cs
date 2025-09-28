using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using ProductManagement.Models.Concrete;

namespace ProductManagement.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        //veritabanına set edeceğim modelleri buraya tanıtmam gerekir.
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }

        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    optionsBuilder.ConfigureWarnings(warnings => warnings.Ignore(RelationalEventId.PendingModelChangesWarning));
        //}
    }
}
//code first yaklaşımı: Burda yaptığımız her şey code first yaklaşımıdır. modelleri ve configurasyonları yazdıktan sonra veritabanına hazır tablolar göndermek code first yaklaşımına girer. tam tersi ise veritabanında tabloları oluşturup tersine güncelleme yapılabilir buna da data first.