var lines = File.ReadAllLines("TextFile1.txt");

var dirs = Point.OrtoDirections.ToDictionary(x => x.Code);

Console.WriteLine(First());

long First()
{
    var pos = new Point(0, 0);
    var dir = Point.Right;
    foreach (var line in lines)
    {
        var d = int.Parse(line.Substring(1));
        switch (line[0])
        {
            case 'N':
                pos = pos.CloneAdd(dirs[Point.Up].CloneMultyply(d));
                break;
            case 'S':
                pos = pos.CloneAdd(dirs[Point.Down].CloneMultyply(d));
                break;
            case 'E':
                pos = pos.CloneAdd(dirs[Point.Right].CloneMultyply(d));
                break;
            case 'W':
                pos = pos.CloneAdd(dirs[Point.Left].CloneMultyply(d));
                break;
            case 'F':
                pos = pos.CloneAdd(dirs[dir].CloneMultyply(d));
                break;
            case 'L':
                dir = Rotate(dir, -d / 90);
                break;
            case 'R':
                dir = Rotate(dir, d / 90);
                break;
        }
    }
    return pos.Manhattan(new Point());
}
int Rotate(int dir, int amount)
{
    var keys = dirs.Keys.ToArray();
    var current = keys.IndexOf(dir);
    var next = (current + amount + keys.Length * 10) % keys.Length;
    dir = keys[next];
    return dir;
}