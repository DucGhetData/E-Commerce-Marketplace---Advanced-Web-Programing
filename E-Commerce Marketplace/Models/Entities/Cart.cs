using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace E_Commerce_Marketplace.Models.Entities
{
    [Table("Cart")]
    public class Cart
    {
        [Key]
        [Column("cart_id")]
        [StringLength(36)]
        public string CartId { get; set; } = Guid.NewGuid().ToString();

        [Required]
        [Column("user_id")]
        [StringLength(36)]
        public string UserId { get; set; }

        [Column("create_at")]
        public DateTime CreateAt { get; set; } = DateTime.Now;

        [Column("update_at")]
        public DateTime? UpdateAt { get; set; }

        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        public virtual ICollection<CartItem> CartItems { get; set; }
    }
}
