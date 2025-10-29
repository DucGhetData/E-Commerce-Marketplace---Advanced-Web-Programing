using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace E_Commerce_Marketplace.Models.Entities
{
    [Table("Order_Items")]
    public class OrderItem
    {
        [Key]
        [Column("order_item_id")]
        [StringLength(36)]
        public string OrderItemId { get; set; } = Guid.NewGuid().ToString();

        [Required]
        [Column("shop_order_id")]
        [StringLength(36)]
        public string ShopOrderId { get; set; }

        [Required]
        [Column("variant_id")]
        [StringLength(36)]
        public string VariantId { get; set; }

        [Column("quantity")]
        public int Quantity { get; set; } = 1;

        [Required]
        [Column("price_at_purchase")]
        public decimal PriceAtPurchase { get; set; }

        [ForeignKey("ShopOrderId")]
        public virtual ShopOrder ShopOrder { get; set; }

        [ForeignKey("VariantId")]
        public virtual ProductVariant Variant { get; set; }
    }
}
