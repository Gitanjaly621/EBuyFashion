using System.Diagnostics;
using EBuyFashion.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace EBuyFashion.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
			var featuredCards = new List<ProductCard>
			{
				new ProductCard { Id = 1, ImageUrl = "/images/images.jpeg", BackgroundColor = "#2b82da" },
				new ProductCard { Id = 2, ImageUrl = "/images/images.jpeg", BackgroundColor = "#df9e9b" },
				new ProductCard { Id = 3, ImageUrl = "/images/images.jpeg", BackgroundColor = "#e6df8f" }
			};
			

			var categories = new List<Category>
	        {
		       new Category { Id = 1, Name = "Men", ImageUrl = "/images/round3.jpeg", BgColor = "#ffebee" },
		       new Category { Id = 2, Name = "Women", ImageUrl = "/images/img2.jpeg", BgColor = "#fffde7" },
		       new Category { Id = 3, Name = "Children", ImageUrl = "/images/chlid.jpeg", BgColor = "#fce4ec" },
		       new Category { Id = 4, Name = "Aged", ImageUrl = "/images/round6.jpeg", BgColor = "#efebe9" },
		       new Category { Id = 5, Name = "Summer", ImageUrl = "/images/roun7.jpeg", BgColor = "#f3e5f5" },
		       new Category { Id = 6, Name = "Winter", ImageUrl = "/images/round8.jpeg", BgColor = "#e1f5fe" }
	        };
			ViewBag.Categories = categories;


			// best sellers
			var bestSellers = new List<Product>
	{
		         new Product { Id = 1, Title = "Legendary Whitetails Women's Outfitter Hoodie", Price = 32.00m, ImageUrl = "/images/img5.jpeg" },
		         new Product { Id = 2, Title = "Autumn Harajuku Print Hoodies Women Sailor...", Price = 40.00m, ImageUrl = "/images/img6.jpeg" },
		         new Product { Id = 3, Title = "Long Gnome Hooded Top Women's Sleeve...", Price = 39.00m, ImageUrl = "/images/round1.jpeg" }
	};

			ViewBag.BestSellers = bestSellers;

			return View(featuredCards);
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
