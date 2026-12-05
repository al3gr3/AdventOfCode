var line = File.ReadAllText("TextFile1.txt");
var actions = line.Split([' ', '[', ']'], StringSplitOptions.RemoveEmptyEntries).Select(x => ParseAction(x)).ToList();
var results = new HashSet<int>();
Recurse(0, 1);
Console.WriteLine(results.Sum());

results.Clear();
var wave = new[] { 0 }.ToList();
while (wave.Any())
    wave = wave.SelectMany(x => actions.Select(a => a(x))).Where(x => x < 10000 && results.Add(x)).ToList();
Console.WriteLine(results.Sum());


void Recurse(int screen, int depth)
{
    results.Add(screen);
    if (depth == 4)
        return;
    actions.ForEach(action => Recurse(action(screen), depth + 1));
}

Func<int, int> ParseAction(string action)
{
    if (action.Contains('*')) //[*9]
        return x => x * int.Parse("" + action[1]);
    else if (action.Contains('/'))
        return x => x / int.Parse("" + action[1]); // [/2]
    else if (action.Contains("->"))
        return x => int.Parse($"{x}".Replace(action[0], action[3])); // [1->9]
    else if (action == "oct")
        return x => int.Parse(Convert.ToString(x, 8));
    else if (action == "bksp")
        return x => x / 10;
    else
        return x => x * 10 + int.Parse(action); // [9]
}