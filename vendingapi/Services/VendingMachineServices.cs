using vendingapi.Models;

namespace vendingapi.Services
{
    public class VendingMachineService
    {
        private readonly Dictionary<string, Product> _inventory;
        private readonly Queue<CustomerOrder> _orderQueue;
        private readonly List<string> _messages;

        public VendingMachineService()
        {
            _inventory = new Dictionary<string, Product>(System.StringComparer.OrdinalIgnoreCase)
            {
                { "chips", new Product { ItemName = "chips", ItemPrice = 5, Quantity = 10 } },
                { "soda", new Product { ItemName = "soda", ItemPrice = 15, Quantity = 20 } },
                { "candy", new Product { ItemName = "candy", ItemPrice = 2, Quantity = 15 } },
                { "cookies", new Product { ItemName = "cookies", ItemPrice = 5, Quantity = 25 } }
            };
            _orderQueue = new Queue<CustomerOrder>();
            _messages = new List<string>();
        }

        public string RestockItem(string itemName, int quantity)
        {
            if(!_inventory.ContainsKey(itemName))
            
                return $"Product {itemName} does not exist.";

                for (int i = 0; i < quantity; i++)
                
                    _inventory[itemName].Stock.Push($"{itemName} Unit{i+1}");
                
                return $"Restocked {quantity} units of {itemName}.";
            
        }

        public string AddOrder(CustomerOrder order)
        {
            if (_orderQueue.Count >= 5)
            {
                return "Only 5 customer orders allowed";
            } 
            _orderQueue.Enqueue(order);
            return $"Order received: {order.CustomerName} wants {order.ItemName}";
            
        }

        public List<string> ProcessOrder()
        {
            _messages.Clear();
            while (_orderQueue.Any())
            {
                var order = _orderQueue.Dequeue();
                if(_inventory.TryGetValue(order.ItemName, out var product) && product.Stock.Count >0)
                {
                    product.Stock.Pop();
                    _messages.Add($"Thank you {order.CustomerName}, you have been allocated: {order.ItemName}");
                }
                else
                {
                    _messages.Add($"Sorry {order.CustomerName}, {order.ItemName} is out of stock.");
                }
            }
            return _messages;
        }

        public Dictionary<string, int> GetInventoryStatus()
        {
            return _inventory.ToDictionary(p => p.Key, p => p.Value.Stock.Count);

        }
    }

}
