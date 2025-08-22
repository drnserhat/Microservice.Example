using MassTransit;
using Microsoft.AspNetCore.Mvc.Formatters;
using MongoDB.Driver;
using Shared;
using Shared.Events;
using Shared.Messages;
using Stock.API.Services;
namespace Stock.API.Consumers
{
    public class OrderCreatedEventConsumer : IConsumer<OrderCreatedEvent>
    {
        IMongoCollection<Stock.API.Models.Entities.Stock> _stockCollection;
        private readonly ISendEndpointProvider _sendEndpointProvider;
        private IPublishEndpoint _publishEndpoint;
        public OrderCreatedEventConsumer(MongoDBService mongoDBService, ISendEndpointProvider sendEndpointProvider, IPublishEndpoint publishEndpoint)
        {
            _stockCollection = mongoDBService.GetCollection<Stock.API.Models.Entities.Stock>();
            _sendEndpointProvider = sendEndpointProvider;
            _publishEndpoint = publishEndpoint;
        }
        public async Task Consume(ConsumeContext<OrderCreatedEvent> context)
        {
            List<bool> stockResult = new();
            foreach (OrderItemMessage item in context.Message.OrderItems)
            {
                stockResult.Add((await _stockCollection.FindAsync(s => s.ProductId == item.ProductId && s.Count >= item.Count)).Any());
            }
            if (stockResult.TrueForAll(sr => sr.Equals(true)))
            {
                foreach (OrderItemMessage item in context.Message.OrderItems)
                {
                    Stock.API.Models.Entities.Stock stock = await _stockCollection.Find(s => s.ProductId == item.ProductId.ToString()).FirstOrDefaultAsync();

                    stock.Count -= item.Count;
                    await _stockCollection.FindOneAndReplaceAsync(s => s.ProductId == stock.ProductId, stock);

                }
                StockReservedEvent stockReserveEvent = new()
                {
                    OrderId = context.Message.OrderId,
                    BuyerId = context.Message.BuyerId,
                    TotalPrice = context.Message.TotalPrice
                };
                ISendEndpoint sendEndpoint = await _sendEndpointProvider.GetSendEndpoint(new Uri($"queue:{RabbitMQSettings.Payment_StockReservedEventQueue}"));
                await sendEndpoint.Send(stockReserveEvent);
                await Console.Out.WriteLineAsync($"Stock reserved for OrderId: {context.Message.OrderId} with TotalPrice: {context.Message.TotalPrice}");
            }
            else
            {
                StockNotReservedEvent stockNotReservedEvent = new()
                {
                    OrderId = context.Message.OrderId,
                    BuyerId = context.Message.BuyerId,
                    Message = "..."
                };
                await _publishEndpoint.Publish(stockNotReservedEvent);

                await Console.Out.WriteLineAsync($"Stock not reserved for OrderId: {context.Message.OrderId} with TotalPrice: {context.Message.TotalPrice}");
            }
            //return Task.CompletedTask;
        }
    }

}
