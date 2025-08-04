namespace vendingapi.Models
{
    public class CustomerOrder
    {
        public string CustomerName { get; set; }
        public string Status { get; set; }  

        public string ItemName { get; set; }
        public DateTime OrderTime { get; set; }

    }
}
