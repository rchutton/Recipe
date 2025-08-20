using Recipe.API.Models;
using System.ComponentModel.DataAnnotations;

namespace Recipe.API.Controllers
{
    public class RecipeForCreationDto
    {
        [Required(ErrorMessage = "Title is required")]
        [MaxLength(50)]
        public string Title { get; set; }
        public string? Description { get; set; }
        public bool IsFavourite { get; set; } = false;
        public ICollection<IngredientDto> Ingredients { get; set; } = new List<IngredientDto>();
    }
}