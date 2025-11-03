using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace KShope.Models
{
    public class Products
    {
        public int Id { get; set; }
        [Required(ErrorMessage ="Name products is required")]
        [MinLength(3,ErrorMessage ="lentge of products name should be at least 3 char")]
        [MaxLength(100,ErrorMessage ="products name can't be exceeted 100 char")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Description products is required")]
        [MinLength(20, ErrorMessage = "lentge of products Description should be at least 20 char")]
        public string Description { get; set; }
        [Required(ErrorMessage = "Price products is required")]
        [Range(0.01,10000,ErrorMessage ="Price products should be between 0.01 and 10000")]
        public decimal Price { get; set; }
        [ValidateNever]
        public string Image { get; set; }
        [Required(ErrorMessage = "Quantity products is required")]
        [Range(1,int.MaxValue)]
        public int Quantity { get; set; }
        [Range(1,5)]
        public int Rate { get; set; }
        public int CategoryId { get; set; }
        [ValidateNever]
        public Category Category { get; set; }

    }
}
