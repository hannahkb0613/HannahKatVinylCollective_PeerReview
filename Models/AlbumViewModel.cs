// Name: Hannah Bauer
// Date: 11/30/2026
// File: Vinyl Collective MVC Prototype

namespace VinylCollective.Models
{
    public class AlbumViewModel
    {
        public Album Album { get; set; } = new Album();
        public List<Category> Categories { get; set; } = new List<Category>();
    }
}