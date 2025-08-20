namespace Recipe.API.Models
{
    public class RecipeDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string? Description { get; set; }
        public bool IsFavourite { get; set; } = false;

        public int NumberOfIngredients
        {
            get
            {
                return Ingredients.Count;
            }

        }

        public ICollection<IngredientDto> Ingredients { get; set; } = new List<IngredientDto>();

    }
}
