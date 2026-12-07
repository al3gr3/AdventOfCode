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

    private PositionSolver()
    {
        solver = ctx.MkSolver();
    }

    public static PositionSolver FromLines(IEnumerable<string> lines)
    {
        var s = new PositionSolver();
        foreach (var line in lines)
            switch (line.Split(' ', ','))
            {
                case [var a, "is", "at", var x, var y]:                       // A is at 10,20
                    s.Equal(s.X(a), s.Num(x));
                    s.Equal(s.Y(a), s.Num(y));
                    break;
                case [var c, "is", var dx, var dy, "from", var d]:            // C is -91,+60 from D
                    s.Equal(s.X(c), s.ctx.MkAdd(s.X(d), s.Num(dx)));
                    s.Equal(s.Y(c), s.ctx.MkAdd(s.Y(d), s.Num(dy)));
                    break;
                case [var d, "is", "between", var e, "and", var b]:           // D is between E and B
                    s.Equal(s.ctx.MkMul(s.Num("2"), s.X(d)), s.ctx.MkAdd(s.X(e), s.X(b)));
                    s.Equal(s.ctx.MkMul(s.Num("2"), s.Y(d)), s.ctx.MkAdd(s.Y(e), s.Y(b)));
                    break;
            }
        if (s.solver.Check() != Status.SATISFIABLE)
            throw new Exception("The constraints contradict each other");
        return s;
    }

    private ArithExpr Num(string n) => ctx.MkReal(int.Parse(n));

    public (double X, double Y) Locate(string name)
    {
        var model = solver.Model;
        var x = model.Evaluate(X(name), true);
        var y = model.Evaluate(Y(name), true);

        return (
            double.Parse(((RatNum)x).ToDecimalString(6), System.Globalization.CultureInfo.InvariantCulture), 
            double.Parse(((RatNum)y).ToDecimalString(6), System.Globalization.CultureInfo.InvariantCulture));
    }

    private void Equal(ArithExpr left, ArithExpr right) => solver.Add(ctx.MkEq(left, right));

    private RealExpr X(string name) => ctx.MkRealConst($"x_{name}");
    private RealExpr Y(string name) => ctx.MkRealConst($"y_{name}");

    public void Dispose()
    {
        solver.Dispose();
        ctx.Dispose();
    }
}
