var lines = File.ReadAllLines("TextFile1.txt");
var segmentsA = Parse(lines[0]);
var segmentsB = Parse(lines[1]);

var points = new List<Point>();

foreach (var a in segmentsA)
    foreach (var b in segmentsB)
        if (a.IsHorizontal && b.IsVertical || a.IsVertical && b.IsHorizontal)
        {
            // add a point intersection
            var h = a.IsHorizontal ? a : b;
            var v = a.IsHorizontal ? b : a;

            if (h.Left <= v.A.X && v.A.X <= h.Right &&
                v.Bottom <= h.A.Y && h.A.Y <= v.Top)
                points.Add(new Point(v.A.X, h.A.Y));
        }

Console.WriteLine(points.Where(p => p.X != 0 || p.Y != 0).Min(x => x.Manhattan(new Point())));

List<Segment> Parse(string line)
{
    var current = new Point(0, 0);
    var result = new List<Segment>();

    foreach(var move in line.Split(','))
    {
        var d = int.Parse(move.Substring(1));
        var dict = new Dictionary<char, int>
        {
            { 'U', Point.Up },
            { 'D', Point.Down },
            { 'L', Point.Left },
            { 'R', Point.Right },
        };
        var dir = Point.OrtoDirections.First(x => x.Code == dict[move[0]]);
        var endpoint = current.CloneAdd(dir.CloneMultyply(d));
        result.Add(new Segment(current, endpoint));
        current = endpoint.Clone();
    }
    return result;
}