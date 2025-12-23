using System;
using System.ComponentModel.DataAnnotations;

namespace MyApp.Models
{
    public class AppUser
    {
        [Key]
        public int Id { get; set; }

        public string GoogleId { get; set; } = "";

        public string Name { get; set; } = "";

        public string Email { get; set; } = "";

        public string PhotoUrl { get; set; } = "";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
