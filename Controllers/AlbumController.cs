// Name: Hannah Bauer
// Date: 11/30/2026
// File: Vinyl Collective MVC Prototype

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VinylCollective.Models;

namespace VinylCollective.Controllers
{
    // Admin page for store staff to add and delete albums.
    public class AlbumController : Controller
    {
        private VinylContext context { get; set; }
        public AlbumController(VinylContext ctx)
        {
            context = ctx;
        }

        public IActionResult Index()
        {
            var albums = context.Albums
                .Include(a => a.Category)
                .OrderBy(a => a.Title)
                .ToList();
            return View(albums);
        }

        [HttpGet]
        public IActionResult Add()
        {
            var model = new AlbumViewModel();
            model.Categories = context.Categories.OrderBy(c => c.Name).ToList();
            return View(model);
        }

        [HttpPost]
        public IActionResult Add(AlbumViewModel model)
        {
            if (ModelState.IsValid)
            {
                context.Albums.Add(model.Album);
                context.SaveChanges();
                TempData["message"] = model.Album.Title + " added.";
                return RedirectToAction("Index");
            }
            else
            {
                model.Categories = context.Categories.OrderBy(c => c.Name).ToList();
                return View(model);
            }
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            Album? album = context.Albums.Find(id);
            if (album != null)
            {
                context.Albums.Remove(album);
                context.SaveChanges();
                TempData["message"] = album.Title + " deleted.";
            }
            return RedirectToAction("Index");
        }
    }
}