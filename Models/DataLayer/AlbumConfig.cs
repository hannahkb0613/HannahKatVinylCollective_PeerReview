// Name: Hannah Bauer
// Date: 11/30/2026
// File: Vinyl Collective MVC Prototype

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace VinylCollective.Models
{
    public class AlbumConfig : IEntityTypeConfiguration<Album>
    {
        public void Configure(EntityTypeBuilder<Album> entity)
        {
            entity.HasOne(a => a.Category)
                .WithMany(c => c.Albums)
                .HasForeignKey(a => a.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasData(
                new Album { AlbumId = 1, Title = "Ghibli Jazz Live: All That Jazz", Price = 148.99m, CategoryId = 3, ImageUrl = "/images/store/image1.png" },
                new Album { AlbumId = 2, Title = "Eternal Sunshine Deluxe 2LP", Price = 34.99m, CategoryId = 1, ImageUrl = "/images/store/image2.png" },
                new Album { AlbumId = 3, Title = "Coldplay Music of the Spheres", Price = 89.99m, CategoryId = 4, ImageUrl = "/images/store/image5.png" },
                new Album { AlbumId = 4, Title = "Yellow Submarine LP", Price = 89.99m, CategoryId = 4, ImageUrl = "/images/store/image6.png" },
                new Album { AlbumId = 5, Title = "Brat", Price = 599.00m, CategoryId = 5, ImageUrl = "/images/store/image9.png" },
                new Album { AlbumId = 6, Title = "SZA SOS Deluxe Edition", Price = 79.99m, CategoryId = 4, ImageUrl = "/images/store/image14.png" }
            );
        }
    }
}