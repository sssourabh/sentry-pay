using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Polly;
using Polly.Extensions.Http;
using SentryPay.PaymentService.Clients.Implementation;
using SentryPay.PaymentService.Clients.Interface;
using SentryPay.PaymentService.Data;
using SentryPay.PaymentService.Infrastructure.Messaging.Implementation;
using SentryPay.PaymentService.Infrastructure.Messaging.Interface;
using SentryPay.PaymentService.Middleware;
using SentryPay.PaymentService.Repositories.Implementation;
using SentryPay.PaymentService.Repositories.Interfaces;
using SentryPay.PaymentService.Services.Implementation;
using SentryPay.PaymentService.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<PaymentDbContext>(options =>
{
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("Postgres"));
});

builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();
builder.Services.AddScoped<IPaymentIdempotencyRepository, PaymentIdempotencyRepository>();
builder.Services.AddScoped<IPaymentService, PaymentService>();
builder.Services.AddSingleton<IKafkaProducer, KafkaProducer>();

builder.Services.AddValidatorsFromAssemblyContaining<Program>();
builder.Services.AddHttpClient();
builder.Services.AddHttpClient<IWalletServiceClient, WalletServiceClient>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(5);
}).AddPolicyHandler(GetRetryPolicy());

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.MapControllers();

app.Run();

static IAsyncPolicy<HttpResponseMessage> GetRetryPolicy()
{
    return HttpPolicyExtensions.HandleTransientHttpError().WaitAndRetryAsync(3,
            retryAttempt =>
                TimeSpan.FromSeconds(
                    Math.Pow(2, retryAttempt)));
}
