using KitchenPulse.Application.Common;
using Microsoft.EntityFrameworkCore;

namespace KitchenPulse.Application.Ingredients;

public sealed class IngredientQueries
{
    private readonly IKitchenPulseDbContext _db;

    public IngredientQueries(IKitchenPulseDbContext db)
    {
        _db = db;
    }

    public async Task<List<IngredientResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        var ingredients = await _db.Ingredients
            .AsNoTracking()
            .OrderBy(i => i.Name)
            .ToListAsync(cancellationToken);

        return ingredients
            .Select(i => new IngredientResponse(i.Id, i.Name, i.Allergens.OrderBy(a => a).ToList()))
            .ToList();
    }
}
