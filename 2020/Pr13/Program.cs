using Microsoft.Z3;

var lines = File.ReadAllLines("TextFile1.txt");
var buses = lines[1].Split(',').Select((x, i) => (x, i)).Where(x => x.x != "x").Select(x => (Nr: int.Parse(x.x), x.i)).ToList();

First();
CRT();

//Chinese Remainder Theorem (For Coprime Moduli)
void CRT()
{
    var M = buses.Select(x => (long)x.Nr).Product();

    var result = buses.Sum(bus =>
    {
        var a_i = (bus.Nr - bus.i % bus.Nr) % bus.Nr;
        var M_i = M / bus.Nr;
        var y_i = ModularInverse(M_i, bus.Nr);
        return a_i * M_i * y_i;
    }) % M;
    Console.WriteLine(result);
}

long ModularInverse(long M_i, long m_i)
{
    for (var y_i = 0; ; y_i++)
        if ((M_i * y_i) % m_i == 1)
            return y_i;
    throw new InvalidOperationException();
}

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

void First()
{
    var time = int.Parse(lines[0]);
    for (var i = time; ; i++)
    {
        var bus = buses.FirstOrDefault(b => i % b.Nr == 0);
        if (bus.Nr != 0)
        {
            Console.WriteLine(bus.Nr * (i - time));
            break;
        }
    }
}