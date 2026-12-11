var lines = File.ReadAllLines("TextFile1.txt");
var width = lines[0].Length;
var height = lines.Length;

var points = new List<Point>();
for (var x = 0; x < width; x++)
    for (var y = 0; y < height; y++)
        if (lines[y][x] == '#')
            points.Add(new Point(x, y));

Console.WriteLine(points.Max(x => NumberOfSeen(x)));
//points.ForEach(x => Console.WriteLine($"{x} {NumberOfSeen(x)}"));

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
        if (middle.Y == one.Y && one.Y == two.Y)
            return false;
        try
        {
            var onSameLine = Math.Abs(1.0 * (middle.X - one.X) / (middle.Y - one.Y) - 1.0 * (two.X - one.X) / (two.Y - one.Y)) < 0.000001;
            if (onSameLine)
                return false;
        }
        catch { }
    }
    return true;
}