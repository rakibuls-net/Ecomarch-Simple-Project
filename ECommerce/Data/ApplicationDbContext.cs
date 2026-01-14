using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ECommerce.Models;

namespace ECommerce.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<ECommerce.Models.User> User { get; set; } = default!;
        public DbSet<ECommerce.Models.Category> Category { get; set; } = default!;
        public DbSet<ECommerce.Models.Product> Product { get; set; } = default!;
        public DbSet<Cart> Cart { get; set; } = default!;
        public DbSet<ECommerce.Models.CartItem> CartItem { get; set; } = default!;
        public DbSet<ECommerce.Models.Order> Order { get; set; } = default!;
        public DbSet<ECommerce.Models.OrderItem> OrderItem { get; set; } = default!;
        public DbSet<ECommerce.Models.Payment> Payment { get; set; } = default!;
    }
}
