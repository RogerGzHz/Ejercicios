using System.ComponentModel.DataAnnotations;

namespace Semana4_mvc.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; }

        [Range(1, 10000, ErrorMessage = "Invalid price")]
        public decimal Price { get; set; }

        public int Stock { get; set; }
    }
}
