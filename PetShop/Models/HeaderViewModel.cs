using PetShop.DataContext;

namespace PetShop.Models
{
    public class HeaderViewModel
    {
        public string? LogoUrl { get; set; }
        public required string Phone { get; set; }
        public required string Email { get; set; }
        public required string SearchPlaceholder { get; set; }
        public List<Category> Categories { get; set; } = new();
    }
}