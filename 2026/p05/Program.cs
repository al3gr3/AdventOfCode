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

static Func<int, int> ParseAction(string action) => action switch
{
    ['*', ..] => x => x * int.Parse(action[1..]),
    ['/', ..] => x => x / int.Parse(action[1..]),
    "oct" => x => int.Parse(Convert.ToString(x, 8)),
    "bksp" => x => x / 10,
    _ when action.Split("->") is [var from, var to] => x => int.Parse($"{x}".Replace(from, to)),
    _ => x => x * 10 + int.Parse(action)
};