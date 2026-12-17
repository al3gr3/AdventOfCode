var lines = File.ReadAllLines("TextFile1.txt");
var segmentsA = Parse(lines[0]);
var segmentsB = Parse(lines[1]);

var points = new List<(Point, long)>();

var lengthA = 0L;
foreach (var a in segmentsA)
{
    var lengthB = 0L;
    foreach (var b in segmentsB)
    {
        if (a.IsHorizontal && b.IsVertical || a.IsVertical && b.IsHorizontal)
        {
            // add a point intersection
            var h = a.IsHorizontal ? a : b;
            var v = a.IsHorizontal ? b : a;

            if (h.Left <= v.A.X && v.A.X <= h.Right &&
                v.Bottom <= h.A.Y && h.A.Y <= v.Top)
            {
                var p = new Point(v.A.X, h.A.Y);
                var da = new Segment(a.A, p);
                var db = new Segment(b.A, p);
                points.Add((p, lengthA + lengthB + da.Length - 1 + db.Length - 1));
            }
        }
        lengthB += b.Length - 1;
    }
    lengthA += a.Length - 1;
}

Console.WriteLine(points.Where(p => p.Item1.X != 0 || p.Item1.Y != 0).Min(x => x.Item1.Manhattan(new Point())));
Console.WriteLine(points.Where(p => p.Item1.X != 0 || p.Item1.Y != 0).Min(x => x.Item2));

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