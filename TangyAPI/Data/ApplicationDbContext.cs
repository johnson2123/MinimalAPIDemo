using Microsoft.EntityFrameworkCore;
using TangyAPI.Models;

namespace TangyAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
            
        }

        public DbSet<Category> Categories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Appetizer", AddedDate = new DateTime(2026,2/23) },
                new Category { Id = 2, Name = "Dessert", AddedDate = new DateTime(2026, 2 / 25) },
                new Category { Id = 3, Name = "Entree", AddedDate = new DateTime(2026, 2 / 27) },
                new Category { Id = 4, Name = "Salad", AddedDate = new DateTime(2026, 2 / 13) },
                new Category { Id = 5, Name = "Soup", AddedDate = new DateTime(2026, 2 / 3) }
            );
        }

    }
}
