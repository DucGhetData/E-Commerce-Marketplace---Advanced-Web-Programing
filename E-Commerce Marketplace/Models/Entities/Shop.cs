using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace E_Commerce_Marketplace.Models.Entities
{
    [Table("Shops")]
    public class Shop
    {
        [Key]
        [Column("shop_id")]
        [StringLength(36)]
        public string ShopId { get; set; } = Guid.NewGuid().ToString();

        [Required]
        [Column("owner_id")]
        [StringLength(36)]
        public string OwnerId { get; set; }

        [Required]
        [Column("shop_name")]
        [StringLength(100)]
        public string ShopName { get; set; }

        [Column("description")]
        public string Description { get; set; }

        [Column("shop_rating")]
        public decimal? ShopRating { get; set; }

        [Column("create_at")]
        public DateTime CreateAt { get; set; } = DateTime.Now;

        [ForeignKey("OwnerId")]
        public virtual User Owner { get; set; }
        public virtual ICollection<Product> Products { get; set; }
        public ICollection<ShopOrder> ShopOrders { get; set; } = new List<ShopOrder>();

    }
}
