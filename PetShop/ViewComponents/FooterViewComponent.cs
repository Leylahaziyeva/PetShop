using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PetShop.DataContext;
using PetShop.Models;

namespace PetShop.ViewComponents
{
    public class FooterViewComponent : ViewComponent
    {
        public readonly AppDbContext _dbContext;

        public FooterViewComponent(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var logo = await _dbContext.Logos.FirstOrDefaultAsync();
            var socialLinks = await _dbContext.SocialLinks.ToListAsync();
            var newsletterInfo = await _dbContext.NewsletterInfos.FirstOrDefaultAsync();

            var footer = new FooterViewModel
            {
                LogoUrl = logo?.LogoPath, 
                SocialLinks = socialLinks,
                NewsletterInfo = newsletterInfo
            };
            return View(footer);
         
        }
    }
}