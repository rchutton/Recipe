using System.ComponentModel.DataAnnotations;

namespace Recipe.API.Controllers
{
    public class RecipeForUpdateDto
    {
        [Required(ErrorMessage = "Title is required")]
        [MaxLength(50)]
        public string Title { get; set; }
        public string? Description { get; set; }
        public bool IsFavourite { get; set; } = false;
    }
}