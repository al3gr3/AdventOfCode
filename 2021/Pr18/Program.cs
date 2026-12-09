var numbers = File.ReadAllLines("TextFile1.txt").Select(x => new SnailFishNumber(x)).ToArray();

var sum = numbers[0];
foreach(var number in numbers.Skip(1))
    sum = sum.Add(number);
Console.WriteLine(sum.Magnitude);

var max = numbers.SelectMany((a, i) => numbers.Where((b, j) => i != j), (a, b) => (a, b)).Max(p => p.a.Add(p.b).Magnitude);
Console.WriteLine(max);

internal class SnailFishNumber
{
    public SnailFishNumber(string s)
    {
        if (s.StartsWith('['))
        {
            var stripped = s.Substring(1, s.Length - 2);
            // find first ',' on zero level
            var countOfParentheses = 0;
            for (var i = 0; i < stripped.Length; i++)
            {
                if (stripped[i] == '[')
                    countOfParentheses++;
                else if (stripped[i] == ']')
                    countOfParentheses--;
                else if (stripped[i] == ',' && countOfParentheses == 0)
                {
                    One = new SnailFishNumber(stripped.Substring(0, i));
                    Two = new SnailFishNumber(stripped.Substring(i + 1));
                    break;
                }
            }
        }
        else
            Value = int.Parse(s);
    }

    public SnailFishNumber() { }

    internal int? Value;
    internal SnailFishNumber One, Two;
    internal int Magnitude => Value ?? One.Magnitude * 3 + Two.Magnitude * 2;

    private SnailFishNumber Clone() => new SnailFishNumber(this.ToString());
    internal SnailFishNumber Add(SnailFishNumber two)
    {
        var newNumber = new SnailFishNumber
        { 
            One = this.Clone(), 
            Two = two.Clone(),
        };
        newNumber.Reduce();
        return newNumber;
    }
    public override string ToString() => Value.HasValue ? Value.ToString() : $"[{One},{Two}]";

    // all nodes in depth-first order: a pair is followed by its two children
    private void Recurse(List<(SnailFishNumber Node, int Depth)> dfs, int depth)
    {
        dfs.Add((this, depth));
        if (!Value.HasValue)
        {
            One.Recurse(dfs, depth + 1);
            Two.Recurse(dfs, depth + 1);
        }
    }
    internal void Reduce()
    {
        // one reduction per iteration, explodes before splits; stop when neither applies
        while (Explode() || Split()) { }
    }

    private bool Explode()
    {
        var dfs = new List<(SnailFishNumber Node, int Depth)>();
        this.Recurse(dfs, 0);
        // a pair nested inside four pairs; its two children are always regular numbers
        var toExplodeIndex = dfs.FindIndex(x => x.Depth == 4 && !x.Node.Value.HasValue);
        if (toExplodeIndex < 0)
            return false;

        var toExplode = dfs[toExplodeIndex].Node;
        // the children are right after the pair: the closest regular numbers outside it are before it and after them
        var left = dfs.FindLastIndex(toExplodeIndex - 1, x => x.Node.Value.HasValue);
        var right = dfs.FindIndex(toExplodeIndex + 3, x => x.Node.Value.HasValue);
        if (left >= 0)
            dfs[left].Node.Value += toExplode.One.Value;
        if (right >= 0)
            dfs[right].Node.Value += toExplode.Two.Value;

        toExplode.Value = 0;
        toExplode.One = null;
        toExplode.Two = null;
        return true;
    }

    internal bool Split()
    {
        if (Value >= 10)
        {
            One = new SnailFishNumber { Value = Value / 2 };
            Two = new SnailFishNumber { Value = (Value.Value + 1) / 2 };
            Value = null;
            return true;
        }
        else if (!Value.HasValue)
            return One.Split() || Two.Split();
        else 
            return false;
    }
}