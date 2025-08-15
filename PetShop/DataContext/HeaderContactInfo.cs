namespace PetShop.DataContext
{
    public class HeaderContactInfo : BaseEntity
    {
        public required string Phone { get; set; }
        public required string Email { get; set; }
        public string SearchPlaceholder { get; set; } = "Search for more than 10,000 products";
    }
}