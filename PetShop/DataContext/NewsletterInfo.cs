namespace PetShop.DataContext
{
    public class NewsletterInfo : BaseEntity
    {
        public string Placeholder { get; set; } = null!;    
        public required string Icon { get; set; }       
    }
}