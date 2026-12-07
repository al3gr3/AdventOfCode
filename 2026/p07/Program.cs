var lines = File.ReadAllLines("TextFile1.txt");
var points = new Dictionary<string, Point>();
var betweens = new Dictionary<string, List<string>>();
var froms = new Dictionary<string, List<Point>>();
var extensions = new Dictionary<string, List<string>>();
foreach (var line in lines)
{
    switch (line.Split(' ', ','))
    {
        case [var a, "is", "at", var px, var py]:                // A is at 10,20
            points[a] = new Point
            {
                X = int.Parse(px),
                Y = int.Parse(py)
            };
            break;
        case [var c, "is", var dx, var dy, "from", var d]:       // C is -91,+60 from D
            var p = new Point
            {
                X = int.Parse(dx),
                Y = int.Parse(dy),
                Name = d
            };
            froms.TryAdd(c, []);
            froms[c].Add(p);
            froms.TryAdd(d, []);
            froms[d].Add(new Point
            {
                X = -p.X,
                Y = -p.Y,
                Name = c
            });
            break;
        case [var d, "is", "between", var e, "and", var b]:      // D is between E and B
            betweens.TryAdd(d, []);
            betweens[d].Add(e + "|" + b);
            extensions.TryAdd(e, []);
            extensions[e].Add(d + "|" + b);
            extensions.TryAdd(b, []);
            extensions[b].Add(d + "|" + e);
            break;
    }
}
int before;
do
{
    before = points.Count;
    foreach (var (v, rels) in froms)
        foreach (var rel in rels)
            if (!points.ContainsKey(v) && points.TryGetValue(rel.Name, out var from))
                points[v] = new Point
                {
                    X = from.X + rel.X,
                    Y = from.Y + rel.Y
                };
    foreach (var (v, list) in betweens)
        foreach (var between in list)
        {
            var splits = between.Split('|');
            if (!points.ContainsKey(v) && points.TryGetValue(splits[0], out var left) && points.TryGetValue(splits[1], out var right))
                points[v] = new Point
                {
                    X = (left.X + right.X) / 2,
                    Y = (left.Y + right.Y) / 2
                };
        }
    foreach (var (v, list) in extensions)
        foreach (var extension in list)
        {
            var splits = extension.Split('|');
            if (!points.ContainsKey(v) && points.TryGetValue(splits[0], out var center) && points.TryGetValue(splits[1], out var right))
                points[v] = new Point
                {
                    X = 2 * center.X - right.X,
                    Y = 2 * center.Y - right.Y,
                };
        }
} while (points.Count > before);

var shovel = points["SHOVEL"];
Console.WriteLine($"{shovel.X},{shovel.Y}");

if (points.ContainsKey("X"))
{
    var x = points["X"];
    Console.WriteLine($"{x.X},{x.Y}");
}
else
    Console.WriteLine("cannot find X");


using (var solver = PositionSolver.FromLines(File.ReadAllLines("TextFile1.txt")))
{
    var z3shovel = solver.Locate("SHOVEL");
    Console.WriteLine($"Z3 SHOVEL {z3shovel.X},{z3shovel.Y}");

    var x = solver.Locate("X");
    Console.WriteLine($"Z3 X {x.X},{x.Y}");
}

