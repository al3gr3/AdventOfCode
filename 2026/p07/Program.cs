using Microsoft.Z3;

var ctx = new Context();
var solver = ctx.MkSolver();

var lines = File.ReadAllLines("TextFile1.txt");
foreach (var line in lines)
    switch (line.Split(' ', ','))
    {
        case [var a, "is", "at", var x, var y]:             // A is at 10,20            => A = (x, y)
            Equal(X(a), Num(x));
            Equal(Y(a), Num(y));
            break;
        case [var c, "is", var dx, var dy, "from", var d]:  // C is -91,+60 from D      => C = D + (dx, dy)
            Equal(X(c), ctx.MkAdd(X(d), Num(dx)));
            Equal(Y(c), ctx.MkAdd(Y(d), Num(dy)));
            break;
        case [var d, "is", "between", var e, "and", var b]: // D is between E and B     => 2*D = E + B
            Equal(ctx.MkMul(Num("2"), X(d)), ctx.MkAdd(X(e), X(b)));
            Equal(ctx.MkMul(Num("2"), Y(d)), ctx.MkAdd(Y(e), Y(b)));
            break;
    }
if (solver.Check() != Status.SATISFIABLE)
    throw new Exception("The constraints contradict each other");

Locate("SHOVEL");
Locate("X");

ArithExpr Num(string n) => ctx.MkReal(int.Parse(n));
void Equal(ArithExpr left, ArithExpr right) => solver.Add(ctx.MkEq(left, right));
RealExpr X(string name) => ctx.MkRealConst($"x_{name}");
RealExpr Y(string name) => ctx.MkRealConst($"y_{name}");

void Locate(string name)
{
    var model = solver.Model;
    var x = model.Evaluate(X(name), true);
    var y = model.Evaluate(Y(name), true);
    Console.WriteLine($"{x},{y}");
}