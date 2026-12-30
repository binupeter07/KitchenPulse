using KitchenPulse.Application.Common;
using Microsoft.EntityFrameworkCore;

namespace KitchenPulse.Application.Orders
{
    public sealed class OrderQueries
    {

        private readonly IKitchenPulseDbContext _db;

        public OrderQueries(IKitchenPulseDbContext db)
        {
            _db = db;
        }

        public async Task<OrderResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            var order = await _db.Orders
                .AsNoTracking()
                .FirstOrDefaultAsync(o => o.Id == id, cancellationToken);

            if (order is null)
            {
                return null;
            }

            return new OrderResponse(
                order.Id,
                order.OrderNumber,
                order.OrderType,
                order.Table,
                order.BusinessDate,
                order.PlacedAtUtc,
                order.Lines.Select(l => new OrderLineResponse(
                    l.Id,
                    l.Dish.Name,
                    l.Dish.Station,
                    l.Quantity,
                    l.Course,
                    l.IsSent,
                    l.IsDone,
                    l.Removed.Select(i => i.Name).ToList(),
                    l.CustomerAllergies.ToList()
                )).ToList()
            );
        }
    }
}
