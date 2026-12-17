var foods = File.ReadAllLines("TextFile1.txt")
    .Select(line => line.TrimEnd(')').Split(" (contains "))
    .Select(parts => (Ingredients: parts[0].Split(' ').ToList(), Allergens: parts[1].Split(", ").ToList()))
    .ToList();

var ingredientsCounts = foods.SelectMany(x => x.Ingredients).CountBy(x => x).ToDictionary();
// Each ingredient contains zero or one allergen
var ingredients = foods.SelectMany(x => x.Ingredients).Distinct().ToDictionary(x => x, v => "xxx");
// Each allergen is found in exactly one ingredient
var allergens = foods.SelectMany(x => x.Allergens).Distinct().ToDictionary(x => x, v => "xxx");
for (var step = 0; step < 300; step++)
{
    foreach (var allergen in allergens.Keys.Where(x => allergens[x] == "xxx"))
    {
        var possibleIngredients = foods.Where(f => f.Allergens.Contains(allergen)).Select(f => f.Ingredients).Aggregate((s, n) => s.Intersect(n).ToList());

        if (possibleIngredients.Count == 1)
        {
            var ingre = possibleIngredients[0];
            allergens[allergen] = ingre;
            ingredients[ingre] = allergen;
            foreach (var food in foods)
            {
                food.Allergens.Remove(allergen);
                food.Ingredients.Remove(ingre);
            }
        }
    }
}

Console.WriteLine(ingredients.Where(x => x.Value == "xxx").Sum(x => ingredientsCounts[x.Key]));

static (List<string>, List<string>) CreateNewFood((List<string>, List<string>) A, (List<string>, List<string>) B) => (
    A.Item1.Intersect(B.Item1).ToList(),
    A.Item2.Intersect(B.Item2).ToList());