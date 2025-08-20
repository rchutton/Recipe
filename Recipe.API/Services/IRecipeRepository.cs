namespace Recipe.API.Services
{
    public interface IRecipeRepository
    {
        Task<IEnumerable<Entities.Recipe>> GetRecipesAsync();
        Task<Entities.Recipe?> GetRecipeAsync(int recipeId);
        void AddRecipe(Entities.Recipe recipe);
        void UpdateRecipe(Entities.Recipe recipe);
        void DeleteRecipe(Entities.Recipe recipe);
        Task<bool> SaveChangesAsync();

    }
}
