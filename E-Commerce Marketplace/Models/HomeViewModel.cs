using E_Commerce_Marketplace.Models.Entities;

namespace E_Commerce_Marketplace.Models
{
    public class HomeViewModel
    {
        public IEnumerable<Product> FlashSaleProducts { get; set; }
        public IEnumerable<Product> RecommendedProducts { get; set; }
    }
}
