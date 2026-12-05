var line = File.ReadAllText("TextFile1.txt");
var actions = line.Split([' ', '[', ']'], StringSplitOptions.RemoveEmptyEntries).Select(x => ParseAction(x)).ToList();
var results = new HashSet<int>();

Recurse(0, 1);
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
        return Oct;
    else if (action == "bksp")
        return x => x / 10;
    else
        return x => x * 10 + int.Parse(action); // [9]
}

static int Oct(int input)
{
    var res = 0;

    while (input > 0)
    {
        res = res * 10 + input % 8;
        input /= 8;
    }
    return res;
}