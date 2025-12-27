using Microsoft.EntityFrameworkCore;
using PointOfSale_be.Models;

namespace PointOfSale_be
{
    public class Context: DbContext
    {
        public Context(DbContextOptions<Context> options): base(options) { }

        public DbSet<Brand> Brands { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Color> Colors { get; set; }
        public DbSet<DetailSale> DetailSales { get; set; }
        public DbSet<Fit> Fits { get; set; }
        public DbSet<Material> Materials { get; set; }
        public DbSet<PaymentMethod> PaymentMethods { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Sale> Sales { get; set; }
        public DbSet<VariantProduct> VariantProducts { get; set; }
    }
}
