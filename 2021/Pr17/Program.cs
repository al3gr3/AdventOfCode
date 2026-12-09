var lines = File.ReadAllLines("TextFile1.txt");
//target area: x = 20..30, y = -10..-5
var leftBottom = new Point { X = 20, Y = -10 };
var topRight = new Point { X = 30, Y = -5 };
//target area: x = 137..171, y = -98..-73
leftBottom = new Point { X = 131, Y = -98 };
topRight = new Point { X = 171, Y = -73 };

var numberOfSteps = Enumerable.Range(1, 100).Where(x => leftBottom.X <= x * (x + 1) / 2 && x * (x + 1) / 2 <= topRight.X).ToArray();

var totalMaxHeight = Enumerable.Range(1, 100).SelectMany(y => numberOfSteps.Select(x => new Point { X = x, Y = y })).Select(vel => IsHit(vel))
    .Where(res => res.Item1).ToArray().Max(res => res.Item2);

Console.WriteLine(totalMaxHeight);
var successShots = Enumerable.Range(leftBottom.Y, 1000).SelectMany(y => Enumerable.Range(1, topRight.X).Select(x => new Point { X = x, Y = y }))
    .Select(vel => IsHit(vel))
    .Count(res => res.Item1);

Console.WriteLine(successShots);


(bool, int) IsHit(Point initialVelocity)
{
    var pos = new Point();
    var maxHeight = 0;
    while (true)
    {
        pos.Add(initialVelocity);
        maxHeight = Math.Max(maxHeight, pos.Y);
        if (leftBottom.X <= pos.X && pos.X <= topRight.X &&
            leftBottom.Y <= pos.Y && pos.Y <= topRight.Y)
            return (true, maxHeight);
        if (pos.X > topRight.X || pos.Y < leftBottom.Y)
            return (false, 0);
        initialVelocity.Add(new Point { X = initialVelocity.X > 0 ? -1 : 0, Y = -1 });
    }
}