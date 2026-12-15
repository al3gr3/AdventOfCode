using Microsoft.Z3;
using System.Xml.Linq;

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



var ctx = new Context();
var solver = ctx.MkSolver();

foreach (var bus in buses)
    solver.Add(ctx.MkEq(ctx.MkRem(ctx.MkIntConst("t"), ctx.MkInt(bus.Nr)), ctx.MkInt(0)));
if (solver.Check() != Status.SATISFIABLE)
    throw new Exception("The constraints contradict each other");

var model = solver.Model;
var t = model.Evaluate(ctx.MkIntConst("t"), true);
Console.WriteLine($"{t}");
