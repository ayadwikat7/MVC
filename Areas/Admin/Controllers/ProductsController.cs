using Azure.Core;
using KShope.Data;
using KShope.Models;
using KShope.ViweModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Migrations;
using static System.Net.Mime.MediaTypeNames;

namespace KShope.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductsController : Controller
    {
        ApplicationDb context = new ApplicationDb();
        public IActionResult Index()
        {
            var products = context.Products.ToList();
            var productsVm = new List<ProductsViweModels>();
            foreach(var i in products)
            {
                var vm = new ProductsViweModels()
                {

                    Id = i.Id,
                    Name = i.Name,
                    Description = i.Description,
                    Price = i.Price,
                    ImageURL = $"/images/{i.Image}",
                    Quantity = i.Quantity,
                    CategoryName = " "
                };
                productsVm.Add(vm);
            }
            return View(productsVm);

        }
        public IActionResult Create()
        {
            ViewBag.Categories = context.Categories.ToList();
            return View(new Products());

        }
        [ValidateAntiForgeryToken]
        public IActionResult Store(Products request, IFormFile Image)
        {
            if (Image != null && Image.Length > 9)
            {
                var fileName = Guid.NewGuid().ToString();
                fileName += Path.GetExtension(Image.FileName);
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot\images", fileName);

                using (var stream = System.IO.File.Create(filePath))
                {
                    Image.CopyTo(stream);
                }

                request.Image = fileName;
                context.Products.Add(request);
                context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Categories = context.Categories.ToList();
            return View("Create", request);
        }
        public IActionResult Remove(int id)

        {
            

            var product = context.Products.Find(id);
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot\images", product.Image);
            
            System.IO.File.Delete(filePath);

            
            context.Products.Remove(product);
            context.SaveChanges();

            RedirectToAction(nameof(Index));
            return RedirectToAction(nameof(Index));

        }
        public IActionResult Edit(int id) {

            var product = context.Products.Find(id);
            ViewBag.Categories = context.Categories.ToList();
            return View(product);

        }

        public IActionResult Update(Products request, IFormFile file) {

            var product = context.Products.Find(request.Id);
            product.Name = request.Name;
            product.Description = request.Description;
            product.Price = request.Price;
            product.Quantity = request.Quantity;
            product.CategoryId = request.CategoryId;
            if (file != null && file.Length > 9)
            {
                var oldfilePath = Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot\images", product.Image);
                System.IO.File.Delete(oldfilePath);
                var fileName = Guid.NewGuid().ToString();
                fileName += Path.GetExtension(file.FileName);
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot\images", fileName);

                using (var stream = System.IO.File.Create(filePath))
                {
                    file.CopyTo(stream);
                }
                product.Image = fileName;
            }
            request.Image = context.Products.Find(request.Id).Image;

                //context.Products.Update(request);
            context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }

}
