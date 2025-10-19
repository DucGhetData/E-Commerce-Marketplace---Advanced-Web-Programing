using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace E_Commerce_Marketplace.Models.Entities
{
    [Table("Payments")]
    public class Payment
    {
        [Key]
        [Column("payment_id")]
        [StringLength(36)]
        public string PaymentId { get; set; } = Guid.NewGuid().ToString();

        [Required]
        [Column("order_id")]
        [StringLength(36)]
        public string OrderId { get; set; }

        [Required]
        [Column("payment_method")]
        [StringLength(50)]
        public string PaymentMethod { get; set; }

        [Required]
        [Column("amount")]
        public decimal Amount { get; set; }

        [Required]
        [Column("payment_date")]
        public DateTime PaymentDate { get; set; }

        [Required]
        [Column("status")]
        [StringLength(50)]
        public string Status { get; set; }

        [ForeignKey("OrderId")]
        public virtual Order Order { get; set; }
    }
}
