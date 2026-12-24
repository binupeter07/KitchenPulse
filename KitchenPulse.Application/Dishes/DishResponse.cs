using KitchenPulse.Domain.Enums;

namespace KitchenPulse.Application.Dishes;

public sealed class DishResponse(Guid Id, string Name, string Description, decimal Price, Station Station)
{
    public Guid Id { get;  set; }
    public string Name { get;  set; }
    public string Description { get;  set; }
    public decimal Price { get;  set; }
    public Station Station { get; set; }
}
