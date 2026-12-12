// each room is: header, letters grid, walls grid, separated by empty lines
var rooms = File.ReadAllText("TextFile2.txt")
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
    //Console.WriteLine(room);

    room.AssertIsSelfCongruent();
});

const int DEPTH = 8;

var solved = new Dictionary<(char, char, int), List<(char Letter, char Glyph, long Count)>>();

var list = Solve('T', '─', DEPTH + 1);
// 1050165842121186 is too low DEPTH
// 32766322306141018 is too high DEPTH + 1

var result = list.Sum(p => rooms[p.Letter].Connections[p.Glyph] * p.Count);
Console.WriteLine(result);

List<(char Letter, char Glyph, long Count)> Solve(char v, char glyph, int depth)
{
    var key = (v, glyph, depth);
    if (solved.TryGetValue(key, out var cached))
        return cached;

    List<(char Letter, char Glyph, long Count)> solution;
    if (depth == 0)
    {
        solution = rooms[v].LetterPaths[glyph].Select(x => (x.Letter, x.Glyph, 1L)).ToList();
    }
    else
    {
        var lists = rooms[v].LetterPaths[glyph].Select(x => Solve(x.Letter, x.Glyph, depth - 1)).ToList();
        solution = lists
            .SelectMany(list => list)
            .GroupBy(x => (x.Letter, x.Glyph))
            .Select(group => (group.Key.Letter, group.Key.Glyph, group.Sum(x => x.Count)))
            .ToList();
    }
    return solved[key] = solution;
}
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
        var sides = Sides();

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

    // border cells of the room by the side they are on, in the order along that side
    private Dictionary<int, List<Point>> Sides()
    {
        var last = Size - 1;
        return new Dictionary<int, List<Point>>
        {
            { Point.Up, Enumerable.Range(0, Size).Select(x => new Point(x, 0)).ToList() },
            { Point.Right, Enumerable.Range(0, Size).Select(y => new Point(last, y)).ToList() },
            { Point.Down, Enumerable.Range(0, Size).Select(x => new Point(x, last)).ToList() },
            { Point.Left, Enumerable.Range(0, Size).Select(y => new Point(0, y)).ToList() },
        };
    }

    // for each glyph this room can be passed in, the way through Letters: the letters visited and the glyph used in each of them
    public Dictionary<char, List<(char Letter, char Glyph)>> LetterPaths = new();

    private static bool OpensTo(Room room, int side) => room.Connections.Keys.Any(glyph => (Point.Glyphs[glyph] & side) != 0);

    internal void AssertIsSelfCongruent()
    {
        var sides = Sides();
        var middle = Size / 2;

        // each side of Letters has a single entrance, in the middle:
        // only the middle room of the side has a Connections key that corresponds to the side
        foreach (var (side, cells) in sides)
        {
            var entrances = cells.Where(cell => OpensTo(Rooms[Letters[cell.Y][(int)cell.X]], side)).ToList();
            if (entrances.Count != 1 || cells.IndexOf(entrances[0]) != middle)
                throw new InvalidOperationException($"Room {Name} has {entrances.Count} entrances on side {side} in Letters, expected 1 in the middle");
        }

        // Letters as a maze is passable in exactly the ways this room is passable
        var paths = Point.Glyphs.ToDictionary(
            glyph => glyph.Key,
            glyph =>
            {
                var ends = sides.Keys.Where(side => (glyph.Value & side) != 0).ToArray();
                return FindLetterPath(ends[0], ends[1]);
            });

        foreach (var glyph in Connections.Keys.Where(glyph => paths[glyph] == null))
            throw new InvalidOperationException($"Room {Name} can be passed as {glyph}, but not in Letters");
        foreach (var glyph in paths.Where(path => path.Value != null).Select(path => path.Key).Except(Connections.Keys))
            throw new InvalidOperationException($"Room {Name} can be passed as {glyph} in Letters, but not in Walls");

        LetterPaths = paths.Where(path => path.Value != null).ToDictionary(path => path.Key, path => path.Value!);
    }

    // the maze of Letters has no cycles, so there is a single way between two sides:
    // flood fill over (cell of Letters, side it was entered from) until the fill leaves through the middle of the target side
    private List<(char Letter, char Glyph)>? FindLetterPath(int from, int to)
    {
        var sides = Sides();
        var start = sides[from][Size / 2];
        var finish = sides[to][Size / 2];

        var first = ((int)start.X, (int)start.Y, from);
        var filled = new HashSet<(int X, int Y, int Entry)> { first };
        var previous = new Dictionary<(int X, int Y, int Entry), ((int X, int Y, int Entry) State, char Glyph)>();
        var layer = new List<(int X, int Y, int Entry)> { first };
        while (layer.Count > 0)
        {
            var nextLayer = new List<(int X, int Y, int Entry)>();
            foreach (var state in layer)
                foreach (var glyph in Rooms[Letters[state.Y][state.X]].Connections.Keys)
                {
                    var code = Point.Glyphs[glyph];
                    if ((code & state.Entry) == 0)
                        continue;
                    var exit = code & ~state.Entry;
                    if (exit == to && state.X == finish.X && state.Y == finish.Y)
                        return PathTo(state, glyph);

                    var direction = Point.OrtoDirections.Single(d => d.Code == exit);
                    var next = ((int)(state.X + direction.X), (int)(state.Y + direction.Y), ((exit << 2) | (exit >> 2)) & 15);
                    if (next.Item1 < 0 || next.Item1 >= Size || next.Item2 < 0 || next.Item2 >= Size)
                        continue;
                    if (filled.Add(next))
                    {
                        previous[next] = (state, glyph);
                        nextLayer.Add(next);
                    }
                }
            layer = nextLayer;
        }
        return null;

        List<(char Letter, char Glyph)> PathTo((int X, int Y, int Entry) last, char lastGlyph)
        {
            var path = new List<(char, char)> { (Letters[last.Y][last.X], lastGlyph) };
            for (var state = last; previous.TryGetValue(state, out var step); state = step.State)
                path.Add((Letters[step.State.Y][step.State.X], step.Glyph));
            path.Reverse();
            return path;
        }
    }
}