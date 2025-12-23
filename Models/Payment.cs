using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyApp.Models
{
    public class Payment
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        [ForeignKey("UserId")]
        public AppUser User { get; set; } = null!;

        [Required]
        public string PackageTitle { get; set; } = "";

        [Required]
        public string PackagePrice { get; set; } = "";

        [Required]
        public string PackageWeight { get; set; } = "";

        [Required]
        public string PaymentIntentId { get; set; } = "";

        [Required]
        public string PaymentStatus { get; set; } = "";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
