using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PetShop.DataContext;
using PetShop.Models;

namespace PetShop.Controllers
{

    namespace PetShop.Controllers
    {
        public class ShopController : Controller
        {
            private readonly AppDbContext _dbContext;

            public ShopController(AppDbContext dbContext)
            {
                _dbContext = dbContext;
            }

            public IActionResult Index(int? categoryId, int? tagId)
            {
                var products = _dbContext.Products
                    .Include(p => p.Category)
                    .Include(p => p.Images)
                    .Include(p => p.ProductTags)
                    .ThenInclude(pt => pt.Tag)
                    .Where(p => !categoryId.HasValue || p.CategoryId == categoryId.Value)
                    .Where(p => !tagId.HasValue || p.ProductTags.Any(pt => pt.TagId == tagId.Value))
                    .OrderBy(p => p.Id)
                    .Take(3)
                    .ToList();

                var shopViewModel = new ShopViewModel
                {
                    Products = products,
                    Categories = _dbContext.Categories.ToList(),
                    Tags = _dbContext.Tags.ToList()
                };

                ViewBag.ProductCount = _dbContext.Products.Count();

                return View(shopViewModel);
            }

            public IActionResult Partial(int skip)
            {
                var products = _dbContext.Products
                    .Include(p => p.Category)
                    .Include(p => p.Images)
                    .Include(p => p.ProductTags)
                    .ThenInclude(pt => pt.Tag)
                    .OrderBy(p => p.Id)
                    .Skip(skip)
                    .Take(3)
                    .ToList();

                return PartialView("_ProductPartialForLoadMore", products);
            }

            public IActionResult Details(int id)
            {
                var product = _dbContext.Products
                    .Include(p => p.Category)
                    .Include(p => p.Images)
                    .Include(p => p.ProductTags)
                    .ThenInclude(pt => pt.Tag)
                    .FirstOrDefault(p => p.Id == id);

                var sliders = _dbContext.Sliders.ToList();

                if (product == null)
                {
                    return NotFound();
                }

                return View(product);
            }

            public IActionResult Wishlist()
            {
                var wishlistCookie = Request.Cookies["Wishlist"];
                var wishlistIds = string.IsNullOrEmpty(wishlistCookie) ? new List<int>() : wishlistCookie.Split(',').Select(int.Parse).ToList();

                var products = _dbContext.Products
                    .Include(p => p.Images)
                    .Include(p => p.Category)
                    .Where(p => wishlistIds.Contains(p.Id))
                    .ToList();

                return View(products);
            }

            public IActionResult AddToWishlist(int productId)
            {
                var wishlistCookie = Request.Cookies["Wishlist"];
                var wishlistIds = string.IsNullOrEmpty(wishlistCookie) ? new List<int>() : wishlistCookie.Split(',').Select(int.Parse).ToList();

                if (!wishlistIds.Contains(productId))
                {
                    wishlistIds.Add(productId);
                }

                Response.Cookies.Append("Wishlist", string.Join(",", wishlistIds),

                    new CookieOptions
                    {
                        Expires = DateTimeOffset.UtcNow.AddDays(30)
                    }
                );

                return Json(new { success = true});
            }

            public IActionResult RemoveFromWishlist(int productId)
            {
                var wishlistCookie = Request.Cookies["Wishlist"];
                var wishlistIds = string.IsNullOrEmpty(wishlistCookie) ? new List<int>() : wishlistCookie.Split(',').Select(int.Parse).ToList();

                if (wishlistIds.Contains(productId))
                {
                    wishlistIds.Remove(productId);
                }

                // Eger artıq hec bir mehsul qalmayibsa, cookie-ni tam silirik
                if (wishlistIds.Count == 0)
                {
                    Response.Cookies.Delete("Wishlist");
                }
                else
                {
                    // Siyahi bos deyil, yenilenmis siyahini saxla
                    Response.Cookies.Append("Wishlist", string.Join(",", wishlistIds),

                        new CookieOptions
                        {
                            Expires = DateTimeOffset.UtcNow.AddDays(30)
                        }
                    );
                }

                return RedirectToAction("Wishlist");
            }

        }
    }
}