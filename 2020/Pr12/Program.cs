var lines = File.ReadAllLines("TextFile1.txt");

var dirs = Point.OrtoDirections.ToDictionary(x => x.Code);

Console.WriteLine(First());
Console.WriteLine(Second());

long First()
{
    var pos = new Point(0, 0);
    var dir = Point.Right;
    foreach (var line in lines)
    {
        var d = int.Parse(line.Substring(1));
        pos = Move(line[0], pos, d);
        switch (line[0])
        {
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

Point Move(char c, Point p, int d)
{
    switch (c)
    {
        case 'N':
            return p.CloneAdd(dirs[Point.Up].CloneMultyply(d));
        case 'S':
            return p.CloneAdd(dirs[Point.Down].CloneMultyply(d));
        case 'E':
            return p.CloneAdd(dirs[Point.Right].CloneMultyply(d));
        case 'W':
            return p.CloneAdd(dirs[Point.Left].CloneMultyply(d));

    }
    return p;
}
long Second()
{
    var waypoint = new Point(10, -1); // 10 units east and 1 unit north
    var ship = new Point(0, 0);
    foreach (var line in lines)
    {
        var d = int.Parse(line.Substring(1));
        waypoint = Move(line[0], waypoint, d);
        switch (line[0])
        {
            case 'F':
                ship = ship.CloneAdd(waypoint.CloneMultyply(d));
                break;
            case 'L':
                // to rotate the waypoint around the ship left (counter-clockwise) the given number of degrees
                waypoint = RotateWaypoint(waypoint, -d / 90);
                break;
            case 'R':
                waypoint = RotateWaypoint(waypoint, d / 90);
                break;
        }
    }
    return ship.Manhattan(new Point());
}

Point RotateWaypoint(Point waypoint, int v)
{
    var amount = (v + 4 * 10) % 4;
    if (amount == 0)
        return waypoint.Clone();
    if (amount == 1)
        return new Point(-waypoint.Y, waypoint.X);
    if (amount == 2)
        return new Point(-waypoint.X, -waypoint.Y);
    if (amount == 3)
        return new Point(waypoint.Y, -waypoint.X);
    throw new Exception();
}

int Rotate(int dir, int amount)
{
    var keys = dirs.Keys.ToArray();
    var current = keys.IndexOf(dir);
    var next = (current + amount + keys.Length * 10) % keys.Length;
    dir = keys[next];
    return dir;
}