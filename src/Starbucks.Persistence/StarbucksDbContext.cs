using Microsoft.EntityFrameworkCore;
using Starbucks.Domain;

namespace Starbucks.Persistence;

public class StarbucksDbContext(DbContextOptions options) : DbContext(options)
{
    public required DbSet<Category> Categories { get; set; }
    public required DbSet<Coffe> Coffes { get; set; }
    public required DbSet<Ingredient> Ingredients { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Category>()
        .HasMany(c => c.Coffes) //Una categoria tiene muchos cafes
        .WithOne(c => c.Category)//Un cafe tiene una categoria
        .HasForeignKey(c => c.CategoryId) //La clave foranea es CategoryId en Coffe
        .IsRequired()//La relacion es obligatoria
        .OnDelete(DeleteBehavior.Cascade); //Si se elimina una categoria, se eliminan sus cafes

        modelBuilder.Entity<Coffe>()
        .Property( c => c.Price ) //Tomamos la propiedad Price de Coffe
        .HasPrecision(10,2); //Definimos la precision del decimal (10 digitos en total, 2 decimales)

        modelBuilder.Entity<Coffe>()
        .HasMany(c => c.Ingredients) //Un cafe tiene muchos ingredientes
        .WithMany(i => i.Coffes) //Un ingrediente pertenece a muchos cafes
        .UsingEntity<CoffeIngredient>( //Definimos la tabla intermedia CoffeIngredient
            j => j //Configuracion de la relacion con Ingredient
                .HasOne(ci => ci.Ingredient) //Un CoffeIngredient tiene un Ingredient
                .WithMany(i => i.CoffeIngredients) //Un Ingredient tiene muchos CoffeIngredients
                .HasForeignKey(ci => ci.IngredientId), //La clave foranea es IngredientId
            j => j //Configuracion de la relacion con Coffe
                .HasOne(ci => ci.Coffe) //Un CoffeIngredient tiene un Coffe
                .WithMany(c => c.CoffeIngredients) //Un Coffe tiene muchos CoffeIngredients
                .HasForeignKey(ci => ci.CoffeId), //La clave foranea es CoffeId
            j => //Configuracion adicional de la tabla intermedia
            {
                j.HasKey(ci => new { ci.CoffeId, ci.IngredientId }); //Clave primaria compuesta
            }
        );

        modelBuilder.Entity<Category>()
            .HasData( GetCategories() );
    }

    private IEnumerable<Category> GetCategories()
    {
       return Enum.GetValues<CategoryEnum>().Select( p => Category.Create((int)p ));
    }
}   

