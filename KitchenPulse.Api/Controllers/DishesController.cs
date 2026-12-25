using KitchenPulse.Application.Dishes;
using Microsoft.AspNetCore.Mvc;

namespace KitchenPulse.Api.Controllers;

[Route("[controller]")]
[ApiController]
public class DishesController : ControllerBase
{
    private readonly DishQueries _dishQueries;

    public DishesController(DishQueries dishQueries)
    {
        _dishQueries = dishQueries;
    }

    [HttpGet]
    public async Task<List<DishResponse>> GetAll(CancellationToken cancellationToken)
    {
        var dishes = await _dishQueries.GetAllAsync(cancellationToken);
        return dishes;
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DishDetailResponse>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var dish = await _dishQueries.GetByIdAsync(id, cancellationToken);
        if (dish is null)
        {
            return NotFound();
        }
        return dish;
    }
}
