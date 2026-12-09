var lines = File.ReadAllLines("TextFile1.txt").Select(x => $"#{x}#").ToList();
var sizeX = lines[0].Length - 2;
var sizeY = lines.Count();
var top = new string('#', sizeX + 2);
lines.Insert(0, top);
lines.Add(top);

var directions = new[]
{
    new Point { Y = -1, X = 0, MustBeConnected = "F7|", Code = 1 },
    new Point { Y = 0, X = 1,  MustBeConnected = "-7J", Code = 2 },
    new Point { Y = 1, X = 0,  MustBeConnected = "JL|", Code = 4 },
    new Point { Y = 0, X = -1, MustBeConnected = "-LF", Code = 8 },
};

var obstructedToDict = new Dictionary<int, char>
{
    { 3,    '7' },
    { 6,    'J' },
    { 12,   'L' },
    { 9,    'F' },
    { 10,   '|' },
    { 5,    '-' },
};

var mustBeConnectedToDict = new Dictionary<int, char>
{
    { 3,    'L' },
    { 6,    'F' },
    { 12,   '7' },
    { 9,    'J' },
    { 10,   '-' },
    { 5,    '|' },
};

var prices = new Dictionary<char, int>
{
    { '|', 2 },
    { '-', 3 },
    { 'F', 5 },
    { '7', 7 },
    { 'L', 11 },
    { 'J', 13 },
    { '.', 0 },
    { '#', 0 },
};
var colors = Enumerable.Range(0, sizeY + 2).Select(y => new int[sizeX + 2]).ToArray();

DeduceAll();
Console.WriteLine(CountPrice());

Flood();
Print();
Console.WriteLine(CountPrice());

void Flood()
{
    var lastColorUsed = 0;
    var closed = 0;
    var dots = 0;
    for (var x = 1; x <= sizeX; x++)
        for (var y = 1; y <= sizeY; y++)
            if ("|-JLF7".Contains(lines[y][x]) && colors[y][x] == 0)
            {
                var isClosed = FloodWithColor(x, y, ++lastColorUsed);
                if (isClosed)
                    closed++;
            }
            else if (lines[y][x] == '.')
                dots++;


    Console.WriteLine($"total {lastColorUsed}, of them closed {closed}. Dots: {dots}");
}

bool FloodWithColor(int x, int y, int color)
{
    var isClosedLoop = true;
    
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
                    isClosedLoop = false;
                else if (colors[nextP.Y][nextP.X] == 0)
                    nextWave.Add(nextP);
            }
        }
        wave = nextWave;
    }
    return isClosedLoop;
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

char Deduce(int x, int y)
{
    var mustBeConnectedTo = directions.Where(d => d.MustBeConnected.Contains(lines[y + d.Y][x + d.X])).ToArray();
    if (mustBeConnectedTo.Length == 2)
        return mustBeConnectedToDict[mustBeConnectedTo.Sum(x => x.Code)];

    var obstructed = directions.Where(d => !(d.MustBeConnected + '.').Contains(lines[y + d.Y][x + d.X])).ToArray();
    if (obstructed.Length == 2)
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
    var glyphs = new Dictionary<char, char> { { 'F', '┌' }, { '7', '┐' }, { 'L', '└' }, { 'J', '┘' }, { '|', '│' }, { '-', '─' } };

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
            Console.Write(glyphs.GetValueOrDefault(lines[y][x], lines[y][x]));
            Console.ResetColor();
        }
        Console.WriteLine();
    }
}