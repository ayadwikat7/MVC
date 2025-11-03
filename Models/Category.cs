using System.ComponentModel.DataAnnotations;

namespace KShope.Models
{
    public class Category
    {
        public int Id { get; set; }
        [MinLength(3)]
        [Required]
        [MaxLength(10)]
        public string Name { get; set; }
       public List<Products>? Products { get; set; }=new List<Products>();
    }
}
