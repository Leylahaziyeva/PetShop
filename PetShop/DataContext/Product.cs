using Microsoft.EntityFrameworkCore;

namespace PetShop.DataContext
{
    public class Product : BaseEntity
    {
        public required string Name { get; set; }
        public required string CoverImageUrl { get; set; }

        [Precision(18, 2)]
        public decimal Price { get; set; }
        public int CategoryId { get; set; }
        public Category? Category { get; set; }
        public List<ProductImage> Images { get; set; } = [];
        public List<ProductTag> ProductTags { get; set; } = [];
    }
}
