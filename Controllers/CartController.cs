// Name: Hannah Bauer
// Date: 11/30/2026
// File: Vinyl Collective MVC Prototype

using Microsoft.AspNetCore.Mvc;
using VinylCollective.Models;

namespace VinylCollective.Controllers
{
    public class CartController : Controller
    {
        private VinylContext context { get; set; }
        public CartController(VinylContext ctx)
        {
            context = ctx;
        }

        public IActionResult Index()
        {
            var cart = new Cart(HttpContext.Session);
            return View(cart);
        }

        [HttpPost]
        public IActionResult Add(int id)
        {
            Album? album = context.Albums.Find(id);
            if (album != null)
            {
                var cart = new Cart(HttpContext.Session);
                cart.Add(album);
                TempData["message"] = album.Title + " added to your cart.";
            }
            return RedirectToAction("Index", "Catalog");
        }

        [HttpPost]
        public IActionResult Remove(int id)
        {
            var cart = new Cart(HttpContext.Session);
            cart.Remove(id);
            TempData["message"] = "Item removed.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Clear()
        {
            var cart = new Cart(HttpContext.Session);
            cart.Clear();
            TempData["message"] = "Cart cleared.";
            return RedirectToAction("Index");
        }
    }
}