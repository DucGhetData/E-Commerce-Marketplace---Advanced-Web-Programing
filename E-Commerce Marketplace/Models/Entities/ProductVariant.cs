using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace E_Commerce_Marketplace.Models.Entities
{
    [Table("Product_Variants")]
    public class ProductVariant
    {
        [Key]
        [Column("variant_id")]
        [StringLength(36)]
        public string VariantId { get; set; } = Guid.NewGuid().ToString();

        [Required]
        [Column("product_id")]
        [StringLength(36)]
        public string ProductId { get; set; }

        [Required]
        [Column("sku")]
        [StringLength(100)]
        public string Sku { get; set; }

        [Required]
        [Column("price")]
        public decimal Price { get; set; }

        [Column("stock_quantity")]
        public int StockQuantity { get; set; } = 0;

        [Required]
        [Column("attributes")]
        public string Attributes { get; set; }

        [ForeignKey("ProductId")]
        public virtual Product Product { get; set; }

        public virtual ICollection<OrderItem> OrderItems { get; set; }
        public virtual ICollection<CartItem> CartItems { get; set; }
    }
}
