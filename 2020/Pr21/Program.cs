var foods = File.ReadAllLines("TextFile1.txt")
    .Select(line => line.TrimEnd(')').Split(" (contains "))
    .Select(parts => (Ingredients: parts[0].Split(' ').ToList(), Allergens: parts[1].Split(", ").ToList()))
    .ToList();

var ingredientsCounts = foods.SelectMany(x => x.Ingredients).CountBy(x => x).ToDictionary();
// Each allergen is found in exactly one ingredient, allergen -> ingredient (only resolved allergens are present)
var allergens = new Dictionary<string, string>();
var allergenNames = foods.SelectMany(x => x.Allergens).Distinct().ToList();
var isChanged = true;
while (isChanged)
{
    isChanged = false;
    foreach (var allergen in allergenNames.Where(x => !allergens.ContainsKey(x)).ToList())
    {
        var possibleIngredients = foods.Where(f => f.Allergens.Contains(allergen)).Select(f => f.Ingredients).Aggregate((s, n) => s.Intersect(n).ToList());

        if (possibleIngredients.Count == 1)
        {
            isChanged = true;
            var ingredient = possibleIngredients[0];
            allergens[allergen] = ingredient;
            foreach (var food in foods)
            {
                food.Allergens.Remove(allergen);
                food.Ingredients.Remove(ingredient);
            }
        }
    }
}

Console.WriteLine(ingredientsCounts.Where(x => !allergens.ContainsValue(x.Key)).Sum(x => x.Value));
Console.WriteLine(allergens.OrderBy(x => x.Key).Select(x => x.Value).JoinWithSeparator(","));