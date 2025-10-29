using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace E_Commerce_Marketplace.Models.Entities
{
    [Table("Orders")]
    public class Order
    {
        [Key]
        [Column("order_id")]
        [StringLength(36)]
        public string OrderId { get; set; } = Guid.NewGuid().ToString();

        [Required]
        [Column("user_id")]
        [StringLength(36)]
        public string UserId { get; set; }

        [Column("order_date")]
        public DateTime OrderDate { get; set; } = DateTime.Now;

        [Required]
        [Column("status")]
        [StringLength(50)]
        public string Status { get; set; }

        [Required]
        [Column("total_amount")]
        public decimal TotalAmount { get; set; }

        [Required]
        [Column("shiping_address_id")]
        [StringLength(36)]
        public string ShipingAddressId { get; set; }

        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        [ForeignKey("ShipingAddressId")]
        public virtual UserAddress ShippingAddress { get; set; }

        public virtual ICollection<Payment> Payments { get; set; }

        public ICollection<ShopOrder> ShopOrders { get; set; } = new List<ShopOrder>();

    }
}
