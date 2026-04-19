using Ekinox.API.Models;
using Microsoft.EntityFrameworkCore;

namespace Ekinox.API.Data
{
    // DbContext'ten miras alıyoruz, yani bu sınıf bir "Veritabanı Köprüsü" oluyor.
    public class EkinoxDbContext : DbContext
    {
        public EkinoxDbContext(DbContextOptions<EkinoxDbContext> options) : base(options)
        {
        }

        // İşte bu satır, "Product" modelimizi SQL'de "Products" adında bir tabloya dönüştürecek!
        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Favorite> Favorites { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<ContactMessage> ContactMessages { get; set; }

        // Aynı şekilde "Order" modelimiz de "Orders" tablosuna dönüşecek.
    }
}       