using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace E_Commerce_Marketplace.Models.Entities
{
    [Table("Products")]
    public class Product
    {
        [Key]
        [Column("product_id")]
        [StringLength(36)]
        public string ProductId { get; set; } = Guid.NewGuid().ToString();

        [Required]
        [Column("category_id")]
        public int CategoryId { get; set; }

        [Required]
        [Column("shop_id")]
        [StringLength(36)]
        public string ShopId { get; set; }

        [Required]
        [Column("product_name")]
        [StringLength(255)]
        public string ProductName { get; set; }

        [Column("product_image")]
        public string ProductImage { get; set; }

        [Column("description")]
        public string Description { get; set; }

        [Column("create_at")]
        public DateTime CreateAt { get; set; } = DateTime.Now;

        [ForeignKey("CategoryId")]
        public virtual Category Category { get; set; }

        [ForeignKey("ShopId")]
        public virtual Shop Shop { get; set; }

        public virtual ICollection<ProductVariant> Variants { get; set; }
    }
}
