using Microsoft.EntityFrameworkCore;
using RESTfulAPI.Models;

namespace RESTfulAPI
{
    public class StokTakip : DbContext
    {
        public StokTakip(DbContextOptions<StokTakip> options) : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
    }
}
