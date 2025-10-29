using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace E_Commerce_Marketplace.Models.Entities
{
    [Table("Shop_Orders")]
    public class ShopOrder
    {
        [Key]
        [Column("shop_order_id")]
        [StringLength(36)]
        public string ShopOrderId { get; set; } = Guid.NewGuid().ToString();

        [Required]
        [Column("order_id")]
        [StringLength(36)]
        public string OrderId { get; set; }

        [Required]
        [Column("shop_id")]
        [StringLength(36)]
        public string ShopId { get; set; }

        [Required]
        [Column("status")]
        [StringLength(50)]
        public string Status { get; set; } = "Chờ xác nhận";

        [Column("subtotal_amount", TypeName = "decimal(10,2)")]
        public decimal SubtotalAmount { get; set; }

        // Navigation properties
        [ForeignKey("OrderId")]
        public virtual Order Order { get; set; }

        [ForeignKey("ShopId")]
        public virtual Shop Shop { get; set; }

        public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}
