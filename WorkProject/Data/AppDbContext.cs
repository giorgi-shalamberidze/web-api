using Microsoft.EntityFrameworkCore;
using WorkProject.Models;

namespace WorkProject.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<BlogPost> BlogPosts { get; set; };
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>().HasData(
                new User { Username = "Admin", Password = "password123", Role = "Admin" },
                new User { Username = "user", Password = "password123", Role = "User" },
                new User { Username = "guest", Password = "password123", Role = "guest" }
                );
            modelBuilder.Entity<BlogPost>().HasData(
                new BlogPost
                {
                    Id = 1, // 👈 მნიშვნელოვანია: Seeding-ის დროს ID ხელით უნდა მივუთითოთ!
                    Title = "book1",
                    Content = "testing",
                    Author = "giorgi",
                    PublishedDateTime = DateTime.Now
                },
                new BlogPost
                {
                    Id = 2,
                    Title = "C# სწავლა",
                    Content = "testing more.",
                    Author = "system",
                    PublishedDateTime = DateTime.Now
                }
            );
        }
    }
}
 