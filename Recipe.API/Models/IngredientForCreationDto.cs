using System.ComponentModel.DataAnnotations;

namespace Recipe.API.Models
{
    public class IngredientForCreationDto
    {
        [Required(ErrorMessage = "Name is required.")]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;
        public string? Quantity { get; set; }
        public string? Unit { get; set; } 

    }
}