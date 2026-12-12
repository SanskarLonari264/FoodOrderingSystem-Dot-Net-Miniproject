using FoodOrderingSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace FoodOrderingSystem.Data
{
    public class FoodOrderingDbContext : DbContext
    {
        public FoodOrderingDbContext(
            DbContextOptions<FoodOrderingDbContext> options)
            : base(options)
        {
        }

        // Users table
        public DbSet<User> Users { get; set; }

        // Menu table
        public DbSet<MenuItem> MenuItems { get; set; }

        // Orders table
        public DbSet<Order> Orders { get; set; }

        // Order Items table
        public DbSet<OrderItem> OrderItems { get; set; }

        // Bills table
        public DbSet<Bill> Bills { get; set; }

        // Special Offers table
        public DbSet<SpecialOffer> SpecialOffers { get; set; }
    }
}