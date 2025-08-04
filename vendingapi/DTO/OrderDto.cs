namespace vendingapi.DTO
{
    public class OrderDto
    {
        public string CustomerName { get; set; }
        public string itemName {get; set; }
        public string Status { get; set; }   
        public DateTime OrderedAt { get; set; }
    }
}
