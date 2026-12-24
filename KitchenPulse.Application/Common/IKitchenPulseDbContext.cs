using KitchenPulse.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace KitchenPulse.Application.Common;

public interface IKitchenPulseDbContext
{
    DbSet<Dish> Dishes { get; }
}
