using Microsoft.EntityFrameworkCore;
using ECommerceApp.Domain.Entities;
using ECommerceApp.Domain.Entities.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using ECommerceApp.Domain.Entities.Cart;

namespace ECommerceApp.Infrastructure.Data
{
    public class AppDbContext(DbContextOptions options) : IdentityDbContext<AppUser>(options)
    {
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }

        public DbSet<RefreshToken> RefreshToken { get; set; }

        public DbSet<PaymentMethod> PaymentMethods { get; set; }

        public DbSet<Archive> CheckoutArchives { get; set; }



        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<IdentityRole>()
                .HasData(
                new IdentityRole
                {
                    Id = "1a2b3c4d-5e6f-7g8h-9i0j-1k2l3m4n5o6p",
                    Name = "Admin",
                    NormalizedName = "ADMIN",
                    ConcurrencyStamp = "aa2f58c6-671d-4188-9810-54ee55991222"

                },
                new IdentityRole
                {
                    Id = "2b3c4d5e-6f7g-8h9i-0j1k-2l3m4n5o6p7q",
                    Name = "User",
                    NormalizedName = "USER",
                    ConcurrencyStamp = "fb58480a-f7f4-455f-864d-db6eef317f51"

                });

            builder.Entity<PaymentMethod>()
                .HasData(
                new PaymentMethod
                {
                    Id = new Guid("3fa85f64-5717-4562-b3fc-2c963f66afa6"),
                    Name = "Credit Card",

                });
        }

    }
}
