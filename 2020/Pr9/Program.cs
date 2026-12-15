var lines = File.ReadAllLines("TextFile1.txt").Select(long.Parse).ToList();
var result = First();
Console.WriteLine(result);
var index = lines.IndexOf(result);
for (int i = 0; i < index; i++)
    for (int j = 2; i + j < index; j++)
        if (lines.Skip(i).Take(j).Sum() == result)
            Console.WriteLine(lines.Skip(i).Take(j).Min() + lines.Skip(i).Take(j).Max());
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