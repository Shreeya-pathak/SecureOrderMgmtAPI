using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderManagementApi.Data;
using OrderManagementApi.Models;

namespace OrderManagementApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public OrdersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // CREATE
        [HttpPost]
        public IActionResult CreateOrder(Order order)
        {
            order.UserName = User.Identity.Name;
            order.TotalAmount = order.Quantity * order.UnitPrice;

            _context.Orders.Add(order);
            _context.SaveChanges();
            return Ok(order);
        }

        // READ ALL
        [HttpGet]
        public IActionResult GetOrders()
        {
            var user = User.Identity.Name;
            var orders = _context.Orders.Where(o => o.UserName == user).ToList();
            return Ok(orders);
        }

        // READ BY ID
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var user = User.Identity.Name;

            var order = _context.Orders
                .FirstOrDefault(o => o.Id == id && o.UserName == user);

            if (order == null)
                return NotFound("Order not found");

            return Ok(order);
        }

        // UPDATE
        [HttpPut("{id}")]
        public IActionResult UpdateOrder(int id, UpdateOrderDto dto)
        {
            var user = User.Identity.Name;

            var order = _context.Orders
                .FirstOrDefault(o => o.Id == id && o.UserName == user);

            if (order == null)
                return NotFound("Order not found");

            order.ProductName = dto.ProductName;
            order.Quantity = dto.Quantity;
            order.UnitPrice = dto.UnitPrice;
            order.TotalAmount = dto.Quantity * dto.UnitPrice;

            _context.SaveChanges();
            return Ok(order);
        }

        // DELETE
        [HttpDelete("{id}")]
        public IActionResult DeleteOrder(int id)
        {
            var user = User.Identity.Name;

            var order = _context.Orders
                .FirstOrDefault(o => o.Id == id && o.UserName == user);

            if (order == null)
                return NotFound("Order not found");

            _context.Orders.Remove(order);
            _context.SaveChanges();

            return Ok("Order deleted successfully");
        }
    }
}
