using Microsoft.AspNetCore.Mvc;
using RecipeApp.Models;

namespace RecipeApp.Controllers
{
    public class RecipeController : Controller
    {
        private static List<Recipe> recipes = new List<Recipe>
        {
            new Recipe
            {
                Id = 1,
                Name = "Омлет",
                Description = "Простий омлет на сніданок",
                Ingredients = new List<Ingredient>
                {
                    new Ingredient { Name = "Яйця", Quantity = 3, Unit = "шт." },
                    new Ingredient { Name = "Молоко", Quantity = 100, Unit = "мл" },
                    new Ingredient { Name = "Сіль", Quantity = 1, Unit = "ч.л." }
                }
            }
        };

        public IActionResult Index()
        {
            return View(recipes);
        }

        [HttpGet]
        public IActionResult Create()
        {
            var recipe = new Recipe();
            recipe.Ingredients.Add(new Ingredient());

            return View(recipe);
        }

        [HttpPost]
        public IActionResult Create(Recipe recipe)
        {
            recipe.Id = recipes.Count == 0 ? 1 : recipes.Max(x => x.Id) + 1;

            recipes.Add(recipe);

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var recipe = recipes.FirstOrDefault(x => x.Id == id);

            if (recipe == null)
                return NotFound();

            return View(recipe);
        }

        [HttpPost]
        public IActionResult Edit(Recipe recipe)
        {
            var oldRecipe = recipes.FirstOrDefault(x => x.Id == recipe.Id);

            if (oldRecipe == null)
                return NotFound();

            oldRecipe.Name = recipe.Name;
            oldRecipe.Description = recipe.Description;
            oldRecipe.Ingredients = recipe.Ingredients;

            return RedirectToAction("Index");
        }
    }
}
