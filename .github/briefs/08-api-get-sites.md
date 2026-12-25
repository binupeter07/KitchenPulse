CONTEXT:
The API has two endpoints built by hand, GET /dishes and GET /dishes/{id}.
They are the pattern for every read endpoint. Follow them exactly:
#DishResponse.cs, #DishQueries.cs, #DishesController.cs, #IKitchenPulseDbContext.cs
and the registrations in #Program.cs.

Site (#Site.cs) has only Id and Name, so its list can use Select, like GetAllAsync
in DishQueries. Site is already stored in SQL Server (#SiteConfiguration.cs).

The development database has no sites yet. #DevelopmentDataSeeder.cs only adds the menu
(ingredients and dishes), and it returns at once when dishes already exist, so anything
added below that check would never run on a database that already has dishes.

GOAL:
GET /sites returns every site with its Id and Name, sorted by name, and the development
database is seeded with two sites, so the endpoint shows real data.

RULES:
Application:
- New record Application/Sites/SiteResponse.cs: public sealed record SiteResponse(Guid Id, string Name).
  One line, no body (like DishResponse).
- New class Application/Sites/SiteQueries.cs, public sealed, shaped like DishQueries:
  - Constructor takes IKitchenPulseDbContext.
  - GetAllAsync(CancellationToken cancellationToken) returns Task<List<SiteResponse>>:
    OrderBy Name, Select into SiteResponse, ToListAsync(cancellationToken).
- #IKitchenPulseDbContext.cs: add DbSet<Site> Sites { get; }.
  Add nothing else. KitchenPulseDbContext already has Sites, so it needs no change.

Api:
- New controller Api/Controllers/SitesController.cs, shaped like DishesController:
  [Route("[controller]")], [ApiController], public, takes SiteQueries in its constructor.
  - GET /sites: GetAll(CancellationToken cancellationToken), returns Task<List<SiteResponse>>,
    passes the token down. No logic in the controller. No ProducesResponseType
    (it only ever returns 200).
- #Program.cs: register SiteQueries as scoped, next to DishQueries.

Seeder (#DevelopmentDataSeeder.cs):
- Split SeedAsync into two private methods, each with its own "already there?" check:
  - SeedSitesAsync: if there are no sites, add "Athlone" and "Waterford" and save.
  - SeedMenuAsync: the existing ingredients and dishes code, moved here unchanged,
    with the existing check on dishes.
- SeedAsync calls SeedSitesAsync, then SeedMenuAsync. Its signature doesn't change,
  so Program.cs needs no change for the seeder.
- Create sites with the Site constructor (new Site("Athlone")), never by setting properties.

Style:
- File-scoped namespaces, sealed classes, async all the way, names ending in Async
  in Application but not in the controller.

ACCEPTANCE:
- The solution builds with 0 errors and 0 new warnings.
- All existing tests in KitchenPulse.Domain.Tests and KitchenPulse.Infrastructure.Tests
  still pass, unchanged.
- I will check by hand, after starting the API on my existing database:
  - GET /sites returns 200 with Athlone and Waterford, in that order, each with a real Id.
  - Restarting the API does not add the sites a second time.
  - GET /dishes still returns the same 7 dishes (the menu was not seeded again).
  - The Scalar page (/scalar) shows Sites with GET /Sites.

OUT OF SCOPE:
- No GET /sites/{id}, and no POST, PUT or DELETE.
- Don't change the Domain, KitchenPulseDbContext or any configuration.
- Don't change the dishes or ingredients being seeded.
- Don't create or run migrations, and don't run Update-Database. None are needed.
- Don't add NuGet packages.
- Don't change any existing test.

STEPS:
1. Explain your plan. Wait for my OK.
2. Add SiteResponse, SiteQueries and the Sites line in IKitchenPulseDbContext. Build. Wait for my OK.
3. Add SitesController and the registration in Program.cs. Build. Wait for my OK.
4. Split the seeder and add the two sites. Build, run all tests, and tell me the result.