// Name: Hannah Bauer
// Date: 11/30/2026
// File: Vinyl Collective MVC Prototype

namespace VinylCollective.Models
{
    public class CatalogViewModel
    {
        public List<Album> Albums { get; set; } = new List<Album>();
        public List<Category> Categories { get; set; } = new List<Category>();
        public int SelectedCategoryId { get; set; }
    }
}