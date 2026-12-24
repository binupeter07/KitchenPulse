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
    public async Task<List<DishResponse>> GetAll()
    {
        var dishes = await _dishQueries.GetAllAsync();
        return dishes;
    }
}
