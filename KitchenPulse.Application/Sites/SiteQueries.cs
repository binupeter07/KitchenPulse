using KitchenPulse.Application.Common;
using Microsoft.EntityFrameworkCore;

namespace KitchenPulse.Application.Sites;

public sealed class SiteQueries
{
    private readonly IKitchenPulseDbContext _db;

    public SiteQueries(IKitchenPulseDbContext db)
    {
        _db = db;
    }

    public async Task<List<SiteResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await _db.Sites
            .OrderBy(s => s.Name)
            .Select(s => new SiteResponse(s.Id, s.Name))
            .ToListAsync(cancellationToken);
    }


    
}
