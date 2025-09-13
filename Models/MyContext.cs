using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace Project.Models
{
    public class MyContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=DRWESH;database=Project;trusted_connection=true;trustServerCertificate=true");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().HasData(new User { UserId = 1, FirstName = "Ahmed", LastName = "Mohamed", Email = "Ahmed@gmail.com", password="1221"});  
            modelBuilder.Entity<Product>().HasData(new Product { ProductId=1, Titel="Labtop", Price=15000, Description="color:black", ImagePath="/images/labtop.jpg", CategoryId=1});
            modelBuilder.Entity<Category>().HasData(new Category { CategoryId=1, Name="Electronics", Description="color:black"});

            base.OnModelCreating(modelBuilder);
        }
    }
}
