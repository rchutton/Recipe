namespace Recipe.API.Models
{
    public class IngredientDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Quantity { get; set; }
        public string Unit { get; set; } // e.g., grams, cups, tablespoons

    }
}
