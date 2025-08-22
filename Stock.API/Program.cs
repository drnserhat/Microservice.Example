using MassTransit;
using MongoDB.Driver;
using Shared;
using Stock.API.Consumers;
using Stock.API.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddMassTransit(cfg =>
{
    cfg.AddConsumer<OrderCreatedEventConsumer>();

    cfg.UsingRabbitMq((context, config) =>
    {
        config.Host(builder.Configuration["RabbitMQ"]);
        config.ConfigureEndpoints(context);
        config.ReceiveEndpoint(RabbitMQSettings.Stock_OrderCreatedEventQueue, e => e.ConfigureConsumer<OrderCreatedEventConsumer>(context));
    });
});

builder.Services.AddSingleton<Stock.API.Services.MongoDBService>();
#region Harici - mongoDB veritabanýna veri ekleme
using IServiceScope scope = builder.Services.BuildServiceProvider().CreateScope();
MongoDBService mongoDBService = scope.ServiceProvider.GetService<Stock.API.Services.MongoDBService>();
var collection = mongoDBService.GetCollection<Stock.API.Models.Entities.Stock>();
if (!collection.Find(s => true).Any())
{
    await collection.InsertOneAsync(new() { ProductId = "B540F1F3-0516-BF4D-BC02-A38705A2195B", Count = 2000 });
    await collection.InsertOneAsync(new() { ProductId = "4AB26FC4-2EED-2B47-807A-5B585C408C8B", Count = 5000 });
    await collection.InsertOneAsync(new() { ProductId = "D4A0BA4A-B3CE-5340-95F0-9DD311020D56", Count = 1000 });
    await collection.InsertOneAsync(new() { ProductId = "66C4563F-4142-BF4E-BF5C-B369FEC70716", Count = 500 });
    await collection.InsertOneAsync(new() { ProductId = "5D2EFD51-1CFF-FB44-86DF-71B8BEFB8530", Count = 3000 });
}
#endregion
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
