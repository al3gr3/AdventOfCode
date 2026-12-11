var lines = File.ReadAllLines("TextFile1.txt");
var width = lines[0].Length;
var height = lines.Length;

var points = new List<Point>();
for (var x = 0; x < width; x++)
    for (var y = 0; y < height; y++)
        if (lines[y][x] == '#')
            points.Add(new Point(x, y));

var station = points.MaxBy(x => NumberOfSeen(x));
Console.WriteLine(NumberOfSeen(station));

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
        if ((middle.X - one.X) * (two.Y - one.Y) == (middle.Y - one.Y) * (two.X - one.X))
            return false;
    }
    return true;
}