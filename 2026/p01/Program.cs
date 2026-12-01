var lines = File.ReadAllLines("TextFile1.txt");
var numbers = lines.Select(x => int.Parse(x)).ToList();
var dict = new Dictionary<int, int>();

foreach (var number in numbers)
{
    if (dict.ContainsKey(number))
        dict[number]++;
    else
        dict[number] = 1;
}
var pairs = dict.OrderByDescending(x => x.Value).Take(3);
//var pairs = dict.OrderBy(x => x.Value).Take(3);
var result = pairs.Aggregate(1, (s, n) => s * n.Key);
Console.WriteLine(result);