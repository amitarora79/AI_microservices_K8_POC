using Microsoft.EntityFrameworkCore;
using PaymentService.Data;
using PaymentService.Models;
using PaymentService.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add DbContext
builder.Services.AddDbContext<PaymentsDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add DI for payment service
builder.Services.AddScoped<IPaymentService, PaymentService.Services.PaymentService>();
builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

// Background Service Bus subscription
var serviceProvider = app.Services;
var config = serviceProvider.GetRequiredService<IConfiguration>();
var serviceBusConnectionString = config["ServiceBus:ConnectionString"];
var topicName = config["ServiceBus:OrderTopic"] ?? "orders";
var subscriptionName = config["ServiceBus:PaymentSubscription"] ?? "payment-service";

if (!string.IsNullOrEmpty(serviceBusConnectionString))
{
    var client = new Azure.Messaging.ServiceBus.ServiceBusClient(serviceBusConnectionString);
    var processor = client.CreateProcessor(topicName, subscriptionName);
    var paymentService = serviceProvider.GetRequiredService<IPaymentService>();
    processor.ProcessMessageAsync += async args =>
    {
        var body = args.Message.Body.ToString();
        await paymentService.HandleOrderCreatedEventAsync(body);
        await args.CompleteMessageAsync(args.Message);
    };
    processor.ProcessErrorAsync += args => Task.CompletedTask;
    _ = processor.StartProcessingAsync();
}

app.Run();
