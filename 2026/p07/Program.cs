var lines = File.ReadAllLines("TextFile1.txt");
var points = new Dictionary<string, Point>();
var betweens = new Dictionary<string, List<string>>();
var froms = new Dictionary<string, List<Point>>();
var extensions = new Dictionary<string, List<string>>();
foreach (var line in lines)
{
    if (line.Contains(" is at "))
    {
        var splits = line.Split(new[] { " is at ", "," }, StringSplitOptions.RemoveEmptyEntries);
        var p = new Point
        {
            X = int.Parse(splits[1]),
            Y = int.Parse(splits[2])
        };
        points[splits[0]] = p;
    }
    else if (line.Contains("from"))
    {
        //C is -91,+60 from D
        var splits = line.Split(new[] { " is ", " from ", "," }, StringSplitOptions.RemoveEmptyEntries);
        var p = new Point
        {
            X = int.Parse(splits[1]),
            Y = int.Parse(splits[2]),
            Name = splits[3],
        };
        froms.TryAdd(splits[0], []);
        froms[splits[0]].Add(p);
        froms.TryAdd(p.Name, []);
        froms[p.Name].Add(new Point
        {
            X = -1 * p.X,
            Y = -1 * p.Y,
            Name = splits[0],
        });
    }
    else if (line.Contains("between"))
    {
        //D is between E and B
        var splits = line.Split(new[] { " is between ", " and " }, StringSplitOptions.RemoveEmptyEntries);
        betweens.TryAdd(splits[0], []);
        betweens[splits[0]].Add(splits[1] + "|" + splits[2]);
        extensions.TryAdd(splits[1], []);
        extensions[splits[1]].Add(splits[0] + "|" + splits[2]);
        extensions.TryAdd(splits[2], []);
        extensions[splits[2]].Add(splits[0] + "|" + splits[1]);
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

