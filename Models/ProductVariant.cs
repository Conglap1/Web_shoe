using System.ComponentModel.DataAnnotations.Schema;

namespace Web_shoe.Models
{
    public class ProductVariant
    {
        public int Id { get; set; }

        public int ProductId { get; set; }
        public Product Product { get; set; }

        public string SKU { get; set; }
        public string Size { get; set; }
        public string Color { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? Price { get; set; }

        public int Stock { get; set; }
    }
}
