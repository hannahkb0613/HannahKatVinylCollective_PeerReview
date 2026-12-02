// Name: Hannah Bauer
// Date: 11/30/2026
// File: Vinyl Collective MVC Prototype

using Microsoft.AspNetCore.Mvc;
using VinylCollective.Models;

namespace VinylCollective.Controllers
{
    public class HomeController : Controller
    {
        private VinylContext context { get; set; }
        public HomeController(VinylContext ctx)
        {
            context = ctx;
        }

        public IActionResult Index()
        {
            var newest = context.Albums
                .OrderByDescending(a => a.AlbumId)
                .Take(3)
                .ToList();
            return View(newest);
        }
    }
}