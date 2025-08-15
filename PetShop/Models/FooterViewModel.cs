using PetShop.DataContext;

namespace PetShop.Models
{
    public class FooterViewModel
    {
        public string? LogoUrl { get; set; }
        public List<SocialLink> SocialLinks { get; set; } = new();
        public NewsletterInfo? NewsletterInfo { get; set; }
    }
}