CONTEXT:
We need a new API to show all the ingredients. Right now there are three APIs:
GET /dishes, GET /dishes/{id} and GET /sites. Follow the same pattern as these.
Look at these files and copy their style: #DishResponse.cs, #DishQueries.cs,
#DishesController.cs, #SiteQueries.cs, #SitesController.cs, #IKitchenPulseDbContext.cs
and #Program.cs.

There is one big difference from Sites. In #Ingredient.cs, Allergens is not a column in the
database. It is worked out in C# from the private list _allergens, and EF ignores it
(see #IngredientConfiguration.cs). So you can't use i.Allergens inside a Select.
It will build fine, but it will crash when the API runs.
Instead, load the full ingredients with AsNoTracking first, and then make the responses in C#,
the same way GetByIdAsync does it in #DishQueries.cs. EF loads each ingredient's allergens
together with it. Loading the full list is okay here because there are only a few hundred
ingredients, not millions like orders.

The database already has 13 ingredients from the seeder, so we don't need any new sample data.

GOAL:
When I call GET /ingredients, I should get every ingredient with its Id, Name and allergens,
sorted by name.

RULES:
Application:
- Make a new record IngredientResponse in Application/Ingredients. It has Guid Id, string Name
  and IReadOnlyList<Allergen> Allergens. Write it in one line with no body, like DishResponse.
- Make a new class IngredientQueries in Application/Ingredients. It should be public sealed
  and look like DishQueries. Its constructor takes IKitchenPulseDbContext.
- Add GetAllAsync(CancellationToken cancellationToken). It returns Task<List<IngredientResponse>>.
  Load the ingredients with AsNoTracking, sort them by Name, then call ToListAsync with the token.
  After that, turn each ingredient into an IngredientResponse in C#.
- Sort each ingredient's allergens with OrderBy(a => a).ToList(), the same as in
  DishQueries.GetByIdAsync. If an ingredient has no allergens, give an empty list, never null.
- In #IKitchenPulseDbContext.cs, make sure there is DbSet<Ingredient> Ingredients { get; }.
  Don't add anything else. KitchenPulseDbContext already has Ingredients, so don't change it.

Api:
- Make a new controller IngredientsController in Api/Controllers. The name must be plural,
  so the URL is /ingredients. Make it like SitesController: [Route("[controller]")],
  [ApiController], public, inherits ControllerBase, and takes IngredientQueries in the constructor.
- Add GetAll(CancellationToken cancellationToken). It returns Task<List<IngredientResponse>>
  and passes the token to IngredientQueries. Don't put any logic in the controller.
  Don't add ProducesResponseType, because it always returns 200.
- In #Program.cs, register IngredientQueries as scoped, next to DishQueries and SiteQueries.

Style:
- Use file-scoped namespaces, sealed classes and async everywhere.
  Method names end with Async in Application, but not in the controller.

ACCEPTANCE:
- The solution builds with 0 errors and no new warnings.
- All the existing tests still pass, and none of them are changed.
- I will test it myself after starting the API:
  - GET /ingredients gives 200 with 13 ingredients, sorted by name.
    The first one is "Batter mix" and the last one is "Whole milk".
  - "Brioche bun" shows ["Gluten", "Eggs", "Milk"] in that order.
  - "Caesar dressing" shows ["Eggs", "Fish", "Milk", "Mustard"] in that order.
  - "Beef patty" shows [], an empty list, not null.
  - GET /dishes and GET /sites still work the same as before.
  - The Scalar page shows Ingredients with GET /Ingredients.

OUT OF SCOPE:
- Don't make GET /ingredients/{id}, and no POST, PUT or DELETE.
- Don't add Unit, StorageType or ExtraPortion to the response.
- Don't change the seeder, the Domain, KitchenPulseDbContext or any configuration.
- Don't change DishQueries, SiteQueries or their controllers.
- Don't make or run migrations, and don't run Update-Database. We don't need any.
- Don't add any NuGet packages.
- Don't change any existing test.

STEPS:
1. Tell me your plan first and wait for my OK.
2. Add IngredientResponse and IngredientQueries, and check the Ingredients line in
   IKitchenPulseDbContext. Build it and wait for my OK.
3. Add IngredientsController and register it in Program.cs. Build it, run all the tests
   and tell me the result.