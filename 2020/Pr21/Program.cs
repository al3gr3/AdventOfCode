var foods = File.ReadAllLines("TextFile1.txt")
    .Select(line => line.TrimEnd(')').Split(" (contains "))
    .Select(parts => (Ingredients: parts[0].Split(' ').ToList(), Allergens: parts[1].Split(", ").ToList()))
    .ToList();

var ingredientsCounts = foods.SelectMany(x => x.Ingredients).CountBy(x => x).ToDictionary();
// Each ingredient contains zero or one allergen, ingredient -> allergen 
var ingredients = foods.SelectMany(x => x.Ingredients).Distinct().ToDictionary(x => x, v => "unknownAllergen");
// Each allergen is found in exactly one ingredient, allergen -> ingredient
var allergens = foods.SelectMany(x => x.Allergens).Distinct().ToDictionary(x => x, v => "unknownIngredient");
var isChanged = true;
while (isChanged)
{
    isChanged = false;
    foreach (var allergen in allergens.Keys.Where(x => allergens[x] == "unknownIngredient"))
    {
        var possibleIngredients = foods.Where(f => f.Allergens.Contains(allergen)).Select(f => f.Ingredients).Aggregate((s, n) => s.Intersect(n).ToList());

        if (possibleIngredients.Count == 1)
        {
            isChanged = true;
            var ingredient = possibleIngredients[0];
            allergens[allergen] = ingredient;
            ingredients[ingredient] = allergen;
            foreach (var food in foods)
            {
                food.Allergens.Remove(allergen);
                food.Ingredients.Remove(ingredient);
            }
        }
    }
}

Console.WriteLine(ingredients.Where(x => x.Value == "unknownAllergen").Sum(x => ingredientsCounts[x.Key]));
Console.WriteLine(ingredients.Where(x => x.Value != "unknownAllergen").OrderBy(x => x.Value).Select(x => x.Key).JoinWithSeparator(","));