using PetShop.DataContext;

namespace PetShop.Models
{
    public class ShopViewModel
    {
        public List<Product> Products { get; set; } = new ();
        public List<Category> Categories { get; set; } = new ();
        public List<Tag> Tags { get; set; } = new ();
    }
}