var lines = File.ReadAllLines("TextFile1.txt").Select(long.Parse).ToList();
var result = First();
Console.WriteLine(result);
var index = lines.IndexOf(result);
// sliding window over lines[left..right]; all values are positive, so the sum only shrinks by moving left
long sum = 0;
for (int left = 0, right = 0; right < index; right++)
{
    sum += lines[right];
    while (sum > result)
        sum -= lines[left++];

    if (sum == result && right > left)
    {
        var range = lines[left..(right + 1)];
        Console.WriteLine(range.Min() + range.Max());
        break;
    }
}
const int SIZE = 25;
long First()
{
    var wave = lines.Take(SIZE).ToList();
    foreach (var line in lines.Skip(SIZE))
    {
        if (!wave.Any(x => wave.Contains(line - x)))
            return line;
        wave.RemoveAt(0);
        wave.Add(line);
    }

    throw new Exception();
}