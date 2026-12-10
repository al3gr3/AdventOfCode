var numbers = File.ReadAllLines("TextFile1.txt");
Console.WriteLine(numbers.Sum(number => new SnailFishNumber(number).Calculate()));
//foreach(var number in numbers)
//    Console.WriteLine(new SnailFishNumber(number).Calculate());

internal class SnailFishNumber
{
    public SnailFishNumber(string s)
    {
        var stripped = s.Replace(" ", "");
        start:
        var countOfParentheses = 0;
        for (var i = stripped.Length - 1; i >= 0; i--)
        { 
            if (stripped[i] == ')')
                countOfParentheses++;
            else if (stripped[i] == '(')
                countOfParentheses--;
            else if ("*+".Contains(stripped[i]) && countOfParentheses == 0)
            {
                One = new SnailFishNumber(stripped.Substring(0, i));
                Two = new SnailFishNumber(stripped.Substring(i + 1));
                Action = stripped[i];
                return;
            }
        }
        if (stripped.StartsWith("("))
        {
            stripped = stripped.Substring(1, stripped.Length - 2);
            goto start;
        }
        Value = long.Parse(s);
    }

    public SnailFishNumber() { }

    internal long? Value;
    internal char Action;
    internal SnailFishNumber One, Two;

    public override string ToString() => Value.HasValue ? Value.ToString() : $"[{One}{Action}{Two}]";

    internal long Calculate()
    {
        if (Value.HasValue)
            return Value.Value;

        if (Action == '+')
            return One.Calculate() + Two.Calculate();
        else
            return One.Calculate() * Two.Calculate();
    }
}