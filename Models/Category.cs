using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Web_shoe.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; }

        [MaxLength(120)]
        public string Slug { get; set; }

        public string Description { get; set; }

        public ICollection<Product> Products { get; set; }
    }
}
