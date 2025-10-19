using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace E_Commerce_Marketplace.Models.Entities
{
    [Table("User_Address")]
    public class UserAddress
    {
        [Key]
        [Column("address_id")]
        [StringLength(36)]
        public string AddressId { get; set; } = Guid.NewGuid().ToString();

        [Required]
        [Column("user_id")]
        [StringLength(36)]
        public string UserId { get; set; }

        [Required]
        [Column("address_line1")]
        [StringLength(255)]
        public string AddressLine1 { get; set; }

        [Required]
        [Column("city")]
        [StringLength(255)]
        public string City { get; set; }

        [Required]
        [Column("state")]
        [StringLength(255)]
        public string State { get; set; }

        [Required]
        [Column("postal_code")]
        [StringLength(255)]
        public string PostalCode { get; set; }

        [Required]
        [Column("country")]
        [StringLength(255)]
        public string Country { get; set; }

        [Column("is_default")]
        public bool IsDefault { get; set; } = false;

        // Navigation property
        [ForeignKey("UserId")]
        public virtual User User { get; set; }
    }
}