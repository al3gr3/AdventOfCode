var line = File.ReadAllText("TextFile1.txt");
var actions = line.Split([' ', '[', ']'], StringSplitOptions.RemoveEmptyEntries).Select(x => ParseAction(x)).ToList();

Console.WriteLine(Reach(3).Sum());
Console.WriteLine(Reach(int.MaxValue).Sum());

HashSet<int> Reach(int depth)
{
    var results = new HashSet<int>();
    var wave = new[] { 0 }.ToList();
    while (wave.Any())
    {
        if (depth-- == 0)
            break;
        wave = wave.SelectMany(x => actions.Select(a => a(x))).Where(x => x < 10000 && results.Add(x)).ToList();
    }
    return results;
}

static Func<int, int> ParseAction(string action) => action switch
{
    ['*', ..] => x => x * int.Parse(action[1..]),
    ['/', ..] => x => x / int.Parse(action[1..]),
    "oct" => x => int.Parse(Convert.ToString(x, 8)),
    "bksp" => x => x / 10,
    _ when action.Split("->") is [var from, var to] => x => int.Parse($"{x}".Replace(from, to)),
    _ => x => x * 10 + int.Parse(action)
};