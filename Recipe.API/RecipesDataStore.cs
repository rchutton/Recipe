using Recipe.API.Models;

namespace Recipe.API
{
    public class RecipesDataStore
    {
        public List<RecipeDto> Recipes { get; set; }

        public static RecipesDataStore Current { get; } = new RecipesDataStore();

        public RecipesDataStore()
        {
            Recipes = new List<RecipeDto>
            {
                new RecipeDto 
                { 
                    Id = 1, 
                    Title = "Spaghetti Bolognese", 
                    Description = "A classic Italian pasta dish.", 
                    IsFavourite = true,
                    Ingredients = new List<IngredientDto>
                    {
                        new IngredientDto { Id = 1, Name = "Spaghetti", Quantity = "200", Unit = "grams"},
                        new IngredientDto { Id = 2, Name = "Ground Beef", Quantity = "300", Unit = "grams"},
                        new IngredientDto { Id = 3, Name = "Tomato Sauce", Quantity = "150", Unit = "ml"},
                        new IngredientDto { Id = 4, Name = "Onion", Quantity = "1", Unit = "piece" },
                        new IngredientDto { Id = 5, Name = "Garlic", Quantity = "2", Unit = "cloves" }
                    }
                },
                new RecipeDto 
                { 
                    Id = 2, 
                    Title = "Chicken Curry", 
                    Description = "A spicy and flavorful chicken dish.", 
                    IsFavourite = false,
                    Ingredients = new List<IngredientDto>
                    {
                        new IngredientDto { Id = 6, Name = "Chicken", Quantity = "500", Unit = "grams" },
                        new IngredientDto { Id = 7, Name = "Curry Powder", Quantity = "2", Unit = "tablespoons" },
                        new IngredientDto { Id = 8, Name = "Coconut Milk", Quantity = "400", Unit = "ml" },
                        new IngredientDto { Id = 9, Name = "Onion", Quantity = "1", Unit = "piece" },
                        new IngredientDto { Id = 10, Name = "Garlic", Quantity = "3", Unit = "cloves" }
                    }
                },
                new RecipeDto 
                { 
                    Id = 3, 
                    Title = "Vegetable Stir Fry", 
                    Description = "A quick and healthy vegetable dish.", 
                    IsFavourite = false,
                    Ingredients = new List<IngredientDto>
                    {
                        new IngredientDto { Id = 11, Name = "Mixed Vegetables", Quantity = "300", Unit = "grams" },
                        new IngredientDto { Id = 12, Name = "Soy Sauce", Quantity = "50", Unit = "ml" },
                        new IngredientDto { Id = 13, Name = "Garlic", Quantity = "2", Unit = "cloves" },
                        new IngredientDto { Id = 14, Name = "Ginger", Quantity = "1", Unit = "inch" }
                    }
                },
                new RecipeDto 
                { 
                    Id = 4, 
                    Title = "Beef Tacos", 
                    Description = "Delicious beef tacos with fresh toppings.", 
                    IsFavourite = false,
                    Ingredients = new List<IngredientDto>
                    {
                        new IngredientDto { Id = 15, Name = "Ground Beef", Quantity = "300", Unit = "grams" },
                        new IngredientDto { Id = 16, Name = "Taco Shells", Quantity = "8", Unit = "pieces" },
                        new IngredientDto { Id = 17, Name = "Lettuce", Quantity = "100", Unit = "grams" },
                        new IngredientDto { Id = 18, Name = "Tomato", Quantity = "1", Unit = "piece" },
                        new IngredientDto { Id = 19, Name = "Cheese", Quantity = "50", Unit = "grams" }
                    }
                }
            };
        }

    }
}
