using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PetShop.DataContext;
using PetShop.Models;

namespace PetShop.ViewComponents
{
    public class HeaderViewComponent : ViewComponent
    {
        public readonly AppDbContext _dbContext;

        public HeaderViewComponent(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var logo = await _dbContext.Logos.FirstOrDefaultAsync();
            var contactInfo = await _dbContext.HeaderContactInfos.FirstOrDefaultAsync();
            var categories = await _dbContext.Categories.ToListAsync();

            var headerViewModel = new HeaderViewModel
            {
                LogoUrl = logo?.LogoPath,
                Phone = contactInfo?.Phone ?? "",
                Email = contactInfo?.Email ?? "",
                SearchPlaceholder = "Search for pets, products, or services",
                Categories = categories
            };
            return View(headerViewModel);
        }
    }
}