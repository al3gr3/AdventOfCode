// each room is: header, letters grid, walls grid, separated by empty lines
var rooms = File.ReadAllText("TextFile1.txt")
    .ReplaceLineEndings("\n")
    .Split("\n\n", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
    .Chunk(3)
    .Select(Room.ParseRoom)
    .ToDictionary(r => r.Name);
var size = rooms.First().Value.Size;
if (rooms.Values.Any(room => room.Size != size))
    throw new InvalidOperationException("All rooms must have the same size");

rooms.Values.ToList().ForEach(room =>
{
    Console.WriteLine(room);

    room.AssertIsSelfCongruent();
});

const int DEPTH = 8;
char Find(Point point)
{
    var points = Enumerable.Range(0, DEPTH + 2).Select(_ =>
    {
        var res = new Point(point.X % size, point.Y % size);
        point = new Point(point.X / size, point.Y / size);
        return res;
    }).Reverse().ToArray();

    var currentRoom = 'T';
    foreach(var p in points.Take(points.Length - 1))
        currentRoom = rooms[currentRoom].Letters[p.Y][(int)p.X];

    var last = points.Last();
    return rooms[currentRoom].Walls[last.Y][(int)last.X];
}

internal class Room
{
    public char Name;
    public string[] Letters;
    public string[] Walls;
    public readonly int Size;

    // all parsed rooms by name, needed to draw a room by the letters it consists of
    private static readonly Dictionary<char, Room> Rooms = new();

    public Dictionary<char, int> Connections;
    internal static Room ParseRoom(string[] block) => new(
        block[0].Split('"')[1][0],
        block[1].Split('\n'),
        block[2].Split('\n'));

    Room(char name, string[] letters, string[] walls)
    {
        this.Name = name;
        this.Letters = letters;
        this.Walls = walls;

        // each room must be a square, both for letters and for walls
        Size = walls.Length;
        if (letters.Length != Size || letters.Concat(walls).Any(row => row.Length != Size))
            throw new InvalidOperationException($"Room {Name} is not a square");

        Solve();
        Rooms[Name] = this;
    }

    private void Solve()
    {
        var last = Size - 1;
        var sides = new Dictionary<int, List<Point>>
        {
            { Point.Up, Enumerable.Range(0, Size).Select(x => new Point(x, 0)).ToList() },
            { Point.Right, Enumerable.Range(0, Size).Select(y => new Point(last, y)).ToList() },
            { Point.Down, Enumerable.Range(0, Size).Select(x => new Point(x, last)).ToList() },
            { Point.Left, Enumerable.Range(0, Size).Select(y => new Point(0, y)).ToList() },
        };

        // each room must have a single entrance (an open cell on the border) on each side
        var entrances = sides.ToDictionary(
            side => side.Key,
            side =>
            {
                var open = side.Value.Where(p => Walls[p.Y][(int)p.X] == '.').ToList();
                if (open.Count != 1)
                    throw new InvalidOperationException($"Room {Name} has {open.Count} entrances on side {side.Key}, expected 1");
                if (Size % 2 == 0 || side.Value.IndexOf(open[0]) != Size / 2)
                    throw new InvalidOperationException($"Room {Name} has the entrance on side {side.Key} not in the middle");
                return open[0];
            });

        // for each glyph, the path length (in steps) between the entrances of the two sides it connects;
        // glyphs that cannot be passed in the corresponding way are absent
        Connections = new Dictionary<char, int>();
        foreach (var (glyph, code) in Point.Glyphs)
        {
            var (from, to) = entrances.Where(e => (code & e.Key) != 0).Select(e => e.Value).ToArray() is [var a, var b] ? (a, b) : throw new InvalidOperationException();
            var length = ShortestPath(from, to);
            if (length.HasValue)
                Connections[glyph] = length.Value;
        }
    }

    // flood fill from the start, one step per layer, until the fill reaches the target
    private int? ShortestPath(Point from, Point to)
    {
        var filled = new HashSet<(long, long)> { (from.X, from.Y) };
        var layer = new List<Point> { from };
        for (var steps = 0; layer.Count > 0; steps++)
        {
            if (layer.Any(p => p.IsEqual(to)))
                return steps;
            layer = layer
                .SelectMany(p => Point.OrtoDirections.Select(p.CloneAdd))
                .Where(p => IsOpen(p) && filled.Add((p.X, p.Y)))
                .ToList();
        }
        return null;
    }

    private bool IsOpen(Point p) =>
        p.Y >= 0 && p.Y < Size && p.X >= 0 && p.X < Size && Walls[p.Y][(int)p.X] == '.';
    public override string ToString() => $"{this.Name}: {Connections.Select(kvp => $"{kvp.Key}:{kvp.Value}").JoinWithSeparator(",")}{Environment.NewLine}{Environment.NewLine}{Print()}{Environment.NewLine}";

    // symbols for every combination of directions (Up = 1, Right = 2, Down = 4, Left = 8)
    private const string Symbols = " ╵╶└╷│┌├╴┘─┴┐┤┬┼";

    public string Print() =>
        // for each letter, OR together the directions of all glyphs its room can be passed in;
        // every symbol is 2 chars wide, the second one continues the line to the right
        string.Join(Environment.NewLine, Letters.Select(row =>
            string.Concat(row.Select(letter => Symbol(Rooms[letter].Connections.Keys.Aggregate(0, (mask, glyph) => mask | Point.Glyphs[glyph]))))));

    private static string Symbol(int mask) => $"{Symbols[mask]}{((mask & Point.Right) != 0 ? '─' : ' ')}";

    internal void AssertIsSelfCongruent()
    {
        // todo: assert that each side of Letters has only one entrance on each side in the middle
        // (in the sense that that side middle room has Connections with key that corresponds to side name)

        // todo: assert that Letters as a maze is passable in all directions as this.Connections.Keys

        // todo: for each this.Connection.Keys create a dictionary that contains shortest path in a form of Letters and directions it went through
    }
}