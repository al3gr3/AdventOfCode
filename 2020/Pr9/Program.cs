var lines = File.ReadAllLines("TextFile1.txt").Select(long.Parse).ToList();

Console.WriteLine(NewMethod());

const int SIZE = 5;
long NewMethod()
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