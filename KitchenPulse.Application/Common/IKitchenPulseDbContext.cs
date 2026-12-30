using KitchenPulse.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace KitchenPulse.Application.Common;

public interface IKitchenPulseDbContext
{
    DbSet<Dish> Dishes { get; }
    DbSet<Site> Sites { get; }
    DbSet<Ingredient> Ingredients { get; }
    DbSet<Order> Orders { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
