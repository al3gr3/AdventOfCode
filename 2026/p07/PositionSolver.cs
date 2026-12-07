using Microsoft.Z3;

/// <summary>
/// Finds absolute positions by handing every line to Z3 as an equation on per-node coordinates:
///   "A is x,y"             =>  A = (x, y)
///   "C is dx,dy from D"    =>  C = D + (dx, dy)
///   "D is between E and B" =>  2*D = E + B
/// </summary>
public class PositionSolver : IDisposable
{
    private readonly Context ctx = new();
    private readonly Solver solver;
    private readonly Dictionary<string, (RealExpr X, RealExpr Y)> nodes = new();

    private PositionSolver()
    {
        solver = ctx.MkSolver();
    }

    public static PositionSolver FromLines(IEnumerable<string> lines)
    {
        var s = new PositionSolver();
        foreach (var line in lines)
        {
            if (line.Contains(" is at "))
            {
                // A is at 10,20
                var splits = line.Split([" is at ", ","], StringSplitOptions.RemoveEmptyEntries);
                s.Equal(s.X(splits[0]), s.ctx.MkReal(int.Parse(splits[1])));
                s.Equal(s.Y(splits[0]), s.ctx.MkReal(int.Parse(splits[2])));
            }
            else if (line.Contains("from"))
            {
                //C is -91,+60 from D
                var splits = line.Split([" is ", " from ", ","], StringSplitOptions.RemoveEmptyEntries);
                s.Equal(s.X(splits[0]), s.ctx.MkAdd(s.X(splits[3]), s.ctx.MkReal(int.Parse(splits[1]))));
                s.Equal(s.Y(splits[0]), s.ctx.MkAdd(s.Y(splits[3]), s.ctx.MkReal(int.Parse(splits[2]))));
            }
            else if (line.Contains("between"))
            {
                //D is between E and B
                var splits = line.Split([" is between ", " and "], StringSplitOptions.RemoveEmptyEntries);
                s.Equal(s.ctx.MkMul(s.ctx.MkReal(2), s.X(splits[0])), s.ctx.MkAdd(s.X(splits[1]), s.X(splits[2])));
                s.Equal(s.ctx.MkMul(s.ctx.MkReal(2), s.Y(splits[0])), s.ctx.MkAdd(s.Y(splits[1]), s.Y(splits[2])));
            }
        }
        if (s.solver.Check() != Status.SATISFIABLE)
            throw new Exception("The constraints contradict each other");
        return s;
    }

    public (double X, double Y) Locate(string name)
    {
        var model = solver.Model;
        var x = model.Evaluate(X(name), true);
        var y = model.Evaluate(Y(name), true);

        // unique only if no other value satisfies all the equations
        solver.Push();
        solver.Add(ctx.MkOr(ctx.MkNot(ctx.MkEq(X(name), x)), ctx.MkNot(ctx.MkEq(Y(name), y))));
        var other = solver.Check();
        solver.Pop();
        if (other != Status.UNSATISFIABLE)
            throw new Exception($"{name} is not determined");

        return (double.Parse(((RatNum)x).ToDecimalString(6), System.Globalization.CultureInfo.InvariantCulture), double.Parse(((RatNum)y).ToDecimalString(6), System.Globalization.CultureInfo.InvariantCulture));
    }

    private void Equal(ArithExpr left, ArithExpr right) => solver.Add(ctx.MkEq(left, right));

    private RealExpr X(string name) => Node(name).X;
    private RealExpr Y(string name) => Node(name).Y;

    private (RealExpr X, RealExpr Y) Node(string name)
    {
        if (!nodes.TryGetValue(name, out var node))
            nodes[name] = node = (ctx.MkRealConst($"x_{name}"), ctx.MkRealConst($"y_{name}"));
        return node;
    }

    public void Dispose()
    {
        solver.Dispose();
        ctx.Dispose();
    }
}
