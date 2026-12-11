var lines = File.ReadAllLines("TextFile1.txt");

static bool AreObstructedBy(Point one, Point two, Point middle) =>
    (middle.X - one.X) * (two.Y - one.Y) == (middle.Y - one.Y) * (two.X - one.X);

var width = lines[0].Length;
var height = lines.Length;

var points = new List<Point>();
for (var x = 0; x < width; x++)
    for (var y = 0; y < height; y++)
        if (lines[y][x] == '#')
            points.Add(new Point(x, y));

var station = points.MaxBy(x => NumberOfSeen(x));
Console.WriteLine($"{station} {NumberOfSeen(station)}");
points.Remove(station);

var targets = new List<Point>();
var size = 20000;
targets.AddRange(Enumerable.Range(0, size).Select(x => new Point(station.X + x, station.Y - size)));
targets.AddRange(Enumerable.Range(0, 2 * size).Select(y => new Point(station.X + size, station.Y - size + y)));
targets.AddRange(Enumerable.Range(0, 2 * size).Select(x => new Point(station.X + size - x, station.Y + size)));
targets.AddRange(Enumerable.Range(0, 2 * size).Select(y => new Point(station.X - size, station.Y + size - y)));
targets.AddRange(Enumerable.Range(0, size).Select(x => new Point(station.X -size + x, station.Y - size)));

var step = 0;
var counter = 0;
while (true)
{
    var target = targets[step %  targets.Count];
    var obstructed = points.Where(middle => AreObstructedBy(station, target, middle));
    var closest = obstructed.MinBy(x => x.Manhattan(station));
    if (closest != null)
    {
        counter++;
        points.Remove(closest);
        Console.WriteLine($"{counter} {closest} {closest.X * 100 + closest.Y}");
    }
    step++;
}

int NumberOfSeen(Point x) => points.Count(p => SeeEachOther(x, p));

bool SeeEachOther(Point one, Point two)
{
    if (one.IsEqual(two))
        return false;
    foreach (var middle in points)
    {
        if (middle.IsEqual(one) || middle.IsEqual(two))
            continue;
        if (one.Manhattan(two) < one.Manhattan(middle) || one.Manhattan(two) < two.Manhattan(middle))
            continue;
        if (AreObstructedBy(one, two, middle))
            return false;
    }
    return true;
}