using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Ispit.API.Entities
{
    public class ShoppingItem
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Required]
        [Precision(10, 2)] 
        public decimal Price { get; set; }

        [StringLength(150)]
        public string Manufacturer { get; set; }
    }
}
