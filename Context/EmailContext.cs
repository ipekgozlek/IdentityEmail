
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using IdentityEmail.Entities;
using Microsoft.EntityFrameworkCore;

namespace IdentityEmail.Context
{
    public class EmailContext : IdentityDbContext<AppUser>
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.\\SQLEXPRESS;initial catalog=IdentityEmailDbNight;integrated security=true;trust server certificate=true");
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Message> Messages { get; set; }


        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "İş" },
                new Category { CategoryId = 2, CategoryName = "Kişisel" },
                new Category { CategoryId = 3, CategoryName = "Önemli" },
                new Category { CategoryId = 4, CategoryName = "Eğitim" },
                new Category { CategoryId = 5, CategoryName = "Finans" },
                new Category { CategoryId = 6, CategoryName = "Diğer" }
                );
        }
    }
}