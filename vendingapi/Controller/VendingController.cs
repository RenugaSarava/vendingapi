using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using vendingapi.Models;
using vendingapi.Services;
using vendingapi.DTO;
using Microsoft.AspNetCore.Authorization;




namespace vendingapi.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class VendingController : ControllerBase
    {
        private readonly VendingMachineService _service;
        private readonly IMapper _mapper;
        public VendingController(VendingMachineService service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }


        [HttpPost("restock")]
        public IActionResult Restock([FromQuery] string itemName, [FromQuery] int quantity)
        {
            var message = _service.RestockItem(itemName, quantity);
            return Ok(new { Message = message });
        }

        [Authorize]
        [HttpPost("order")]
        public IActionResult Order([FromBody] OrderStatusDto orderDto)
        {
            var order = _mapper.Map<CustomerOrder>(orderDto);
            var message = _service.AddOrder(order);

            var statusDto = _mapper.Map<OrderStatusDto>(order);
            statusDto.Status = message;
            return Ok(statusDto);
        }

        [HttpPost("process")]
        public IActionResult ProcessOrders()
        {
            var result = _service.ProcessOrder();
            return Ok(new { Message = result });
        }

        [HttpGet("inventory")]
        public IActionResult GetInventory()
        {
            var stock = _service.GetInventoryStatus();
            var ProductDto = stock.Select(kvp => new ProductDTO
            {
                ItemName = kvp.Key,
                AvailableQuantity = kvp.Value
            }).ToList();
            return Ok(ProductDto);
        }
    }
}

