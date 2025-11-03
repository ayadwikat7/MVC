using Azure.Core;
using KShope.Data;
using KShope.Models;
using Microsoft.AspNetCore.Mvc;

namespace KShope.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CategoriesController : Controller
    {
        ApplicationDb context=new ApplicationDb();
        public IActionResult Index()
        {
            var categories = context.Categories.ToList();
            return View("Index",categories);
        }
        public IActionResult Update(Category request) {

            if (!ModelState.IsValid) { return View("edit", request); }

            var cat = context.Categories.Find(request.Id);

            cat.Name = request.Name;

            //context.Categories.Update(request);
            context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }




        public IActionResult Remove(int id)
        {
            var category = context.Categories.Find(id);
                context.Categories.Remove(category);
                context.SaveChanges();
            
            return RedirectToAction(nameof(Index));
        }
        public IActionResult Create(int id)
        {


            return View(new Category());
        }
        public IActionResult Edit(int id)
        {
            var cat = context.Categories.Find(id);

            return View(cat);
        }

        public IActionResult Store(Category category)
        {

            if (!ModelState.IsValid) { 
            return View("Create",category);
            }
            context.Add(category);
            context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
    }
}
