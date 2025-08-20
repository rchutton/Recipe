using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Recipe.API.Entities
{
    public class Ingredient
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Name { get; set; }
        public string Quantity { get; set; }
        public string Unit { get; set; } 
        
        [ForeignKey("RecipeId")]
        public Recipe? Recipe { get; set; } // Navigation property to the Recipe entity
        public int RecipeId { get; set; } // Foreign key to the recipe this ingredient belongs to

        public Ingredient(int id, string name, string quantity, string unit, int recipeId)
        {
            Id = id;
            Name = name;
            Quantity = quantity;
            Unit = unit;
            RecipeId = recipeId;
        }

        public Ingredient(string name, string quantity, string unit)
        {
            Name = name;
            Quantity = quantity;
            Unit = unit;
        }
    }
}
