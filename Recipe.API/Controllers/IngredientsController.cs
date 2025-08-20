using Microsoft.AspNetCore.Mvc;
using Recipe.API.Models;
using Recipe.API.Services;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Authorization;


namespace Recipe.API.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/recipes/{recipeId}/ingredients")]
    public class IngredientsController : ControllerBase
    {
        private readonly ILogger<IngredientsController> _logger;
        private readonly LocalMailService _mailService;

        public IngredientsController(ILogger<IngredientsController> logger,
            LocalMailService mailService)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _mailService = mailService ?? throw new ArgumentNullException(nameof(mailService));
        }

        [HttpGet]
        public ActionResult<IEnumerable<IngredientDto>> GetIngredients(int recipeId)
        {
            try
            {    
                var recipe = RecipesDataStore.Current.Recipes.FirstOrDefault(r => r.Id == recipeId);

                if (recipe == null)
                {
                    _logger.LogInformation($"Recipe with id {recipeId} not found when accessing Ingredients.");
                    return NotFound();
                }

                return Ok(recipe.Ingredients);
            }
            catch (Exception ex)
            {
                _logger.LogCritical($"Exception while getting ingredients for recipe with id {recipeId}.",ex);
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while processing your request.");
            }
        }

        [HttpGet("{ingredientId}", Name = "GetIngredient")]
        public ActionResult<IngredientDto> GetIngredient(int recipeId, int ingredientId)
        {
            var recipe = RecipesDataStore.Current.Recipes.FirstOrDefault(r => r.Id == recipeId);
            
            if (recipe == null)
            {
                return NotFound();
            }
            var ingredient = recipe.Ingredients.FirstOrDefault(i => i.Id == ingredientId);

            if (ingredient == null)
            {
                return NotFound();
            }
            return Ok(ingredient);
        }

        [HttpPost]
        public ActionResult<IngredientDto> CreateIngredient(int recipeId, IngredientForCreationDto ingredient)
        {
            var recipe = RecipesDataStore.Current.Recipes.FirstOrDefault(r => r.Id == recipeId);
            
            if (recipe == null)
            {
                return NotFound();
            }
            var maxIngredientId = recipe.Ingredients.Count > 0 ? recipe.Ingredients.Max(i => i.Id) : 0;
            var newIngredient = new IngredientDto
            {
                Id = ++maxIngredientId,
                Name = ingredient.Name,
                Quantity = ingredient.Quantity,
                Unit = ingredient.Unit
            };
            
            recipe.Ingredients.Add(newIngredient);
            _mailService.Send("New Ingredient Added", $"Ingredient {newIngredient.Name} has been added to recipe {recipe.Title}.");
            
            return CreatedAtRoute("GetIngredient", 
                new 
                { 
                    recipeId = recipeId,
                    ingredientId = newIngredient.Id
                },
                newIngredient);
        }

        [HttpPut("{ingredientid}")]
        public ActionResult UpdateIngredient(int recipeId, int ingredientId, IngredientForUpdateDto ingredient)
        {
            var recipe = RecipesDataStore.Current.Recipes.FirstOrDefault(r => r.Id == recipeId);
            
            if (recipe == null)
            {
                return NotFound();
            }

            var ingredientFromStore = recipe.Ingredients.FirstOrDefault(i => i.Id == ingredientId);

            if (ingredientFromStore == null)
            {
                return NotFound();
            }

            ingredientFromStore.Name = ingredient.Name;
            ingredientFromStore.Quantity = ingredient.Quantity;
            ingredientFromStore.Unit = ingredient.Unit;
            
            _mailService.Send("Ingredient Updated", $"Ingredient {ingredientFromStore.Name} has been updated in recipe {recipe.Title}.");
            
            return NoContent();
        }

        [HttpPatch("{ingredientid}")]
        public ActionResult PartialUpdateIngredient(int recipeId, int ingredientId, JsonPatchDocument<IngredientForUpdateDto> patchDoc)
        {
            var recipe = RecipesDataStore.Current.Recipes.FirstOrDefault(r => r.Id == recipeId);
            
            if (recipe == null)
            {
                return NotFound();
            }

            var ingredientFromStore = recipe.Ingredients.FirstOrDefault(i => i.Id == ingredientId);

            if (ingredientFromStore == null)
            {
                return NotFound();
            }

            var ingredientToPatch = new IngredientForUpdateDto()
            {
                Name = ingredientFromStore.Name,
                Quantity = ingredientFromStore.Quantity,
                Unit = ingredientFromStore.Unit
            };

            patchDoc.ApplyTo(ingredientToPatch, ModelState);
            
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (!TryValidateModel(ingredientToPatch))
            {
                return BadRequest(ModelState);
            }

            ingredientFromStore.Name = ingredientToPatch.Name;
            ingredientFromStore.Quantity = ingredientToPatch.Quantity;
            ingredientFromStore.Unit = ingredientToPatch.Unit;
            
            _mailService.Send("Ingredient Partially Updated", $"Ingredient {ingredientFromStore.Name} has been partially updated in recipe {recipe.Title}.");
            
            return NoContent();
        }

        [HttpDelete("{ingredientId}")]
        public ActionResult DeleteIngredient(int recipeId, int ingredientId)
        {
            var recipe = RecipesDataStore.Current.Recipes.FirstOrDefault(r => r.Id == recipeId);
            
            if (recipe == null)
            {
                return NotFound();
            }
            var ingredient = recipe.Ingredients.FirstOrDefault(i => i.Id == ingredientId);
            if (ingredient == null)
            {
                return NotFound();
            }
            recipe.Ingredients.Remove(ingredient);
            _mailService.Send("Ingredient Deleted", $"Ingredient {ingredient.Name} has been deleted from recipe {recipe.Title}.");
            
            return NoContent();
        }
    }
}
