using Microsoft.Z3;

var lines = File.ReadAllLines("TextFile1.txt");
var time = int.Parse(lines[0]);
var buses = lines[1].Split(',').Select((x, i) => (x, i)).Where(x => x.x != "x").Select(x => (Nr: int.Parse(x.x), x.i)).ToList();

for (var i = time; ; i++)
{
    var bus = buses.FirstOrDefault(b => i % b.Nr == 0);
    if (bus.Nr != 0)
    {
        Console.WriteLine(bus.Nr * (i - time));
        break;
    }
}

Z3();
void Z3()
{
    using var ctx = new Context();
    using var opt = ctx.MkOptimize();
    var z3t = ctx.MkIntConst("t");
    foreach (var bus in buses)
        opt.Add(ctx.MkEq(
            ctx.MkAdd(z3t, ctx.MkInt(bus.i)),
            ctx.MkMul(ctx.MkInt(bus.Nr), ctx.MkIntConst($"bus{bus.Nr}"))));

    opt.Add(ctx.MkGe(z3t, ctx.MkInt(0)));

    var presses = buses
        .Select(i => ctx.MkIntConst($"bus{i.Nr}"))
        .ToArray();
    opt.MkMinimize(ctx.MkAdd(presses));
    if (opt.Check() != Status.SATISFIABLE)
        throw new Exception("The constraints contradict each other");

    var model = opt.Model;
    var t = model.Evaluate(z3t, true);
    Console.WriteLine($"{t}");
}

void Second()
{
    var max = buses.MaxBy(b => b.Nr);
    var tMax = 0;
    while (true)
    {
        tMax += max.Nr;
        var t = tMax - max.i;
        if (buses.All(b => (t + b.i) % b.Nr == 0))
        {
            Console.WriteLine(t);
            break;
        }
    }
}