using Microsoft.AspNetCore.Mvc;
using WebApplicationJ5.Models;
using WebApplicationJ5.ViewModels;

namespace WebApplicationJ5.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            List<Slider> sliders = new()
            {
                new Slider { Id = 1, Title = "New Collection", Description = "Perfect taste", Image = "slider-1.jpg" }
            };

            List<Product> products = new()
            {
                new Product { Id = 1, Name = "Brandy", Price = 120, Image = "kind-1.jpg" }
            };

            HomeVM vm = new()
            {
                Sliders = sliders,
                Products = products
            };

            return View(vm);
        }
    }
}