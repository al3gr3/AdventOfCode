var lines = File.ReadAllLines("TextFile1.txt");
var points = new Dictionary<string, Point>();
var betweens = new Dictionary<string, string>();
var froms = new Dictionary<string, Point>();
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
        froms[splits[0]] = p;
    }
    else if (line.Contains("between"))
    {
        //D is between E and B
        var splits = line.Split(new[] { " is between ", " and " }, StringSplitOptions.RemoveEmptyEntries);
        betweens[splits[0]] = splits[1] + "|" + splits[2];
    }
}

var point = Find("SHOVEL");
Console.WriteLine($"{point.X},{point.Y}");

Point Find(string v)
{
    if (points.ContainsKey(v))
        return points[v];
    else if (froms.ContainsKey(v))
    {
        var from = Find(froms[v].Name);
        return points[v] = new Point
        {
            X = from.X + froms[v].X,
            Y = from.Y + froms[v].Y,
        };
    }
    else if (betweens.ContainsKey(v))
    {
        var splits = betweens[v].Split('|');
        var left = Find(splits[0]);
        var right = Find(splits[1]);
        return points[v] = new Point
        {
            X = (left.X + right.X) / 2,
            Y = (left.Y + right.Y) / 2,
        };
    }
    throw new Exception();
}