// Name: Hannah Bauer
// Date: 11/30/2026
// File: Vinyl Collective MVC Prototype

using System.ComponentModel.DataAnnotations;

namespace VinylCollective.Models
{
    public class Category
    {
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Please enter a category name.")]
        public string? Name { get; set; }

        public ICollection<Album> Albums { get; set; } = new List<Album>();
    }
}