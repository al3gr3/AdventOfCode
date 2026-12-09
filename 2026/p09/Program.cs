var rows = File.ReadAllLines("TextFile1.txt")
    .Select(x => $"#{x}#"
    .Replace('F', '┌')
    .Replace('7', '┐')
    .Replace('L', '└')
    .Replace('J', '┘')
    .Replace('|', '│')
    .Replace('-', '─')).ToList();
var sizeX = rows[0].Length - 2;
var sizeY = rows.Count;
var border = new string('#', sizeX + 2);
rows.Insert(0, border);
rows.Add(border);

var lines = rows.Select(x => x.ToCharArray()).ToArray();

const int Up = 1, Right = 2, Down = 4, Left = 8;

var glyphs = new Dictionary<char, int>
{
    { '┐', Left + Down },
    { '┘', Up + Left },
    { '└', Up + Right },
    { '┌', Right + Down },
    { '│', Up + Down },
    { '─', Left + Right },
};

// key - 2 obstructing neighbors, value - char that goes between neighbors
var obstructedToDict = glyphs.ToDictionary(kvp => (Up + Down + Left + Right - kvp.Value), kvp => kvp.Key);
// key - 2 neighbors that need connecting to, value - char that connects them
var mustBeConnectedToDict = glyphs.ToDictionary(kvp => kvp.Value, kvp => kvp.Key);

var directions = new[]
{
    new Point { Y = -1, X = 0,  Code = Up },
    new Point { Y = 0, X = 1,   Code = Right },
    new Point { Y = 1, X = 0,   Code = Down },
    new Point { Y = 0, X = -1,  Code = Left },
};

int Opposite(int toNum)
{
    var to = directions.First(x => x.Code == toNum);
    var from = new Point { Y = to.Y * -1, X = to.X * -1 };
    return directions.First(x => x.X == from.X && x.Y == from.Y).Code;
}
foreach (var d in directions)
{
    var oppositeDirection = Opposite(d.Code);
    // list all chars that need connecting to, if moving in oppositeDirection 
    d.MustBeConnected = new string(glyphs.Keys.Where(k => (glyphs[k] & oppositeDirection) == oppositeDirection).ToArray());
}

var colors = Enumerable.Range(0, sizeY + 2).Select(y => new int[sizeX + 2]).ToArray();
Print();
DeduceAll();
Print();

Console.WriteLine(CountPrice());
Flood();
Print();

while (Flood())
{
    DeduceAll();
    Print();
}

Print();
Console.WriteLine(CountPrice());

bool Flood()
{
    foreach (var row in colors)
        Array.Clear(row);
    var lastColorUsed = 0;
    var dots = 0;
    var twos = 0;
    var isChanged = false;
    for (var x = 1; x <= sizeX; x++)
        for (var y = 1; y <= sizeY; y++)
            if (glyphs.Keys.Contains(lines[y][x]) && colors[y][x] == 0)
            {
                var ends = FloodWithColor(x, y, ++lastColorUsed);
                if (ends.Count == 2 && ends[0].IsNextTo(ends[1]))
                {
                    // the ends must not connect to each other (that would close the loop), so each is obstructed towards the other
                    var isSeparated = ends[0].X == ends[1].X
                        ? Separate(ends.OrderBy(p => p.Y).ToList(), Down, Up)
                        : Separate(ends.OrderBy(p => p.X).ToList(), Right, Left);
                    isChanged |= isSeparated;
                    // the resolved ends now belong to this chain: mark them visited so the scan does not start a new chain there;
                    // FloodWithColor (colors != color) walks through them into the chain they connect to
                    foreach (var end in ends)
                        if (lines[end.Y][end.X] != '.')
                            colors[end.Y][end.X] = lastColorUsed;
                    twos++;
                }
            }
            else if (lines[y][x] == '.')
                dots++;

    Console.WriteLine($"total {lastColorUsed}. Dots: {dots}. Twos: {twos}");
    return isChanged;
}

