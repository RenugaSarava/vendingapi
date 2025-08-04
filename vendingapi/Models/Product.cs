using System.ComponentModel.DataAnnotations.Schema;

namespace vendingapi.Models
{
    public class Product
    {
       
        public String ItemName { get; set; }
        [Column(TypeName = "decimal(10,2)")]
        public decimal ItemPrice { get; set; }

        public int Quantity { get; set; }
        public Stack<string> Stock { get; set; } = new Stack<string>();

    }
}
