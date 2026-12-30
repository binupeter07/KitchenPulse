using KitchenPulse.Application.Orders;
using Microsoft.AspNetCore.Mvc;
namespace KitchenPulse.Api.Controllers;

[Route("[controller]")]
[ApiController]
public class OrdersController : ControllerBase
{
    private readonly CreateOrder _createOrder;
    private readonly OrderQueries _orderQueries;

    public OrdersController(CreateOrder createOrder, OrderQueries orderQueries)
    {
        _createOrder = createOrder;
        _orderQueries = orderQueries;
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrderResponse>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var response = await _orderQueries.GetByIdAsync(id, cancellationToken);
        if (response is null)
        {
            return NotFound();
        }
        return Ok(response);
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CreateOrderResponse>> Create(CreateOrderRequest request, CancellationToken cancellationToken)
    {
        var response = await _createOrder.ExecuteAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }
}

