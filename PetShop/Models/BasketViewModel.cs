namespace PetShop.Models
{
    public class BasketViewModel
    {
        public int TotalItemsCount { get; set; }
        public decimal TotalPrice { get; set; }
        public List<BasketItemViewModel> Items { get; set; } = [];
    }
}
