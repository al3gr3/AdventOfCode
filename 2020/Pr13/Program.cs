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

using var ctx = new Context();
using var opt = ctx.MkOptimize();

var z3t = ctx.MkIntConst("t");
foreach (var bus in buses)
    opt.Add(ctx.MkEq(
        ctx.MkRem(
            (IntExpr)ctx.MkAdd(z3t, ctx.MkInt(bus.i)), 
            ctx.MkInt(bus.Nr)), 
        ctx.MkInt(0)));

opt.Add(ctx.MkGe(z3t, ctx.MkInt(0)));

opt.MkMinimize(z3t);
if (opt.Check() != Status.SATISFIABLE)
    throw new Exception("The constraints contradict each other");

var model = opt.Model;
var t = model.Evaluate(z3t, true);
Console.WriteLine($"{t}");
