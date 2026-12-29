using KitchenPulse.Application.Orders;
using Microsoft.AspNetCore.Mvc;
namespace KitchenPulse.Api.Controllers;

[Route("[controller]")]
[ApiController]
public class OrdersController : ControllerBase
{
    private readonly CreateOrder _createOrder;

    public OrdersController(CreateOrder createOrder)
    {
        _createOrder = createOrder;
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CreateOrderResponse>> Create(CreateOrderRequest request, CancellationToken cancellationToken)
    {
        var response = await _createOrder.ExecuteAsync(request, cancellationToken);
        return Created($"/orders/{response.Id}", response);
    }
}

