// Name: Hannah Bauer
// Date: 11/30/2026
// File: Vinyl Collective MVC Prototype

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VinylCollective.Models;

namespace VinylCollective.Controllers
{
    public class CatalogController : Controller
    {
        private VinylContext context { get; set; }
        public CatalogController(VinylContext ctx)
        {
            context = ctx;
        }
        public IActionResult Index(int id = 0)
        {
            var model = new CatalogViewModel();
            model.Categories = context.Categories.OrderBy(c => c.Name).ToList();
            model.SelectedCategoryId = id;

            IQueryable<Album> query = context.Albums.Include(a => a.Category);
            if (id > 0)
            {
                query = query.Where(a => a.CategoryId == id);
            }
            model.Albums = query.OrderBy(a => a.Title).ToList();

            return View(model);
        }
    }
}