// returns true if at least one of the ends was resolved
// non-short-circuit "|" on purpose: both ends must be resolved, even if the first one already was
bool Separate(List<Point> ends, int firstObstruction, int secondObstruction) =>
    Resolve(ends[0], firstObstruction) | Resolve(ends[1], secondObstruction);

bool Resolve(Point p, int obstruction)
{
    var deduced = Deduce(p.X, p.Y, obstruction);
    if (deduced == '.')
        return false;
    lines[p.Y][p.X] = deduced;
    return true;
}

List<Point> FloodWithColor(int x, int y, int color)
{
    var ends = new List<Point>();
    var queue = new Queue<Point>([new Point { X = x, Y = y }]);
    
    while (queue.TryDequeue(out var p))
    {
        colors[p.Y][p.X] = color;
        var bitMask = glyphs[lines[p.Y][p.X]];
        var dirs = directions.Where(x => (x.Code & bitMask) == x.Code).ToList();
        foreach (var d in dirs)
        {
            var nextP = new Point { X = p.X + d.X, Y = p.Y + d.Y };
            if (lines[nextP.Y][nextP.X] == '.')
                ends.Add(nextP);
            else if (colors[nextP.Y][nextP.X] != color)
                queue.Enqueue(nextP);
        }
    }
    return ends;
}

void DeduceAll()
{
    var isChanged = false;
    do
    {
        isChanged = false;

        for (var x = 1; x <= sizeX; x++)
            for (var y = 1; y <= sizeY; y++)
                if (lines[y][x] == '.')
                {
                    var deduce = Deduce(x, y);
                    if (deduce != '.')
                    {
                        isChanged = true;
                        lines[y][x] = deduce;
                    }
                }
    } while (isChanged);
}

long CountPrice()
{
    var prices = new Dictionary<char, int>
    {
        { '│', 2 },
        { '─', 3 },
        { '┌', 5 },
        { '┐', 7 },
        { '└', 11 },
        { '┘', 13 },
        { '.', 0 },
        { '#', 0 },
    };
    var result = 0L;
    for (var x = 1; x <= sizeX; x++)
        for (var y = 1; y <= sizeY; y++)
            result += prices[lines[y][x]] * (1 + (x - 1) * 1000 + (y - 1));
    return result;
}

char Deduce(int x, int y, int? obstruction = null)
{
    var mustBeConnectedTo = directions.Where(d => d.MustBeConnected.Contains(lines[y + d.Y][x + d.X])).ToArray();
    if (mustBeConnectedTo.Length == 2)
        return mustBeConnectedToDict[mustBeConnectedTo.Sum(x => x.Code)];

    var obstructed = directions.Where(d => !(d.MustBeConnected + '.').Contains(lines[y + d.Y][x + d.X])).ToList();
    if (obstruction.HasValue && !obstructed.Any(x => x.Code == obstruction.Value))
        obstructed.Add(directions.First(x => x.Code == obstruction.Value));
    if (obstructed.Count == 2)
        return obstructedToDict[obstructed.Sum(x => x.Code)];
    return '.';
}

void Print()
{
    //return;
    Console.OutputEncoding = System.Text.Encoding.UTF8;
    ConsoleColor[] palette =
    [
        ConsoleColor.Red, ConsoleColor.Green, ConsoleColor.Yellow, ConsoleColor.Cyan, ConsoleColor.Magenta, ConsoleColor.Blue,
        ConsoleColor.DarkRed, ConsoleColor.DarkGreen, ConsoleColor.DarkYellow, ConsoleColor.DarkCyan, ConsoleColor.DarkMagenta,
    ];

    for (var y = 0; y < lines.Length; y++)
    {
        for (var x = 0; x < lines[y].Length; x++)
        {
            var color = colors[y][x];
            if (color > 0)
                Console.ForegroundColor = palette[(color - 1) % palette.Length];
            // console cells are about twice as tall as wide, so each cell is two characters wide;
            // pipes that connect to the right extend with a horizontal line
            var c = lines[y][x];
            Console.Write("─┌└".Contains(c) ? $"{c}─" : $"{c} ");
            Console.ResetColor();
        }
        Console.WriteLine();
    }
}