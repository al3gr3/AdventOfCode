var lines = File.ReadAllLines("TextFile1.txt");
var passes = lines.Select(Decode).ToArray();
Console.WriteLine(passes.Max(p => 8 * p.Row + p.Col));

var all = Enumerable.Range(0, 128).Select(r => new int[8]).ToArray();

foreach (var pass in passes)
    all[pass.Row][pass.Col] = 1;

for (var i = 0; i < all.Length; i++)
    Console.WriteLine(new string(all[i].Select(x => x == 1 ? '#' : '.').ToArray()) + " " + i);
Console.WriteLine(84 * 8 + 4);

(int Row, int Col) Decode(string arg)
{
    var row = arg.Take(7).Aggregate(0, (s, n) => s * 2 + (n == 'F' ? 0 : 1));

    var column = arg.Skip(7).Aggregate(0, (s, n) => s * 2 + (n == 'L' ? 0 : 1));

    return (row, column);
}