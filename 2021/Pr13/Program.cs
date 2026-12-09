var lines = File.ReadAllLines("TextFile1.txt").ToList();
var separator = lines.IndexOf("");

var points = new List<Point>();
foreach (var line in lines.Take(separator))
{
    var splits = line.Split(',');
    points.Add(new Point { X = int.Parse(splits[0]), Y = int.Parse(splits[1]) });
}

// fold instructions look like "fold along x=655"
foreach (var line in lines.Skip(separator + 1))
{
    var fold = line.Replace("fold along ", "").Split('=');
    var position = int.Parse(fold[1]);
    if (fold[0] == "x")
        Foldx(position);
    else
        Foldy(position);
}

foreach (var point in points.Distinct())
    Console.WriteLine("" + point);

Console.WriteLine(points.Select(x => "" + x).Distinct().Count());

void Foldy(int foldY)
{
    foreach (var point in points)
        if (point.Y > foldY)
            point.Y = foldY - (point.Y - foldY);
}

void Foldx(int foldX)
{
    foreach (var point in points)
        if (point.X > foldX)
            point.X = foldX - (point.X - foldX);
}

class Point
{
    public int X;
    public int Y;

    public override string ToString() => $"{X},{Y}";
}
