using KitchenPulse.Application.Common;
using Microsoft.EntityFrameworkCore;

namespace KitchenPulse.Application.Dishes;

public sealed class DishQueries
{
    private readonly IKitchenPulseDbContext _db;

    public DishQueries(IKitchenPulseDbContext db)
    {
        _db = db;
    }

    public async Task<List<DishResponse>> GetAllAsync()
    {
        return await _db.Dishes
            .OrderBy(d => d.Name)
            .Select(d => new DishResponse(d.Id, d.Name, d.Description, d.Price, d.Station))
            .ToListAsync();
    }
}
