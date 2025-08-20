using System.ComponentModel.DataAnnotations;

namespace Recipe.API.Controllers
{
    public class IngredientForUpdateDto
    {
        [Required(ErrorMessage = "You should provide a name value.")]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;
        public string? Quantity { get; set; }
        public string? Unit { get; set; }
    }
}