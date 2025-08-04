namespace vendingapi.DTO
{
    public class ProductDTO
    {
        public String ItemName { get; set; }
        public decimal ItemPrice { get; set; } 
        public int AvailableQuantity { get; set; }
    }
}
