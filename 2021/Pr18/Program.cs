var numbers = File.ReadAllLines("TextFile1.txt").Select(x => new SnailFishNumber(x)).ToArray();

var s = new SnailFishNumber("[[[[4,3],4],4],[7,[[8,4],9]]]").Add(new SnailFishNumber("[1,1]"));
s.Reduce();
Console.WriteLine(s);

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

    internal SnailFishNumber Add(SnailFishNumber two) => new() { One = this, Two = two };
    public override string ToString() => Value.HasValue ? Value.ToString() : $"[{One},{Two}]";

    internal void Recurse(List<(SnailFishNumber, int)> dfs, int depth)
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
        var isChanged = false;
        start:
        do
        {
            isChanged = false;

            var dfs = new List<(SnailFishNumber, int)>();
            this.Recurse(dfs, 0);
            var toExplodeIndex = dfs.FindIndex(x => x.Item2 == 4);
            if (toExplodeIndex > -1)
            {
                isChanged = true;

                var one = dfs[toExplodeIndex].Item1.One.Value.Value;
                var two = dfs[toExplodeIndex].Item1.Two.Value.Value;
                dfs[toExplodeIndex].Item1.Value = 0;
                if (toExplodeIndex > 0)
                    dfs[toExplodeIndex - 1].Item1.Value += one;
                if (toExplodeIndex < dfs.Count - 1)
                    dfs[toExplodeIndex + 1].Item1.Value += two;
            }
        } while (isChanged);

        if (this.Split())
            goto start;
     }

    internal bool Split()
    {
        if (Value >= 10)
        {
            One = new SnailFishNumber { Value = Value / 2 };
            Two = new SnailFishNumber { Value = (int)Math.Ceiling(Value.Value / (decimal)2) };
            Value = null;
            return true;
        }
        else 
            return One.Split() || Two.Split();
    }
}