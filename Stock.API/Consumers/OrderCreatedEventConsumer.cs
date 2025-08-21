using MassTransit;
using Shared.Events;
namespace Stock.API.Consumers
{
    public class OrderCreatedEventConsumer : IConsumer<OrderCreatedEvent>
    {
        public Task Consume(ConsumeContext<OrderCreatedEvent> context)
        {
            Console.WriteLine(context.Message.OrderId + " - " + context.Message.BuyerId + " - " + context.Message.OrderItems.Count);
            //var orderCreatedEvent = context.Message;
            return Task.CompletedTask;
        }
    }

}
