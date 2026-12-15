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
}
Console.WriteLine(corners.Product());

var grid = Enumerable.Range(0, 12).Select(x => new (long ID, string Rotations)[12]).ToArray();

var start = corners.First();
// a corner has two adjacent sides shared with other tiles: rotate it until they are the right and the bottom ones
var startSides = Sides(tiles[start]);
var startRotations = "";
while (!IsShared(startSides[1], start) || !IsShared(startSides[2], start))
{
    startSides = Rotate(startSides);
    startRotations += 'R';
}

grid[0][0] = (start, startRotations);
var rightBorder = startSides[1];

bool IsShared(string side, long id) => tilesBySide[side].Any(other => other != id);

// rotate and flip the tile until fits(sides) holds; R and F are written to a string, in the order they are applied:
// 3 rotations, a flip, 3 more rotations visit all 8 orientations
(string[] Sides, string Moves) Orient(long id, Func<string[], bool> fits)
{
    var sides = Sides(tiles[id]);
    var moves = "";
    for (var step = 0; !fits(sides); step++)
    {
        if (step == 7)
            throw new Exception($"Tile {id} cannot be oriented to fit");
        if (step % 4 == 3)
        {
            sides = Flip(sides);
            moves += 'F';
        }
        else
        {
            sides = Rotate(sides);
            moves += 'R';
        }
    }

    return (sides, moves);
}

for (var x = 0; x < 12; x++)
{
    if (x > 0)
    {
        var next = tilesBySide[rightBorder].First(id => id != grid[0][x - 1].ID);

        // the left side continues the previous tile, the top side is the outer border of the picture
        var (sides, moves) = Orient(next, s => s[3] == rightBorder && !IsShared(s[0], next));
        grid[0][x] = (next, moves);
        rightBorder = sides[1];
    }

    var topBorder = RotateSides(grid[0][x])[2];
    for (var y = 1; y < 12; y++)
    {
        var next = tilesBySide[topBorder].First(id => id != grid[y - 1][x].ID);

        // the top side continues the tile above
        var (sides, moves) = Orient(next, s => s[0] == topBorder);
        grid[y][x] = (next, moves);
        topBorder = sides[2];
    }
}

// put every tile in its place (rotate/flip the real pixels), cut off its borders (10x10 -> 8x8) and glue the tiles together
var image = grid
    .SelectMany(row =>
    {
        var trimmed = row.Select(placed => Trim(OrientedTile(placed))).ToArray();
        return Enumerable.Range(0, trimmed[0].Length).Select(i => string.Concat(trimmed.Select(tile => tile[i])));
    })
    .ToArray();

Console.WriteLine(string.Join(Environment.NewLine, image));

var monsterLines = new[]
{
    ".#...#.###...#.##.O#",
    "O.##.OO#.#.OO.##.OOO",
    "#O.#O#.O##O..O.#O##.",
};
var monster = new List<(int x, int y)>();
for (var y = 0; y < monsterLines.Length; y++)
    for (var x = 0; x < monsterLines[0].Length; x++)
        if (monsterLines[y][x] == 'O')
            monster.Add((x, y));
// the image has to be turned until the monster shows up: 3 rotations, a flip, 3 more rotations visit all 8 orientations
for (var step = 0; !HasMonster(image); step++)
{
    if (step == 7)
        throw new Exception("There is no monster in any orientation of the image");
    image = step % 4 == 3 ? FlipMatrix(image) : RotateMatrix(image);
}

bool MonsterAt(string[] picture, int top, int left) => monster.All(p => picture[top + p.y][left + p.x] == '#');

bool HasMonster(string[] picture) => Enumerable.Range(0, picture.Length - monsterLines.Length + 1)
    .Any(top => Enumerable.Range(0, picture[0].Length - monsterLines[0].Length + 1)
        .Any(left => MonsterAt(picture, top, left)));

// water roughness: the '#' that are not part of any monster (monsters may overlap, so collect their cells in a set)
var monsterCells = new HashSet<(int x, int y)>();
for (var top = 0; top <= image.Length - monsterLines.Length; top++)
    for (var left = 0; left <= image[0].Length - monsterLines[0].Length; left++)
        if (MonsterAt(image, top, left))
            foreach (var p in monster)
                monsterCells.Add((left + p.x, top + p.y));

Console.WriteLine(image.Sum(row => row.Count(c => c == '#')) - monsterCells.Count);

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

string[] OrientedTile((long ID, string Rotations) placed)
{
    var tile = tiles[placed.ID];
    foreach (var c in placed.Rotations)
        tile = c == 'F' ? FlipMatrix(tile) : RotateMatrix(tile);

    return tile;
}

// the same quarter turn clockwise as Rotate does for the sides
string[] RotateMatrix(string[] matrix) =>
    Enumerable.Range(0, matrix.Length)
        .Select(row => Enumerable.Range(0, matrix.Length).Select(col => matrix[matrix.Length - 1 - col][row]).JoinToString())
        .ToArray();

// the same top <-> bottom mirror as Flip does for the sides
string[] FlipMatrix(string[] matrix) => matrix.Reverse().ToArray();

string[] Trim(string[] matrix) => matrix[1..^1].Select(row => row[1..^1]).ToArray();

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
