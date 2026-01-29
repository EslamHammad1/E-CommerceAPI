namespace E_Commerce_Simple_.Data
{
    using Microsoft.EntityFrameworkCore;
    using E_Commerce_Simple_.Models;
    using E_Commerce_Simple_.Services;

    public class ApplicationDbContext : DbContext
        {
            public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
            {
            }

            public DbSet<Product> Products { get; set; }
            public DbSet<Category> Categories { get; set; }
            public DbSet<CartItem> CartItems { get; set; }
            public DbSet<Order> Orders { get; set; }
            public DbSet<OrderItem> OrderItems { get; set; }
            public DbSet<User> Users { get; set; }
            public DbSet<Wishlist> Wishlists { get; set; }



        protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                base.OnModelCreating(modelBuilder);
            var authService = new AuthService(null);
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    Username = "admin",
                    Email = "admin@techshop.com",
                    PasswordHash = authService.HashPassword("Admin@123"),
                    Role = "Admin",
                    CreatedAt = DateTime.Now,
                    IsActive = true
                });
                // Seed Categories
                modelBuilder.Entity<Category>().HasData(
                    new Category { Id = 1, Name = "Laptops", Icon = "fa-laptop", Slug = "laptops" },
                    new Category { Id = 2, Name = "Smartphones", Icon = "fa-mobile-alt", Slug = "phones" },
                    new Category { Id = 3, Name = "Audio", Icon = "fa-headphones", Slug = "headphones" },
                    new Category { Id = 4, Name = "Cameras", Icon = "fa-camera", Slug = "cameras" },
                    new Category { Id = 5, Name = "Smartwatches", Icon = "fa-clock", Slug = "watches" }
                );

                // Seed Products
                modelBuilder.Entity<Product>().HasData(
                    new Product
                    {
                        Id = 1,
                        Name = "MacBook Pro 16\"",
                        Description = "Powerful laptop for professionals",
                        Price = 2399,
                        OldPrice = 2599,
                        ImageUrl = "💻",
                        Category = "laptops",
                        Stock = 15,
                        Badge = "Hot",
                        Rating = 5,
                        CreatedAt = DateTime.Now
                    },
                    new Product
                    {
                        Id = 2,
                        Name = "iPhone 15 Pro",
                        Description = "Latest flagship smartphone",
                        Price = 999,
                        OldPrice = 1099,
                        ImageUrl = "📱",
                        Category = "phones",
                        Stock = 25,
                        Badge = "New",
                        Rating = 5,
                        CreatedAt = DateTime.Now
                    },
                    new Product
                    {
                        Id = 3,
                        Name = "Sony WH-1000XM5",
                        Description = "Premium noise-canceling headphones",
                        Price = 399,
                        OldPrice = 449,
                        ImageUrl = "🎧",
                        Category = "headphones",
                        Stock = 30,
                        Badge = "Sale",
                        Rating = 5,
                        CreatedAt = DateTime.Now
                    }
                );
            }
        }
    }
