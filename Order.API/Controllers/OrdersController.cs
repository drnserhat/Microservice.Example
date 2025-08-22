using MassTransit;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Order.API.Models;
using Order.API.ViewModels;
using Shared.Events;
using System.Threading.Tasks;

namespace Order.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly OrderAPIDbContext _context;
        private readonly IPublishEndpoint _publishEndpoint;
        public OrdersController(OrderAPIDbContext context,IPublishEndpoint publishEndpoint)
        {
            _context = context;
            _publishEndpoint = publishEndpoint;
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder(CreateOrderVM createOrder)
        {
            Order.API.Models.Entities.Order order = new()
            {
                OrderID = Guid.NewGuid(),
                BuyerID = createOrder.BuyerID,
                CreatedDate = DateTime.Now,
                OrderStatus = Order.API.Models.Enums.OrderStatus.Suspend
            };
            order.OrderItems = createOrder.CreateOrderItemVMs.Select(item => new Order.API.Models.Entities.OrderItem
            {
                ProductId = item.ProductId,
                Count = item.Count,
                Price = item.Price
            }).ToList();
            order.TotalPrice = order.OrderItems.Sum(item => item.Price * item.Count);
            await _context.Orders.AddAsync(order);
            await _context.SaveChangesAsync();

            OrderCreatedEvent orderCreatedEvent = new()
            {
                BuyerId = order.BuyerID,
                OrderId = order.OrderID,
                OrderItems = order.OrderItems.Select(items => new Shared.Messages.OrderItemMessage
                {
                    ProductId = items.ProductId,
                    Count = items.Count,
                }).ToList(),
                TotalPrice = order.TotalPrice
            };
            await _publishEndpoint.Publish(orderCreatedEvent);
            return Ok(new { Message = "Order created successfully", Order = order });
        }
    }
}
