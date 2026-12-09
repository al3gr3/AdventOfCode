var lines = File.ReadAllLines("TextFile1.txt");
var height = lines.Length;
var width = lines.First().Length;

var result = 0;
bool InBounds(Point p) => 0 <= p.X && p.X < width && 0 <= p.Y && p.Y < height;
int Weight(Point p) => int.Parse("" + lines[p.Y][p.X]);
for (var x = 0; x < width; x++)
    for (var y = 0; y < height; y++)
    {
        var u = new Point { X = x, Y = y };
        var newPoses = Point.OrtoDirections.Select(x => u.AddClone(x)).Where(InBounds).ToArray();
        if (newPoses.All(p => Weight(p) > Weight(u)))
            result += Weight(u) + 1;
    }
Console.WriteLine(result);

var colors = Enumerable.Range(0, height).Select(y => new int[width]).ToArray();
Flood();
void Flood()
{
    var lastColorUsed = 0;
    var sizes = new List<int>();
    for (var x = 0; x < width; x++)
        for (var y = 0; y < height; y++)
            if (lines[y][x] != '9' && colors[y][x] == 0)
                sizes.Add(FloodWithColor(x, y, ++lastColorUsed));
    
    Console.WriteLine(sizes.OrderDescending().Take(3).Product());
}

int FloodWithColor(int x, int y, int color)
{
    var queue = new Queue<Point>([new Point { X = x, Y = y }]);
    var size = 1;
    while (queue.TryDequeue(out var p))
    {
        colors[p.Y][p.X] = color;
        var newPoses = Point.OrtoDirections.Select(x => p.AddClone(x)).Where(InBounds).ToArray();
        foreach (var nextP in newPoses)
        {
            if (lines[nextP.Y][nextP.X] != '9' && colors[nextP.Y][nextP.X] == 0 && !queue.Any(x => x.IsEqual(nextP)))
            {
                size++;
                queue.Enqueue(nextP);
            }
                
        }
    }
    return size;
}

