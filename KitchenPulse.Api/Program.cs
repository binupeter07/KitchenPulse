using KitchenPulse.Application.Common;   
using KitchenPulse.Application.Dishes;
using KitchenPulse.Application.Ingredients;
using KitchenPulse.Application.Sites;
using KitchenPulse.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<KitchenPulseDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("KitchenPulse")));

builder.Services.AddScoped<IKitchenPulseDbContext>(sp => sp.GetRequiredService<KitchenPulseDbContext>());  
builder.Services.AddScoped<DishQueries>();
builder.Services.AddScoped<SiteQueries>();
builder.Services.AddScoped<IngredientQueries>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<KitchenPulseDbContext>();
    await DevelopmentDataSeeder.SeedAsync(db);

    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
