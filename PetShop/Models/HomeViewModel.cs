using PetShop.DataContext;

namespace PetShop.Models
{
    public class HomeViewModel
    {
        public List<Slider> Sliders { get; set; } = new();
        public List<Product> Products { get; set; } = new();
        public List<Product> PetClothingProducts { get; set; } = new();
        public List<Product> PetFoodProducts { get; set; } = new();
        public List<Category> Categories { get; set; } = new();
        public List<Tag> Tags { get; set; } = new();
    }
}