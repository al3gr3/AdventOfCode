var lines = File.ReadAllLines("TextFile1.txt");
var pos = new Point(0, 0);
var dirs = Point.OrtoDirections.ToDictionary(x => x.Code);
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
            {
                var amount = d / 90;
                var keys = dirs.Keys.ToArray();
                var current = keys.IndexOf(dir);
                var next = (current - amount + keys.Length * 10) % keys.Length;
                dir = keys[next];
            }
            break;
        case 'R':
            {
                var amount = d / 90;
                var keys = dirs.Keys.ToArray();
                var current = keys.IndexOf(dir);
                var next = (current + amount) % keys.Length;
                dir = keys[next];
            }
            break;
    }

    /*
Action N means to move north by the given value.
Action S means to move south by the given value.
Action E means to move east by the given value.
Action W means to move west by the given value.

Action L means to turn left the given number of degrees.
Action R means to turn right the given number of degrees.

Action F means to move forward by the given value in the direction the ship is currently facing.
    */
}
Console.WriteLine(pos.Manhattan(new Point()));
