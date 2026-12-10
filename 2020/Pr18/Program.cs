var numbers = File.ReadAllLines("TextFile1.txt").Select(x => new SnailFishNumber(x)).ToArray();
foreach(var number in numbers.Skip(1))
    Console.WriteLine(number.Calculate());

internal class SnailFishNumber
{
    public SnailFishNumber(string s)
    {
        var stripped = s.Replace(" ", "");
        var countOfParentheses = 0;
        for (var i = 0; i < stripped.Length; i++)
        {
            if (stripped[i] == '(')
                countOfParentheses++;
            else if (stripped[i] == ')')
                countOfParentheses--;
            else if ("*+".Contains(stripped[i]) && countOfParentheses == 0)
            {
                One = new SnailFishNumber(stripped.Substring(0, i));
                Two = new SnailFishNumber(stripped.Substring(i + 1));
                Action = stripped[i];
                return;
            }
        }

        Value = int.Parse(s);
    }

    public SnailFishNumber() { }

    internal int? Value;
    internal char Action;
    internal SnailFishNumber One, Two;

    public override string ToString() => Value.HasValue ? Value.ToString() : $"[{One}{Action}{Two}]";

    internal int Calculate()
    {
        if (Value.HasValue)
            return Value.Value;

        if (Action == '+')
            return One.Calculate() + Two.Calculate();
        else
            return One.Calculate() * Two.Calculate();
    }
}