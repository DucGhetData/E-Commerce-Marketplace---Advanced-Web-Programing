using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace E_Commerce_Marketplace.Models.Entities
{
    [Table("User")]
    public class User
    {
        [Key]
        [Column("user_id")]
        [StringLength(36)]
        public string UserId { get; set; } = Guid.NewGuid().ToString();

        [Required]
        [Column("username")]
        [StringLength(255)]
        public string Username { get; set; }

        [Required]
        [Column("password")]
        [StringLength(255)]
        public string Password { get; set; }

        [Required]
        [Column("email")]
        [StringLength(255)]
        public string Email { get; set; }

        [Required]
        [Column("phone_number")]
        [StringLength(10)]
        public string PhoneNumber { get; set; }

        
        public virtual ICollection<UserAddress> Addresses { get; set; }
        public virtual ICollection<Order> Orders { get; set; }
        public virtual Shop Shop { get; set; }
        public virtual Cart Cart { get; set; }
    }
}
