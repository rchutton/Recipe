using Microsoft.AspNetCore.Mvc;
using Recipe.API.Models;
using Recipe.API.Services;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Authorization;

namespace Recipe.API.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/recipes")]
    public class RecipesController : ControllerBase
    {
        private readonly ILogger<RecipesController> _logger;
        private readonly IRecipeRepository _recipeRepository;
        private readonly LocalMailService _mailService;

        public RecipesController(ILogger<RecipesController> logger,
            LocalMailService mailService,
            IRecipeRepository recipeRepository)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _mailService = mailService ?? throw new ArgumentNullException(nameof(mailService));
            _recipeRepository = recipeRepository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<RecipeDto>>> GetRecipes([FromQuery] string? search, [FromQuery] bool? isFavourite)
        {
            var recipes = await _recipeRepository.GetRecipesAsync();

            if (!string.IsNullOrEmpty(search))
            {
                recipes = recipes.Where(r =>
                    r.Title.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    r.Description.Contains(search, StringComparison.OrdinalIgnoreCase));
            }

            if (isFavourite.HasValue && isFavourite.Value)
            {
                recipes = recipes.Where(r => r.IsFavourite);
            }

            var recipesToReturn = new List<RecipeDto>();
            foreach (var recipe in recipes)
            {
                recipesToReturn.Add(new RecipeDto
                {
                    Id = recipe.Id,
                    Title = recipe.Title,
                    Description = recipe.Description,
                    IsFavourite = recipe.IsFavourite,
                    Ingredients = recipe.Ingredients.Select(i => new IngredientDto
                    {
                        Id = i.Id,
                        Name = i.Name,
                        Quantity = i.Quantity,
                        Unit = i.Unit
                    }).ToList()
                });
            }
            return Ok(recipesToReturn);
        }

        [HttpGet("{recipeId}", Name = "GetRecipe")]
        public async Task<ActionResult<RecipeDto>> GetRecipe(int recipeId)
        {
            var recipe = await _recipeRepository.GetRecipeAsync(recipeId);
            
            if (recipe == null)
            {
                return NotFound();
            }

            var recipeToReturn = new RecipeDto
            {
                Id = recipe.Id,
                Title = recipe.Title,
                Description = recipe.Description,
                IsFavourite = recipe.IsFavourite,
                Ingredients = recipe.Ingredients.Select(i => new IngredientDto
                {
                    Id = i.Id,
                    Name = i.Name,
                    Quantity = i.Quantity,
                    Unit = i.Unit
                }).ToList()
            };

            if (recipeToReturn == null)
            {
                return NotFound();
            }

            return Ok(recipeToReturn);
        }

        [HttpPost]
        public async Task<ActionResult<RecipeDto>> CreateRecipe(RecipeForCreationDto recipe)
        {
            if (recipe == null)
            {
                return BadRequest("Recipe cannot be null.");
            }

            var newRecipe = new Entities.Recipe
            {
                Title = recipe.Title,
                Description = recipe.Description,
                IsFavourite = recipe.IsFavourite,
                Ingredients = recipe.Ingredients.Select(i => new Entities.Ingredient
                (
                    i.Name,
                    i.Quantity,
                    i.Unit
                )).ToList()
            };

            _recipeRepository.AddRecipe(newRecipe);
            await _recipeRepository.SaveChangesAsync();

            _mailService.Send("New Recipe Created", $"A new recipe '{newRecipe.Title}' has been created.");

            var newRecipeDto = new RecipeDto
            {
                Id = newRecipe.Id,
                Title = recipe.Title,
                Description = recipe.Description,
                IsFavourite = recipe.IsFavourite,
                Ingredients = newRecipe.Ingredients.Select(i => new IngredientDto
                {
                    Id = i.Id,
                    Name = i.Name,
                    Quantity = i.Quantity,
                    Unit = i.Unit
                }).ToList()
            };

            return CreatedAtRoute("GetRecipe", new { recipeId = newRecipeDto.Id }, newRecipeDto);
        }

        [HttpPut("{recipeId}")]
        public async Task<ActionResult> UpdateRecipe(int recipeId, RecipeForUpdateDto recipe)
        {
            if (recipe == null)
            {
                return BadRequest("Recipe cannot be null.");
            }

            var recipeToUpdate = await _recipeRepository.GetRecipeAsync(recipeId);

            if (recipeToUpdate == null)
            {
                return NotFound();
            }
            
            recipeToUpdate.Title = recipe.Title;
            recipeToUpdate.Description = recipe.Description;
            recipeToUpdate.IsFavourite = recipe.IsFavourite;
            
            await _recipeRepository.SaveChangesAsync();

            _mailService.Send("Recipe Updated", $"The recipe '{recipeToUpdate.Title}' has been updated.");
            
            return NoContent();
        }

        [HttpPatch("{recipeId}")]
        public async Task<ActionResult> PartialUpdateRecipe(int recipeId, JsonPatchDocument<RecipeForUpdateDto> patchDoc)
        {
            if (patchDoc == null)
            {
                return BadRequest("Patch document cannot be null.");
            }
            
            var recipeToUpdate = await _recipeRepository.GetRecipeAsync(recipeId);

            if (recipeToUpdate == null)
            {
                return NotFound();
            }

            var recipeToPatch = new RecipeForUpdateDto
            {
                Title = recipeToUpdate.Title,
                Description = recipeToUpdate.Description,
                IsFavourite = recipeToUpdate.IsFavourite
            };
            
            patchDoc.ApplyTo(recipeToPatch, ModelState);
            
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (!TryValidateModel(recipeToPatch))
            {
                return BadRequest(ModelState);
            }

            recipeToUpdate.Title = recipeToPatch.Title;
            recipeToUpdate.Description = recipeToPatch.Description;
            recipeToUpdate.IsFavourite = recipeToPatch.IsFavourite;
            
            await _recipeRepository.SaveChangesAsync();

            _mailService.Send("Recipe Partially Updated", $"The recipe '{recipeToUpdate.Title}' has been partially updated.");
            
            return NoContent();
        }

        [HttpDelete("{recipeId}")]
        public async Task<ActionResult> Delete(int recipeId)
        {
            var recipeToDelete = await _recipeRepository.GetRecipeAsync(recipeId);

            if (recipeToDelete == null)
            {
                return NotFound();
            }
            
            _recipeRepository.DeleteRecipe(recipeToDelete);
            await _recipeRepository.SaveChangesAsync();

            _mailService.Send("Recipe Deleted", $"The recipe '{recipeToDelete.Title}' has been deleted.");
            
            return NoContent();
        }
    }
}
