using System.ComponentModel.DataAnnotations;

namespace Toma_Calin_Lab2.Models
{
    public class Category
    {
        public int ID { get; set; }

        [Display(Name = "Category Name")]
        public string CategoryName { get; set; }

        [ScaffoldColumn(false)]
        public ICollection<BookCategory>? BookCategories { get; set; }
    }
}
