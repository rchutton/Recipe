using Microsoft.AspNetCore.Mvc;
using Recipe.API.Models;
using Recipe.API.Services;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Authorization;
using Recipe.API.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace Recipe.API.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/recipes/{recipeId}/ingredients")]
    public class IngredientsController : ControllerBase
    {
        private readonly ILogger<IngredientsController> _logger;
        private readonly LocalMailService _mailService;
        private readonly RecipeInfoContext _context;

        public IngredientsController(ILogger<IngredientsController> logger,
            LocalMailService mailService, RecipeInfoContext context)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _mailService = mailService ?? throw new ArgumentNullException(nameof(mailService));
            _context = context ?? throw new ArgumentNullException(nameof(_context));
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<IngredientDto>>> GetIngredients(int recipeId)
        {
            try
            {    
                var recipe = await _context.Recipes.AnyAsync(r => r.Id == recipeId);

                if (!recipe)
                {
                    _logger.LogInformation($"Recipe with id {recipeId} not found when accessing Ingredients.");
                    return NotFound();
                }

                var ingredients = await _context.Ingredients
                    .Where(i => i.RecipeId == recipeId)
                    .Select(i => new IngredientDto
                    {
                        Id = i.Id,
                        Name = i.Name,
                        Quantity = i.Quantity,
                        Unit = i.Unit
                    })
                    .ToListAsync();

                return Ok(ingredients);
            }
            catch (Exception ex)
            {
                _logger.LogCritical($"Exception while getting ingredients for recipe with id {recipeId}.",ex);
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while processing your request.");
            }
        }

        [HttpGet("{ingredientId}", Name = "GetIngredient")]
        public async Task<ActionResult<IngredientDto>> GetIngredient(int recipeId, int ingredientId)
        {
            try
            {
                var ingredients = await _context.Ingredients
                    .Where(i => i.RecipeId == recipeId && i.Id == ingredientId)
                    .Select(i => new IngredientDto
                    {
                        Id = i.Id,
                        Name = i.Name,
                        Quantity = i.Quantity,
                        Unit = i.Unit
                    })
                    .FirstOrDefaultAsync();

                if (ingredients == null)
                {
                    _logger.LogInformation($"Ingredient with id {ingredientId} not found when accessing Ingredients for recipe with id {recipeId}.");
                    return NotFound();
                }

                return Ok(ingredients);
            }
            catch (Exception ex)
            {
                _logger.LogCritical($"Exception while getting ingredients for recipe with id {recipeId}.", ex);
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while processing your request.");
            }
        }

        [HttpPost]
        public async Task<ActionResult<IngredientDto>> CreateIngredient(int recipeId, IngredientForCreationDto ingredient)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var recipe = await _context.Recipes.FirstOrDefaultAsync(r => r.Id == recipeId);

                if (recipe == null)
                {
                    _logger.LogInformation($"Recipe with id {recipeId} not found when accessing Ingredients.");
                    return NotFound();
                }

                var newIngredient = new Entities.Ingredient(
                    ingredient.Name,
                    ingredient.Quantity ?? string.Empty,
                    ingredient.Unit ?? string.Empty)
                {
                    RecipeId = recipeId
                };

                _context.Ingredients.Add(newIngredient);
                await _context.SaveChangesAsync();

                var newIngredientDto = new IngredientDto
                {
                    Id = newIngredient.Id,
                    Name = newIngredient.Name,
                    Quantity = newIngredient.Quantity,
                    Unit = newIngredient.Unit
                };

                _mailService.Send("New Ingredient Created", $"A new ingredient '{newIngredient.Name}' has been created for recipe '{recipe.Title}'.");

                return CreatedAtRoute("GetIngredient",
                    new { recipeId = recipeId, ingredientId = newIngredientDto.Id },
                    newIngredientDto);
            }
            catch (Exception ex)
            {
                _logger.LogCritical($"Exception while creating ingredient for recipe with id {recipeId}.", ex);
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while processing your request.");
            }
        }

        [HttpPut("{ingredientid}")]
        public async Task<ActionResult> UpdateIngredient(int recipeId, int ingredientId, IngredientForUpdateDto ingredient)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var existingIngredient = await _context.Ingredients
                    .FirstOrDefaultAsync(i => i.Id == ingredientId && i.RecipeId == recipeId);

                if (existingIngredient == null)
                {
                    return NotFound();
                }

                existingIngredient.Name = ingredient.Name;
                existingIngredient.Quantity = ingredient.Quantity;
                existingIngredient.Unit = ingredient.Unit;

                await _context.SaveChangesAsync();

                var recipe = await _context.Recipes.FirstOrDefaultAsync(r => r.Id == recipeId);

                _mailService.Send("Ingredient Updated", $"Ingredient {existingIngredient.Name} has been updated in recipe with id {recipeId}.");

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogCritical($"Exception while updating ingredient with id {ingredientId} for recipe with id {recipeId}.", ex);
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while processing your request.");
            }
        }

        [HttpPatch("{ingredientid}")]
        public async Task<ActionResult> PartialUpdateIngredient(int recipeId, int ingredientId, JsonPatchDocument<IngredientForUpdateDto> patchDoc)
        {
            try
            {
                if (patchDoc == null)
                {
                    return BadRequest("Pacth document cannot be null");
                }

                var existingIngredient = await _context.Ingredients
                    .FirstOrDefaultAsync(i => i.Id == ingredientId && i.RecipeId == recipeId);

                if (existingIngredient == null)
                {
                    return NotFound();
                }

                var ingredientToPatch = new IngredientForUpdateDto()
                {
                    Name = existingIngredient.Name,
                    Quantity = existingIngredient.Quantity,
                    Unit = existingIngredient.Unit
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

                existingIngredient.Name = ingredientToPatch.Name;
                existingIngredient.Quantity = ingredientToPatch.Quantity;
                existingIngredient.Unit = ingredientToPatch.Unit;

                await _context.SaveChangesAsync();

                var recipe = await _context.Recipes.FirstOrDefaultAsync(r => r.Id == recipeId);
                _mailService.Send("Ingredient Partially Updated", $"Ingredient {existingIngredient.Name} has been partially updated in recipe {recipe?.Title}.");

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogCritical($"Exception while partially updating ingredient with id {ingredientId} for recipe with id {recipeId}.", ex);
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while processing your request.");
            }
        }

        [HttpDelete("{ingredientId}")]
        public async Task<ActionResult> DeleteIngredient(int recipeId, int ingredientId)
        {
            try
            {
                var ingredientToDelete = await _context.Ingredients
                    .FirstOrDefaultAsync(i => i.Id == ingredientId && i.RecipeId == recipeId);

                if (ingredientToDelete == null)
                {
                    return NotFound();
                }

                _context.Ingredients.Remove(ingredientToDelete);
                await _context.SaveChangesAsync();

                _mailService.Send("Ingredient Deleted", $"Ingredient {ingredientToDelete.Name} has been deleted from recipe with id {recipeId}.");

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogCritical($"Exception while deleting ingredient with id {ingredientId} for recipe with id {recipeId}.", ex);
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while processing your request.");
            }
        }
    }
}
