// Name: Hannah Bauer
// Date: 11/30/2026
// File: Vinyl Collective MVC Prototype

using Microsoft.EntityFrameworkCore;

namespace VinylCollective.Models
{
    public class VinylContext : DbContext
    {
        public VinylContext(DbContextOptions<VinylContext> options)
            : base(options)
        { }

        public DbSet<Album> Albums { get; set; } = null!;
        public DbSet<Category> Categories { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, Name = "Vinyl Albums" },
                new Category { CategoryId = 2, Name = "Second Hand" },
                new Category { CategoryId = 3, Name = "Antique" },
                new Category { CategoryId = 4, Name = "Exclusive" },
                new Category { CategoryId = 5, Name = "Signed" }
            );

            modelBuilder.ApplyConfiguration(new AlbumConfig());
        }
    }
}