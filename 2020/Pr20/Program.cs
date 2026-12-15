var text = File.ReadAllText("TextFile1.txt").Replace("\r\n", "\n");

// tiles are separated by a blank line: "Tile 2311:" followed by the grid rows
var tiles = text
    .Split("\n\n", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
    .Select(block => block.Split('\n'))
    .ToDictionary(
        block => long.Parse(block[0]["Tile ".Length..^1]),
        block => block[1..]);

Console.WriteLine(tiles.Count());

var corners = new List<long>();
var borders = new List<long>();

var allSides = tiles.SelectMany(kvp => Sides(kvp.Value)).SelectMany(x => new[] { x, x.Reverse().JoinToString() }).CountBy(x => x).ToDictionary();
foreach (var tile in tiles)
{
    var count = Sides(tile.Value).Count(x => allSides[x] > 1);
    if (count == 2)
        corners.Add(tile.Key);
    if (count == 3)
        borders.Add(tile.Key);
}
Console.WriteLine(corners.Product());

// todo: all sides and reversed sides are unique. Create dictionary side -> tile id

string[] Sides(string[] tile) =>
[
    tile.First(),
    Enumerable.Range(0, 10).Select(i => tile[i][9]).JoinToString(),
    tile.Last(),
    Enumerable.Range(0, 10).Select(i => tile[i][0]).JoinToString(),
];

string[] Flip(string[] sides) =>
[
    sides[2],
    sides[1].Reverse().JoinToString(),
    sides[0],
    sides[3].Reverse().JoinToString(),
];

string[] Rotate(string[] sides) =>
[
    sides[3].Reverse().JoinToString(),
    sides[0],
    sides[1].Reverse().JoinToString(),
    sides[2],
];
