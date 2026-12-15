using System.Drawing;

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

// every side and its reverse -> ids of the tiles that have it: an edge shared by two tiles appears under both ids,
// a border of the whole picture under one
var tilesBySide = tiles
    .SelectMany(kvp => Sides(kvp.Value)
        .SelectMany(side => new[] { side, side.Reverse().JoinToString() })
        .Select(side => (Side: side, Id: kvp.Key)))
    .ToLookup(x => x.Side, x => x.Id);
foreach (var tile in tiles)
{
    var count = Sides(tile.Value).Count(side => tilesBySide[side].Any(id => id != tile.Key));
    if (count == 2)
        corners.Add(tile.Key);
    if (count == 3)
        borders.Add(tile.Key);
}
Console.WriteLine(corners.Product());

var grid = Enumerable.Range(0, 12).Select(x => new (long ID, string Rotations)[12]).ToArray();

var start = corners.First();
grid[0][0] = (start, "");
var rightBorder = Sides(tiles[start])[1];

for (var x = 1; x < 12; x++)
{
    var next = tilesBySide[rightBorder].First(id => id != grid[0][x - 1].ID);

    // todo: rotate and flip until Sides(tiles[next])[3] == rightBorder
    // encode as R and F into string and save grid[0][x] = (next, encodedRotationsAndFlips)
    // save rightBorder for next iteration
}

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
