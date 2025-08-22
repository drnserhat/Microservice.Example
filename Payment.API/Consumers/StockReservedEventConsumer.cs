using MassTransit;
using Shared.Events;

namespace Payment.API.Consumers
{
    public class StockReservedEventConsumer:IConsumer<StockReservedEvent>
    {
        private readonly IPublishEndpoint _publishEndpoint;
        public StockReservedEventConsumer(IPublishEndpoint publishEndpoint)
        {
            _publishEndpoint = publishEndpoint;
        }
        public Task Consume(ConsumeContext<StockReservedEvent> context)
        {
            if (true)
            {
                PaymentCompletedEvent paymentCompletedEvent =new()
                {
                    OrderId = context.Message.OrderId
                };
                _publishEndpoint.Publish(paymentCompletedEvent);
                Console.WriteLine($"Payment completed for OrderId: {context.Message.OrderId} with TotalPrice: {context.Message.TotalPrice}");
            }
            else
            {
                PaymentFailedEvent paymentFailedEvent = new()
                {
                    OrderId = context.Message.OrderId,
                    Message = "Payment failed due to insufficient funds."
                };
                _publishEndpoint.Publish(paymentFailedEvent);
                Console.WriteLine($"Payment failed for OrderId: {context.Message.OrderId} with TotalPrice: {context.Message.TotalPrice}");
            }

            return Task.CompletedTask;
        }
    }
}
