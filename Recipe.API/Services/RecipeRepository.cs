using Microsoft.EntityFrameworkCore;
using Recipe.API.DbContexts;
using System.Runtime.CompilerServices;

namespace Recipe.API.Services
{
    public class RecipeRepository : IRecipeRepository
    {
        private readonly RecipeInfoContext _context;

        public RecipeRepository(RecipeInfoContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<IEnumerable<Entities.Recipe>> GetRecipesAsync()
        {
            return await _context.Recipes.ToListAsync();
        }

        public async Task<Entities.Recipe?> GetRecipeAsync(int recipeId)
        {
            return await _context.Recipes
                .Include(r => r.Ingredients)
                .FirstOrDefaultAsync(r => r.Id == recipeId);
        }

        public void AddRecipe(Entities.Recipe recipe)
        {

            if (recipe == null)
            {
                throw new ArgumentNullException(nameof(recipe));
            }
         
            _context.Recipes.Add(recipe);

        }
        public void UpdateRecipe(Entities.Recipe recipe)
        {
            if (recipe == null)
            {
                throw new ArgumentNullException(nameof(recipe));
            }
            // Logic to update the recipe in the database
            _context.Recipes.Update(recipe);
        }

        public void DeleteRecipe(Entities.Recipe recipe)
        {
            if (recipe == null)
            {
                throw new ArgumentNullException(nameof(recipe));
            }
            // Logic to delete the recipe from the database
            _context.Recipes.Remove(recipe);
        }
        public async Task<bool> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }

    }
}
