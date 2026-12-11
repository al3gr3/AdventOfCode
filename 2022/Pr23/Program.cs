var lines = File.ReadAllLines("TextFile1.txt");
var width = lines[0].Length;
var elves = new List<Point>();
for (var x = 0; x < width; x++)
    for (var y = 0; y < lines.Length; y++)
        if (lines[y][x] == '#')
            elves.Add(new Point(x, y));

var step = 0;
foreach(var elf in elves)
{
    step++;

}
