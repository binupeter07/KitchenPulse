using KitchenPulse.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using KitchenPulse.Application.Common;   
using KitchenPulse.Application.Dishes;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<KitchenPulseDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("KitchenPulse")));

builder.Services.AddScoped<IKitchenPulseDbContext>(sp => sp.GetRequiredService<KitchenPulseDbContext>());  
builder.Services.AddScoped<DishQueries>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
