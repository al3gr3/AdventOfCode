// mazes are separated by an empty line
var mazes = File.ReadAllText("TextFile1.txt").ReplaceLineEndings("\n").Split("\n\n", StringSplitOptions.RemoveEmptyEntries);

Console.WriteLine(mazes.Select(SolveMaze).Product());
Console.WriteLine(mazes.Select(SolveMaze2).Product());

static long SolveMaze(string maze)
{
    var lines = maze.Split('\n', StringSplitOptions.RemoveEmptyEntries);
    var width = lines[0].Length;
    var robots = FindRobots(lines, width);

    var distances = FillDistances(lines, width);

    return robots.Sum(r => distances[r.Y][r.X]);
}

static int[][] FillDistances(string[] lines, int width)
{
    var distances = Enumerable.Range(0, lines.Length).Select(x => new int[width]).ToArray();
    var wave = FindRobots(lines, width, 'S');
    var steps = 0;
    while (wave.Any())
    {
        steps++;
        var newWave = new List<Point>();
        foreach (var robot in wave)
        {
            foreach (var d in Point.OrtoDirections)
            {
                var newp = robot.CloneAdd(d);
                if ("@.".Contains(lines[newp.Y][newp.X]) && distances[newp.Y][newp.X] == 0)
                {
                    newWave.Add(newp);
                    distances[newp.Y][newp.X] = distances[robot.Y][robot.X] + 1;
                }
            }
        }
        wave = newWave;
    }

    return distances;
}

long SolveMaze2(string maze)
{
    var lines = maze.Split('\n', StringSplitOptions.RemoveEmptyEntries);
    var width = lines[0].Length;
    var robots = FindRobots(lines, width);
    var finishes = FindRobots(lines, width, 'S');

    var visited = new HashSet<string>();
    var distances = FillDistances(lines, width);
    var wave = new List<List<Point>>(){ robots};
    var steps = 0;
    while (wave.Any())
    {
        steps++;
        var newWave = new List<List<Point>>();
        foreach (var tuple in wave)
        {
            foreach (var d in Point.OrtoDirections)
            {
                var newTuple = tuple.Select(robot =>
                {
                    var newp = robot.CloneAdd(d);
                    return lines[newp.Y][newp.X] == '#' ? robot.Clone() : newp;
                }).ToList();
                var s = string.Join('|', newTuple.Select(x => x.ToString()).ToArray());
                if (!visited.Contains(s))
                {
                    newWave.Add(newTuple);
                    visited.Add(s);
                    if (newTuple.All(newp => lines[newp.Y][newp.X] == 'S'))
                    {
                        Console.WriteLine(steps);
                        return steps;
                    }
                }
            }
        }
        wave = newWave.OrderBy(tuple => tuple.Select((r, i) => distances[r.Y][r.X]).Max()).ToList();
    }
    return long.MaxValue;
}

static List<Point> FindRobots(string[] lines, int width, char find = '@')
{
    var robots = new List<Point>();
    for (var x = 0; x < width; x++)
        for (var y = 0; y < lines.Length; y++)
            if (lines[y][x] == find)
                robots.Add(new Point(x, y));
    return robots;
}