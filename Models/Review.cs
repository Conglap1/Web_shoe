using System;
using System.ComponentModel.DataAnnotations;

namespace Web_shoe.Models
{
    public class Review
    {
        public int Id { get; set; }

        public string ApplicationUserId { get; set; }
        public ApplicationUser ApplicationUser { get; set; }

        public int ProductId { get; set; }
        public Product Product { get; set; }

        [Range(1,5)]
        public int Rating { get; set; }

        [MaxLength(2000)]
        public string Comment { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
