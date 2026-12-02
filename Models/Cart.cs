// Name: Hannah Bauer
// Date: 11/30/2026
// File: Vinyl Collective MVC Prototype

using System.Text.Json;

namespace VinylCollective.Models
{
    public class Cart
    {
        private const string CartKey = "cart";
        private ISession session { get; set; }

        public List<CartItem> Items { get; private set; }

        public Cart(ISession sess)
        {
            session = sess;
            string? json = session.GetString(CartKey);
            Items = (json == null)
                ? new List<CartItem>()
                : JsonSerializer.Deserialize<List<CartItem>>(json) ?? new List<CartItem>();
        }

        public int Count => Items.Sum(i => i.Quantity);
        public decimal Total => Items.Sum(i => i.Subtotal);

        public void Add(Album album)
        {
            CartItem? item = Items.FirstOrDefault(i => i.AlbumId == album.AlbumId);
            if (item == null)
            {
                Items.Add(new CartItem
                {
                    AlbumId = album.AlbumId,
                    Title = album.Title ?? "",
                    Price = album.Price ?? 0,
                    Quantity = 1
                });
            }
            else
            {
                item.Quantity++;
            }
            Save();
        }

        public void Remove(int albumId)
        {
            Items.RemoveAll(i => i.AlbumId == albumId);
            Save();
        }

        public void Clear()
        {
            Items.Clear();
            Save();
        }

        private void Save()
        {
            session.SetString(CartKey, JsonSerializer.Serialize(Items));
        }
    }
}
