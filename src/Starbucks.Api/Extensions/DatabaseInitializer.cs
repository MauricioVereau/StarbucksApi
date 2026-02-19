using Humanizer;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Starbucks.Api.Resources;
using Starbucks.Domain;
using Starbucks.Persistence;

namespace Starbucks.Api.Extensions;

public static class DatabaseInitializer
{
    public static async Task AppyMigration(this IApplicationBuilder builder, IWebHostEnvironment? environment)
    {
        using (var scope = builder.ApplicationServices.CreateScope())
        {
            var services = scope.ServiceProvider;
            var loggerFactory = services.GetRequiredService<ILoggerFactory>();

            try
            {
                var context = services.GetRequiredService<StarbucksDbContext>();
                await context.Database.MigrateAsync();
                await SeedData(context, environment);
            }
            catch (Exception ex)
            {
                var logger = loggerFactory.CreateLogger<Program>();
                logger.LogError(ex, "Error en la migración de la base de datos");
            }
        }
    }

    private static async Task SeedData(StarbucksDbContext context, IWebHostEnvironment? environment)
    {
        if (context.Coffes.Any())
        {
            return;
        }

        if (environment is null)
        {
            throw new Exception("El enviroment no se cargo");
        }

        var roothPath = environment.ContentRootPath;
        var fullPathCoffe = Path.Combine(roothPath, "Resources/coffe.json");

        var coffeDataText = await File.ReadAllTextAsync(fullPathCoffe);
        var data = JsonConvert.DeserializeObject<List<CoffeJson>>(coffeDataText) ?? Enumerable.Empty<CoffeJson>();


        var ingredientMaster = new List<Ingredient>();

        var coffeMaster = new List<Coffe>();

        var random = new Random();

        foreach (var coffeJson in data)
        {
            var IngredientsLocal = new List<Ingredient>();
            foreach (var ingr in coffeJson.Ingredients)
            {
                var ingredient = ingredientMaster
                                                 .Where(
                                                        s => 
                                                        string.Equals(
                                                        s.Name, ingr, 
                                                        StringComparison.CurrentCultureIgnoreCase))
                                                        .FirstOrDefault();

                if (ingredient is null)
                {
                    ingredient = new Ingredient
                    {
                        Id = Guid.NewGuid(),
                        Name = ingr
                    };
                    ingredientMaster.Add(ingredient);
                }
                IngredientsLocal.Add(ingredient);
            }

            var coffe = new Coffe   
            {
                Name = coffeJson.Title!,
                Description = coffeJson.Description,
                Imagen = coffeJson.Image,
                CategoryId = coffeJson.Category,
                Price = RandomPrice(random, 2, 15),
                Ingredients = IngredientsLocal
            };

            coffeMaster.Add(coffe);
        }

        await context.Ingredients.AddRangeAsync(ingredientMaster);
        await context.Coffes.AddRangeAsync(coffeMaster);

        await context.SaveChangesAsync();

        // var coffes = data.Select( json => new Coffe
        // {
        //     Id = json.CoffeId,
        //     Name = json.Title!,
        //     Description = json.Description,
        //     Price = 10,
        //     CategoryId = json.Category,
        //     Imagen = json.Image
        // }).ToArray();

        // await context.Coffes.AddRangeAsync(coffes);
        // await context.SaveChangesAsync();
    }

    private static decimal RandomPrice(Random random, double min, double max)
    {
        return
        Convert.ToDecimal(Math.Round(random.NextDouble() * Math.Abs(max - min) + min, 2));
    }
}
