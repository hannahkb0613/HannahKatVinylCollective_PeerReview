// Name: Hannah Bauer
// Date: 11/30/2026
// File: Vinyl Collective MVC Prototype

namespace VinylCollective.Models
{
    public class CartItem
    {
        public int AlbumId { get; set; }
        public string Title { get; set; } = "";
        public decimal Price { get; set; }
        public int Quantity { get; set; }

        public decimal Subtotal => Price * Quantity;
    }
}