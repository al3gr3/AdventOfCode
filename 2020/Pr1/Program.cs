var lines = File.ReadAllLines("TextFile1.txt").Select(int.Parse).ToHashSet();
var first = lines.First(x => lines.Contains(2020 - x));
Console.WriteLine((2020 - first) * first);

var ar = lines.ToArray();
for (var i = 0; i < ar.Length; i++)
    for (var j = i + 1; j < ar.Length; j++)
        for (var k = j + 1; k < ar.Length; k++)
            if (ar[i] + ar[j] + ar[k] == 2020)
                Console.WriteLine(ar[i] * ar[j] * ar[k]);