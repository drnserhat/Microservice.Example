using MassTransit;
using Microsoft.EntityFrameworkCore;
using Order.API.Controllers;
using Order.API.Models;
using Order.API.Models.Entities;
using Shared.Events;

namespace Order.API.Consumers
{
    public class PaymentCompletedEventConsumer : IConsumer<PaymentCompletedEvent>
    {
        private OrderAPIDbContext _dbContext;
        public PaymentCompletedEventConsumer(OrderAPIDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task Consume(ConsumeContext<PaymentCompletedEvent> context)
        {
            Order.API.Models.Entities.Order order = await _dbContext.Orders.FirstOrDefaultAsync(o=>o.OrderID==context.Message.OrderId);
            order.OrderStatus = Models.Enums.OrderStatus.Completed;  
            await _dbContext.SaveChangesAsync();
        }
    }
    
}
