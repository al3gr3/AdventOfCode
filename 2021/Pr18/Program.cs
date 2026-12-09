var numbers = File.ReadAllLines("TextFile1.txt").Select(x => new SnailFishNumber(x)).ToArray();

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

    internal SnailFishNumber Reduce()
    {

        var stripped = this.ToString();
        var countOfParentheses = 0;
        for (var i = 0; i < stripped.Length; i++)
        {
            if (stripped[i] == '[')
                countOfParentheses++;
            else if (stripped[i] == ']')
                countOfParentheses--;
            else if (countOfParentheses == 5)
            {
                var j = stripped.IndexOf(']', i + 1);
                var pair = stripped.Substring(i, j - i)
                    .Split(',')
                    .Select(x => int.Parse(x))
                    .ToArray();

                // explode
                break;
            }
        }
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