namespace vendingapi.DTO
{
    public class OrderStatusDto
    {
        public string CustomerName { get; set; }
        public string ItemName { get; set; }
        public string Status { get; set; }
        public DateTime OrderedAt { get; set; } 

    }
}
