// each room is: header, letters grid, walls grid, separated by empty lines
var rooms = File.ReadAllText("TextFile1.txt")
    .ReplaceLineEndings("\n")
    .Split("\n\n", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
    .Chunk(3)
    .Select(Room.ParseRoom)
    .ToDictionary(r => r.Name);
var size = rooms.First().Value.Walls.Length;

Console.WriteLine(rooms.Count);
rooms.Values.ToList().ForEach(room => Console.WriteLine($"{room.Name}: {room.Letters.Length}x{room.Letters[0].Length} letters, {room.Walls.Length}x{room.Walls[0].Length} walls"));


for (var y = 0; y < 26; y++)
{
    for (var x = 0; x < 70; x++)
        Console.Write(Find(new Point(x, y)));
    Console.WriteLine();
}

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

        Solve();
    }

    private void Solve()
    {
        var glyphs = new Dictionary<char, int>
        {
            { '┐', Point.Left + Point.Down },
            { '┘', Point.Up + Point.Left },
            { '└', Point.Up + Point.Right },
            { '┌', Point.Right + Point.Down },
            { '│', Point.Up + Point.Down },
            { '─', Point.Left + Point.Right },
        };
        // todo: assert for each room that there is a single entrance on each side
        // todo: for each of the glyphs, solve the room if it can be passed in corresponding way and fill Connections with path length

    }
}