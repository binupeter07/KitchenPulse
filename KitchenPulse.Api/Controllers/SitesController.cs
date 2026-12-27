
using KitchenPulse.Application.Sites;
using Microsoft.AspNetCore.Mvc;

namespace KitchenPulse.Api.Controllers;

[Route("[controller]")]
[ApiController]
public class SitesController: ControllerBase
{
    private readonly SiteQueries _siteQueries;

    public SitesController(SiteQueries siteQueries)
    {
        _siteQueries = siteQueries;
    }

    [HttpGet]
    public async Task<List<SiteResponse>> GetAll(CancellationToken cancellationToken)
    {
        var sites = await _siteQueries.GetAllAsync(cancellationToken);
        return sites;
    }


}
