var lines = File.ReadAllLines("TextFile1.txt");
var points = new Dictionary<string, Point>();
var betweens = new Dictionary<string, string>();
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
        betweens[splits[0]] = splits[1] + "|" + splits[2];
        extensions.TryAdd(splits[1], []);
        extensions[splits[1]].Add(splits[0] + "|" + splits[2]);
        extensions.TryAdd(splits[2], []);
        extensions[splits[2]].Add(splits[0] + "|" + splits[1]);
    }
}
var shovel = Find("SHOVEL")!;
Console.WriteLine($"{shovel.X},{shovel.Y}");

var x = Find("X")!;
Console.WriteLine($"{x.X},{x.Y}");

Point? Find(string v, string path = "")
{
    if (points.TryGetValue(v, out var known))
        return known;
    if (path.Split("->").Contains(v))
        return null; // cycle
    var next = path + "->" + v;
    foreach (var rel in froms.GetValueOrDefault(v) ?? [])
    {
        var from = Find(rel.Name, next);
        if (from != null)
            return points[v] = new Point 
            { 
                X = from.X + rel.X, 
                Y = from.Y + rel.Y 
            };
    }
    if (betweens.TryGetValue(v, out var between))
    {
        var splits = between.Split('|');
        var left = Find(splits[0], next);
        var right = Find(splits[1], next);
        if (left != null && right != null)
            return points[v] = new Point 
            { 
                X = (left.X + right.X) / 2, 
                Y = (left.Y + right.Y) / 2 
            };
    }
    foreach (var extension in extensions.GetValueOrDefault(v) ?? [])
    {
        var splits = extension.Split('|');
        var center = Find(splits[0], next);
        var right = Find(splits[1], next);
        if (center != null && right != null)
            return points[v] = new Point
            {
                X = 2 * center.X - right.X,
                Y = 2 * center.Y - right.Y,
            };
    }
    return null;
}