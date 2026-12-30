using KitchenPulse.Application.Common;
using KitchenPulse.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace KitchenPulse.Application.Orders;

public sealed class CreateOrder
{
    private readonly IKitchenPulseDbContext _db;

    public CreateOrder(IKitchenPulseDbContext db)
    {
        _db = db;
    }

    public async Task<CreateOrderResponse> ExecuteAsync(CreateOrderRequest request, CancellationToken cancellationToken)
    {
        // Step 1: the site must exist
        var siteExists = await _db.Sites
            .AnyAsync(s => s.Id == request.SiteId, cancellationToken);

        if (!siteExists)
        {
            throw new ArgumentException($"Site with ID {request.SiteId} does not exist.", nameof(request.SiteId));
        }

        // Step 2: load every dish in the order with one query
        var dishIds = request.Lines
            .Select(l => l.DishId)
            .Distinct()
            .ToList();

        var dishes = await _db.Dishes
            .Where(d => dishIds.Contains(d.Id))
            .ToListAsync(cancellationToken);

        if (dishes.Count != dishIds.Count)
        {
            throw new ArgumentException("One or more dishes do not exist.", nameof(request.Lines));
        }

        // Step 3: load every removed ingredient with one query
        var removedIngredientIds = request.Lines
            .SelectMany(l => l.RemovedIngredientIds ?? [])
            .Distinct()
            .ToList();

        var removedIngredients = await _db.Ingredients
            .Where(i => removedIngredientIds.Contains(i.Id))
            .ToListAsync(cancellationToken);

        if (removedIngredients.Count != removedIngredientIds.Count)
        {
            throw new ArgumentException("One or more removed ingredients do not exist.", nameof(request.Lines));
        }

        // Step 4: next order number

        const int maxAttempts = 3;

        for (var attempt = 1; ; attempt++)
        {

            var lastOrderNumber = await _db.Orders
                .Where(o => o.SiteId == request.SiteId
                         && o.BusinessDate == request.BusinessDate
                         && o.OrderType == request.OrderType)
                .MaxAsync(o => (int?)o.OrderNumber, cancellationToken) ?? 0;

            var nextOrderNumber = lastOrderNumber + 1;
            // Step 5: build the order through the Domain

            var order = BuildOrder(request, dishes, removedIngredients, nextOrderNumber);
            // Step 6: save

            _db.Orders.Add(order);

            try
            {
                await _db.SaveChangesAsync(cancellationToken);
                return new CreateOrderResponse(order.Id, order.OrderNumber);

            }
            catch (DbUpdateException) when (attempt < maxAttempts)
            {
                var numberTaaken = await _db.Orders
                    .AnyAsync(o => o.SiteId == request.SiteId
                              && o.BusinessDate == request.BusinessDate
                              && o.OrderType == request.OrderType
                              && o.OrderNumber == nextOrderNumber, cancellationToken);

                if (!numberTaaken)
                {
                    throw;
                }

                _db.Orders.Remove(order);
            }
        }
    }

    private static Order BuildOrder(CreateOrderRequest request, List<Dish> dishes, List<Ingredient> removedIngredients, int nextOrderNumber)
    {
        var order = new Order(request.SiteId, nextOrderNumber, request.Table, DateTime.UtcNow, request.OrderType, request.BusinessDate);

        var dishesById = dishes.ToDictionary(d => d.Id);

        foreach (var lineRequest in request.Lines)
        {
            var removed = lineRequest.RemovedIngredientIds?
            .Select(r => removedIngredients.First(i => i.Id == r))
            .ToList();

            var dish = dishesById[lineRequest.DishId];
            var line = order.AddDish(dish, lineRequest.Quantity, removed, lineRequest.Course);

            foreach (var allergy in lineRequest.Allergies ?? [])
            {
                line.AddCustomerAllergy(allergy);
            }
        }

        return order;
    }
}