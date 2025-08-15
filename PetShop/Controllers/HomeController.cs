using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PetShop.DataContext;
using PetShop.Models;
namespace PetShop.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _dbContext;

        public HomeController(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IActionResult Index()
        {

            var products = _dbContext.Products
                .Include(p => p.Images)
                .Include(p => p.Category)
                .ToList();

            var petClothingProducts = _dbContext.Products
                .Include(p => p.Category)
                .Where(p => p.Category!.Name == "Pet Clothing")
                .ToList();

            var petFoodProducts = _dbContext.Products
                .Include(p => p.Category)
                .Where(p => p.Category!.Name == "Food")
                .ToList();

            var sliders = _dbContext.Sliders.ToList();
            var categories = _dbContext.Categories.ToList();
            var tags = _dbContext.Tags.ToList();

            var homeViewModel = new HomeViewModel
            {
                Products = products,
                PetClothingProducts = petClothingProducts,
                PetFoodProducts = petFoodProducts,
                Sliders = sliders,
                Categories = categories,
                Tags = tags
            };

            return View(homeViewModel);
        }
    }
}