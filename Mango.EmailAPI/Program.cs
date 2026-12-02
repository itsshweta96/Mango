using Mango.EmailAPI.Data;
using Mango.EmailAPI.Messaging;
using Mango.EmailAPI.Services;
using Mango.EmailAPI.Services.IServices;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.


builder.Services.AddDbContext<ApplicationDbContext>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
optionsBuilder.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));

builder.Services.AddSingleton<IEmailService>(new EmailService(optionsBuilder.Options));
builder.Services.AddControllers();
builder.Services.AddHostedService<AzureServiceBusConsumer>();//using Mango.EmailAPI.Messaging;
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();

}

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();

app.Run();
