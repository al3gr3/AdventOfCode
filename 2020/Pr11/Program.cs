var input = File.ReadAllLines("TextFile1.txt");
(int dx, int dy)[] directions = Point.AllDirections.Select(p => ((int)p.X, (int)p.Y)).ToArray();

Console.WriteLine(Solve(CountAdjacent, 4));
Console.WriteLine(Solve(CountVisible, 5));

int Solve(Func<string[], int, int, int> countOccupied, int tooCrowded)
{
    var grid = input;
    while (true)
    {
        var next = grid
            .Select((line, y) => line.Select((seat, x) =>
            {
                if (seat == 'L' && countOccupied(grid, x, y) == 0)
                    return '#';
                if (seat == '#' && countOccupied(grid, x, y) >= tooCrowded)
                    return 'L';
                return seat;
            }).JoinToString())
            .ToArray();

        if (next.SequenceEqual(grid))
            return grid.SelectMany(line => line).Count(seat => seat == '#');
        grid = next;
    }
}

bool IsInBounds(string[] grid, int x, int y) => 0 <= y && y < grid.Length && 0 <= x && x < grid[y].Length;

int CountAdjacent(string[] grid, int x, int y) => directions
    .Count(d => IsInBounds(grid, x + d.dx, y + d.dy) && grid[y + d.dy][x + d.dx] == '#');

int CountVisible(string[] grid, int x, int y) => directions
    .Count(d => FirstSeat(grid, x, y, d) == '#');

// first seat ('L' or '#') in the direction, or '.' when the ray leaves the grid without hitting one
char FirstSeat(string[] grid, int x, int y, (int dx, int dy) d)
{
    for (x += d.dx, y += d.dy; IsInBounds(grid, x, y); x += d.dx, y += d.dy)
        if (grid[y][x] != '.')
            return grid[y][x];
    return '.';
}
