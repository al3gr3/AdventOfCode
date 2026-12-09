var lines = File.ReadAllLines("TextFile1.txt")
    .Select(x => $"#{x}#"
    .Replace('F', '┌')
    .Replace('7', '┐')
    .Replace('L', '└')
    .Replace('J', '┘')
    .Replace('|', '│')
    .Replace('-', '─')).ToList();
var sizeX = lines[0].Length - 2;
var sizeY = lines.Count();
var top = new string('#', sizeX + 2);
lines.Insert(0, top);
lines.Add(top);

var directions = new[]
{
    new Point { Y = -1, X = 0, MustBeConnected = "┐┌│", Code = 1 },
    new Point { Y = 0, X = 1,  MustBeConnected = "┐┘─", Code = 2 },
    new Point { Y = 1, X = 0,  MustBeConnected = "┘└│", Code = 4 },
    new Point { Y = 0, X = -1, MustBeConnected = "─└┌", Code = 8 },
};

var obstructedToDict = new Dictionary<int, char>
{
    { 3,    '┐' },
    { 6,    '┘' },
    { 12,   '└' },
    { 9,    '┌' },
    { 10,   '│' },
    { 5,    '─' },
};

var mustBeConnectedToDict = new Dictionary<int, char>
{
    { 3,    '└' },
    { 6,    '┌' },
    { 12,   '┐' },
    { 9,    '┘' },
    { 10,   '─' },
    { 5,    '│' },
};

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
var colors = Enumerable.Range(0, sizeY + 2).Select(y => new int[sizeX + 2]).ToArray();

DeduceAll();
Console.WriteLine(CountPrice());

while (true)
{
    var isChanged = Flood();
    if (isChanged)
    {
        DeduceAll();
        Print();
    }
    else break;
}

Print();
Console.WriteLine(CountPrice());

bool Flood()
{
    colors = Enumerable.Range(0, sizeY + 2).Select(y => new int[sizeX + 2]).ToArray();
    var lastColorUsed = 0;
    var closed = 0;
    var dots = 0;
    var twos = 0;
    var isChanged = false;
    for (var x = 1; x <= sizeX; x++)
        for (var y = 1; y <= sizeY; y++)
            if ("─│┐┘└┌".Contains(lines[y][x]) && colors[y][x] == 0)
            {
                var ends = FloodWithColor(x, y, ++lastColorUsed);
                if (ends.Count == 2)
                {
                    if (ends[0].IsNextTo(ends[1]))
                    {
                        isChanged = true;
                        if (ends[0].X == ends[1].X)
                        {
                            // vertical
                            ends = ends.OrderBy(p => p.Y).ToList();
                            var top = Deduce(ends[0].X, ends[0].Y, 4);
                            if (top != '.')
                                SetCharAt(ends[0].X, ends[0].Y, top);
                            var bottom = Deduce(ends[1].X, ends[1].Y, 1);
                            if (bottom != '.')
                                SetCharAt(ends[1].X, ends[1].Y, bottom);
                        }
                        else
                        {
                            // horizontal
                            ends = ends.OrderBy(p => p.X).ToList();
                            var left = Deduce(ends[0].X, ends[0].Y, 2);
                            if (left != '.')
                                SetCharAt(ends[0].X, ends[0].Y, left);
                            var right = Deduce(ends[1].X, ends[1].Y, 8);
                            if (right != '.')
                                SetCharAt(ends[1].X, ends[1].Y, right);
                        }
                        twos++;
                        // if ends are neighbors add 2 connections avoiding closing the loop of color lastColorUsed then deduce all
                    }
                }
                else
                    closed++;
            }
            else if (lines[y][x] == '.')
                dots++;

    Console.WriteLine($"total {lastColorUsed}, of them closed {closed}. Dots: {dots}. Twos: {twos}");
    return isChanged;
}

List<Point> FloodWithColor(int x, int y, int color)
{
    var ends = new List<Point>();
    
    var wave = new List<Point> { new Point { X = x, Y = y } };
    
    while (wave.Any())
    {
        var nextWave = new List<Point>();
        foreach (var p in wave)
        {
            colors[p.Y][p.X] = color;
            var bitMask = mustBeConnectedToDict.First(x => x.Value == lines[p.Y][p.X]).Key;
            var dirs = directions.Where(x => (x.Code & bitMask) == x.Code).ToList();
            foreach (var d in dirs)
            {
                var nextP = new Point { X = p.X + d.X, Y = p.Y + d.Y };
                if (lines[nextP.Y][nextP.X] == '.')
                    ends.Add(nextP);
                else if (colors[nextP.Y][nextP.X] == 0)
                    nextWave.Add(nextP);
            }
        }
        wave = nextWave;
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
            {
                if (lines[y][x] == '.')
                {
                    var deduce = Deduce(x, y);
                    if (deduce != '.')
                    {
                        isChanged = true;
                        SetCharAt(x, y, deduce);
                    }
                }
            }
    } while (isChanged);
}

long CountPrice()
{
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

void SetCharAt(int x, int y, char c)
{
    var charArr = lines[y].ToCharArray();
    charArr[x] = c;
    lines[y] = new string(charArr);
}

void Print()
{
    Console.OutputEncoding = System.Text.Encoding.UTF8;
    ConsoleColor[] palette =
    [
        ConsoleColor.Red, ConsoleColor.Green, ConsoleColor.Yellow, ConsoleColor.Cyan, ConsoleColor.Magenta, ConsoleColor.Blue,
        ConsoleColor.DarkRed, ConsoleColor.DarkGreen, ConsoleColor.DarkYellow, ConsoleColor.DarkCyan, ConsoleColor.DarkMagenta,
    ];

    for (var y = 0; y < lines.Count; y++)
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