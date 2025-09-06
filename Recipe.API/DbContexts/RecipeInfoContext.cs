using Microsoft.EntityFrameworkCore;
using Recipe.API.Entities;

namespace Recipe.API.DbContexts
{
    public class RecipeInfoContext : DbContext
    {
        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Entities.Recipe> Recipes { get; set; }

        public DbSet<Ingredient> Ingredients { get; set; }

        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    if (!optionsBuilder.IsConfigured)
        //    {
        //        optionsBuilder.UseSqlite("connectionstring");

        //        base.OnConfiguring(optionsBuilder);
        //    }
        //}

        public RecipeInfoContext(DbContextOptions<RecipeInfoContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasIndex(e => e.Username).IsUnique();
                entity.HasIndex(e => e.Email).IsUnique();
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("datetime('now')");
            });    
            
            //modelBuilder.Entity<User>().HasData(
            //    new User
            //    {
            //        Id = 1,
            //        Username = "admin",
            //        // This is the hash for "Admin123!" - DO NOT use in production
            //        PasswordHash = "$2a$11$8Z9QX5JrJ5F1kV7wE8X.VuJ7QpD8K2F1nN5L6P9R3S8T4U7V2W9X0Y",
            //        FirstName = "Admin",
            //        LastName = "User",
            //        Email = "admin@recipeapi.com",
            //        Role = "Admin",
            //        CreatedAt = new DateTime(2025, 8, 20, 0, 0, 0, DateTimeKind.Utc),
            //        IsActive = true
            //    }
            //);


            modelBuilder.Entity<Entities.Recipe>()
                .HasData(
                new Entities.Recipe(1, "Spaghetti Bolognese", "A classic Italian pasta dish with a rich meat sauce.", false),
                new Entities.Recipe(2, "Chicken Curry", "A spicy and flavorful chicken dish with aromatic spices.", false),
                new Entities.Recipe(3, "Vegetable Stir Fry", "A quick and healthy vegetable dish with a mix of colorful veggies.", false),
                new Entities.Recipe(4, "Beef Tacos", "Delicious tacos filled with seasoned beef and fresh toppings.", false));

            modelBuilder.Entity<Ingredient>()
                .HasData(
                new Ingredient(-1, "Spaghetti", "200", "grams", 1),
                new Ingredient(-2, "Ground Beef", "300", "grams", 1),
                new Ingredient(-3, "Tomato Sauce", "150", "ml", 1),
                new Ingredient(-4, "Onion", "1", "piece", 1),
                new Ingredient(-5, "Garlic", "2", "cloves", 1),
                new Ingredient(-6, "Chicken", "500", "grams", 2),
                new Ingredient(-7, "Curry Powder", "2", "tablespoons", 2),
                new Ingredient(-8, "Coconut Milk", "400", "ml", 2),
                new Ingredient(-9, "Onion", "1", "piece", 2),
                new Ingredient(-10, "Garlic", "3", "cloves", 2),
                new Ingredient(-11, "Mixed Vegetables", "300", "grams", 3),
                new Ingredient(-12, "Soy Sauce", "50", "ml", 3),
                new Ingredient(-13, "Garlic", "2", "cloves", 3),
                new Ingredient(-14, "Ginger", "1", "inch", 3),
                new Ingredient(-15, "Ground Beef for Tacos", "250", "grams", 4),
                new Ingredient(-16, "Taco Shells", "8-10 pieces", "", 4));

            base.OnModelCreating(modelBuilder);
        }
    }
}
