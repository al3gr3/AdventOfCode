// each room is: header, letters grid, walls grid, separated by empty lines
var rooms = File.ReadAllText("TextFile1.txt")
    .ReplaceLineEndings("\n")
    .Split("\n\n", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
    .Chunk(3)
    .Select(ParseRoom)
    .ToDictionary(r => r.Name);
var size = rooms.First().Value.Walls.Length;

Console.WriteLine(rooms.Count);
rooms.Values.ToList().ForEach(room => Console.WriteLine($"{room.Name}: {room.Letters.Length}x{room.Letters[0].Length} letters, {room.Walls.Length}x{room.Walls[0].Length} walls"));

// Room "T":
static Room ParseRoom(string[] block) => new(
    block[0].Split('"')[1][0],
    block[1].Split('\n'),
    block[2].Split('\n'));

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
record Room(char Name, string[] Letters, string[] Walls);