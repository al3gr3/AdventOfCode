var lines = File.ReadAllLines("TextFile1.txt");

Console.WriteLine(Ride(new Point(3, 1)));

Console.WriteLine(new[]
{
    new Point(1, 1),
    new Point(3, 1),
    new Point(5, 1),
    new Point(7, 1),
    new Point(1, 2),
}.Select(Ride).Product());

long Ride(Point add)
{
    var position = new Point(0, 0);
    var result = 0L;
    while (position.Y < lines.Length)
    {
        if (lines[position.Y][(int)position.X] == '#')
            result++;

        position.Y += add.Y;
        position.X = (position.X + add.X) % lines[0].Length;
    }
    return result;
}