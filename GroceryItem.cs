using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GroceryApp
{
    [Table("GroceryItemT")]
    public class GroceryItem
    {
        [Key]
        public int ProductId { get; set; }

        public int CategoryId { get; set; }

        public string ProdName { get; set; }

        public decimal Price { get; set; }
    }
}