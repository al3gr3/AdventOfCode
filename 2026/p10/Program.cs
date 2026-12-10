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

static long SolveMaze2(string maze)
{
    var lines = maze.Split('\n', StringSplitOptions.RemoveEmptyEntries);
    var width = lines[0].Length;
    var robots = FindRobots(lines, width);

    // best known number of steps to reach each combination of robot positions
    var best = new Dictionary<string, int>();
    var distances = FillDistances(lines, width);
    var queue = new PriorityQueue<(List<Point> Tuple, int Step), int>();
    queue.Enqueue((robots, 0), 0);
    while (queue.TryDequeue(out var entry, out _))
    {
        // only a dequeued state is guaranteed to have its shortest path
        if (entry.Tuple.All(p => lines[p.Y][p.X] == 'S'))
        {
            Console.WriteLine(entry.Step);
            return entry.Step;
        }

        foreach (var d in Point.OrtoDirections)
        {
            var newTuple = entry.Tuple.Select(robot =>
            {
                var newp = robot.CloneAdd(d);
                return lines[newp.Y][newp.X] == '#' ? robot.Clone() : newp;
            }).ToList();

            var s = string.Join('|', newTuple.Select(x => x.ToString()).ToArray());
            var step = entry.Step + 1;

            if (best.TryGetValue(s, out var known) && known <= step)
                continue;

            queue.Enqueue((newTuple, step), step + newTuple.Max(x => distances[x.Y][x.X]));
            best[s] = step;
        }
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