using Microsoft.EntityFrameworkCore;
using SentryPay.WalletService.Consumers;
using SentryPay.WalletService.Data;
using SentryPay.WalletService.Producers.Implementation;
using SentryPay.WalletService.Producers.Interface;
using SentryPay.WalletService.Repositories.Implementation;
using SentryPay.WalletService.Repositories.Interface;
using SentryPay.WalletService.Services.Implementation;
using SentryPay.WalletService.Services.Interface;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<WalletDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("Postgres"));
});

builder.Services.AddScoped<IWalletRepository, WalletRepository>();
builder.Services.AddScoped<IWalletService, WalletService>();

builder.Services.AddHostedService<PaymentCompletedConsumer>();
builder.Services.AddSingleton<IKafkaProducer, KafkaProducer>();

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
