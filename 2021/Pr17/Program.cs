// target area: x=137..171, y=-98..-73
var ranges = File.ReadAllText("TextFile1.txt")
    .Replace("target area: ", "")
    .Split(", ")
    .Select(axis => axis.Split('=')[1].Split("..").Select(int.Parse).ToArray())
    .ToArray();
var leftBottom = new Point { X = ranges[0][0], Y = ranges[1][0] };
var topRight = new Point { X = ranges[0][1], Y = ranges[1][1] };

var numberOfSteps = Enumerable.Range(1, 100).Where(x => leftBottom.X <= x * (x + 1) / 2 && x * (x + 1) / 2 <= topRight.X).ToArray();

var totalMaxHeight = Enumerable.Range(1, 100).SelectMany(y => numberOfSteps.Select(x => new Point { X = x, Y = y })).Select(vel => IsHit(vel))
    .Where(res => res.Item1).ToArray().Max(res => res.Item2);

Console.WriteLine(totalMaxHeight);
// y velocity: from straight down at the target's bottom row up to -leftBottom.Y - 1,
// which comes back to y = 0 and then lands exactly on the bottom row; anything faster overshoots the target
var successShots = Enumerable.Range(leftBottom.Y, -leftBottom.Y * 2).SelectMany(y => Enumerable.Range(1, topRight.X).Select(x => new Point { X = x, Y = y }))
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