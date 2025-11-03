using KShope.Data;
using KShope.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace KShope.Areas.User.Controllers
{
    [Area("User")]
    public class HomeController : Controller
    {
        ApplicationDb context = new ApplicationDb();
        public IActionResult Index()
        {
            //var data = context.Categories.ToList();
            ViewData["Catigories"]= context.Categories.ToList();
            return View("Index");
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
