using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Recipe.API.Entities
{
    public class Recipe
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [MinLength(5)]
        [MaxLength(50)]
        public string Title { get; set; }

        [Required]
        [MinLength(10)]
        [MaxLength(200)]
        public string? Description { get; set; }
        public bool IsFavourite { get; set; } = false;
        public ICollection<Ingredient> Ingredients { get; set; } = new List<Ingredient>();

        public Recipe()
        {
        }

        public Recipe(int id, string title, string description, bool isFavourite)
        {
            Id = id;
            Title = title;
            Description = description;
            IsFavourite = isFavourite;
        }
    }
}
