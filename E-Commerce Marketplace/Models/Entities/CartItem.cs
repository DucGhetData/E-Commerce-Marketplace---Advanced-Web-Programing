using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace E_Commerce_Marketplace.Models.Entities
{
    [Table("Cart_items")]
    public class CartItem
    {
        [Key]
        [Column("cart_item_id")]
        [StringLength(36)]
        public string CartItemId { get; set; } = Guid.NewGuid().ToString();

        [Required]
        [Column("cart_id")]
        [StringLength(36)]
        public string CartId { get; set; }

        [Required]
        [Column("variant_id")]
        [StringLength(36)]
        public string VariantId { get; set; }

        [Column("quantity")]
        public int Quantity { get; set; } = 1;

        [ForeignKey("CartId")]
        public virtual Cart Cart { get; set; }

        [ForeignKey("VariantId")]
        public virtual ProductVariant Variant { get; set; }
    }
}
