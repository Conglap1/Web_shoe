using System.ComponentModel.DataAnnotations;

namespace Web_shoe.Models
{
    public class ProductImage
    {
        public int Id { get; set; }

        [Required, MaxLength(500)]
        public string Url { get; set; }

        public bool IsMain { get; set; }

        public int ProductId { get; set; }
        public Product Product { get; set; }
    }
}
