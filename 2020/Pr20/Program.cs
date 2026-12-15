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
// a corner has two adjacent sides shared with other tiles: rotate it until they are the right and the bottom ones
var startSides = Sides(tiles[start]);
var startRotations = "";
while (!IsShared(startSides[1]) || !IsShared(startSides[2]))
{
    startSides = Rotate(startSides);
    startRotations += 'R';
}

grid[0][0] = (start, startRotations);
var rightBorder = startSides[1];

bool IsShared(string side) => tilesBySide[side].Any(id => id != start);

for (var x = 1; x < 12; x++)
{
    var next = tilesBySide[rightBorder].First(id => id != grid[0][x - 1].ID);

    // rotate and flip until the left side of the next tile equals the right side of the previous one;
    // R and F are written to a string, in the order they are applied: 3 rotations, a flip, 3 more rotations visit all 8 orientations
    var sides = Sides(tiles[next]);
    var encoded = "";
    for (var step = 0; sides[3] != rightBorder; step++)
    {
        if (step == 7)
            throw new Exception($"Tile {next} does not fit next to the right border {rightBorder}");
        if (step % 4 == 3)
        {
            sides = Flip(sides);
            encoded += 'F';
        }
        else
        {
            sides = Rotate(sides);
            encoded += 'R';
        }
    }

    grid[0][x] = (next, encoded);
    rightBorder = sides[1];
}
for (var x = 0; x < 12; x++)
{
    var topBorder = RotateSides(grid[0][x])[2];
    for (var y = 1; y< 12; y++)
    {
        // todo: do the same as for the first row, now filling every column
    }
}

string[] RotateSides((long ID, string Rotations) value)
{
    var sides = Sides(tiles[value.ID]);
    foreach (var c in value.Rotations)
        if (c == 'F')
            sides = Flip(sides);
        else if (c == 'R')
            sides = Rotate(sides);

    return sides;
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
