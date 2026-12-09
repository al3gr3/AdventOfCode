var lines = File.ReadAllLines("TextFile1.txt");
var height = lines.Length;
var width = lines.First().Length;

Console.WriteLine(LowestRisk(1));
Console.WriteLine(LowestRisk(5));

// the cave is the input tiled tiles x tiles times, each tile step to the right/down adds 1 to the risk
int LowestRisk(int tiles)
{
    var totalHeight = height * tiles;
    var totalWidth = width * tiles;

    int Weight(Point p) => (int.Parse("" + lines[p.Y % height][p.X % width]) + p.Y / height + p.X / width - 1) % 9 + 1;
    bool InBounds(Point p) => 0 <= p.X && p.X < totalWidth && 0 <= p.Y && p.Y < totalHeight;

    var dist = Enumerable.Range(0, totalHeight).Select(y => Enumerable.Repeat(int.MaxValue, totalWidth).ToArray()).ToArray();
    var queue = Enumerable.Range(0, totalHeight).SelectMany(y => Enumerable.Range(0, totalWidth).Select(x => new Point { X = x, Y = y })).ToList();

    dist[0][0] = 0;

    while (queue.Any())
    {
        var u = queue.Aggregate(queue.First(), (min, n) => dist[min.Y][min.X] > dist[n.Y][n.X] ? n : min);
        queue.Remove(u);
        if (dist[u.Y][u.X] == int.MaxValue)
            break;

        var newPoses = Point.OrtoDirections.Select(x => u.AddClone(x)).Where(InBounds).ToArray();

        foreach (var newPos in newPoses)
        {
            var v = queue.FirstOrDefault(x => x.IsEqual(newPos));
            if (v != null)
            {
                var alt = dist[u.Y][u.X] + Weight(v);

                if (alt < dist[v.Y][v.X])
                    dist[v.Y][v.X] = alt;
            }
        }
    }

    return dist[totalHeight - 1][totalWidth - 1];
}

class Point
{
    internal int X;
    internal int Y;

    internal static Point[] OrtoDirections => new[]
    {
        new Point { Y = -1, X = 0 },
        new Point { Y = 0, X = 1 },
        new Point { Y = 1, X = 0 },
        new Point { Y = 0, X = -1 },
    };

    internal static Point[] AllDirections => new[]
    {
        new Point { Y = 1, X = 0 },
        new Point { Y = 1, X = 1 },
        new Point { Y = 0, X = 1 },
        new Point { Y = -1, X = 1 },
        new Point { Y = -1, X = 0 },
        new Point { Y = -1, X = -1 },
        new Point { Y = 0, X = -1 },
        new Point { Y = 1, X = -1 },
    };

    internal Point Add(Point point)
    {
        this.X += point.X;
        this.Y += point.Y;
        return this;
    }

    internal bool IsEqual(Point p) => this.X == p.X && this.Y == p.Y;

    internal Point AddClone(Point point) => this.Clone().Add(point);

    internal Point Clone() => new Point { X = this.X, Y = this.Y };

    internal Point Multiply(int i)
    {
        this.X *= i;
        this.Y *= i;
        return this;
    }

    internal Point MultiplyClone(int i) => this.Clone().Multiply(i);

    internal int Distance(Point u)
    {
        var diff = this.AddClone(u.MultiplyClone(-1));
        return Math.Abs(diff.X) + Math.Abs(diff.Y);
    }
}