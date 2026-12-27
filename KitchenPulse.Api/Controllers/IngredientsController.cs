using KitchenPulse.Application.Ingredients;
using Microsoft.AspNetCore.Mvc;

namespace KitchenPulse.Api.Controllers;

[Route("[controller]")]
[ApiController]
public class IngredientsController : ControllerBase
{
    private readonly IngredientQueries _ingredientQueries;

    public IngredientsController(IngredientQueries ingredientQueries)
    {
        _ingredientQueries = ingredientQueries;
    }

    [HttpGet]
    public async Task<List<IngredientResponse>> GetAll(CancellationToken cancellationToken)
    {
        return await _ingredientQueries.GetAllAsync(cancellationToken);
    }
}
