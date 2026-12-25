using KitchenPulse.Application.Common;
using KitchenPulse.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace KitchenPulse.Application.Dishes;

public sealed class DishQueries
{
    private readonly IKitchenPulseDbContext _db;

    public DishQueries(IKitchenPulseDbContext db)
    {
        _db = db;
    }

    public async Task<List<DishResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await _db.Dishes
            .OrderBy(d => d.Name)
            .Select(d => new DishResponse(d.Id, d.Name, d.Description, d.Price, d.Station))
            .ToListAsync(cancellationToken);
    }

    public async Task<DishDetailResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var dish = await _db.Dishes
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.Id == id, cancellationToken);

        if (dish is null)
        {
            return null;
        }

        return new DishDetailResponse(dish.Id, dish.Name, dish.Description, dish.Price, dish.Station, dish.Allergens.OrderBy(a => a).ToList());
    }
}
