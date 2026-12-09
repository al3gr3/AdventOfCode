var lines = File.ReadAllLines("TextFile1.txt").ToList();
lines.Add("");

var numbers = lines.First().Split(',').ToArray();

var card = new List<string>();
var cards = new List<List<string>>();
foreach (var line in lines.Skip(2))
{
    if (string.IsNullOrEmpty(line))
    {
        cards.Add(card);
        card = [];
    }
    card.AddRange(line.Split([' '], StringSplitOptions.RemoveEmptyEntries));
}

for (var i = 1; i < numbers.Length; i++)
{
    var stepNumbers = numbers.Take(i).ToHashSet();
    var winning = cards.FirstOrDefault(x => IsWinning(x, stepNumbers));
    if (winning != null)
    {
        var unmarked = winning.Except(numbers.Take(i)).ToList();
        Console.WriteLine(unmarked.Sum(x => int.Parse(x)) * int.Parse(numbers[i - 1]));
        break;
    }
}

for (var i = 1; i < numbers.Length; i++)
{
    var stepNumbers = numbers.Take(i).ToHashSet();
    var winning = cards.Where(x => IsWinning(x, stepNumbers)).ToList();
    if (winning.Any())
    {
        foreach(var w in winning)
            cards.Remove(w);
        if (!cards.Any())
        {
            var unmarked = winning.First().Except(numbers.Take(i)).ToList();
            Console.WriteLine(unmarked.Sum(x => int.Parse(x)) * int.Parse(numbers[i - 1]));
            break;
        }
    }
}

bool IsWinning(List<string> card, HashSet<string> stepNumbers)
{
    for (var j = 0; j < 5; j++)
    {
        var row = card.Skip(j * 5).Take(5);
        var column = card.Where((s, i) => i % 5 == j);

        if (row.All(x => stepNumbers.Contains(x)))
            return true;
        if (column.All(x => stepNumbers.Contains(x)))
            return true;
    }
    return false;
    
}