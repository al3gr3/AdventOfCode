var numbers = File.ReadAllLines("TextFile1.txt").Select(x => x.Replace(" ", "")).ToArray();
Console.WriteLine(numbers.Sum(number => SnailFishNumber.Parse(number).Calculate()));
Console.WriteLine(numbers.Sum(number => SnailFishNumber.Parse2(number).Calculate()));

internal class SnailFishNumber
{
    public static SnailFishNumber Parse(string s)
    {
        var countOfParentheses = 0;
        for (var i = s.Length - 1; i >= 0; i--)
        {
            if (s[i] == ')')
                countOfParentheses++;
            else if (s[i] == '(')
                countOfParentheses--;
            else if ("*+".Contains(s[i]) && countOfParentheses == 0)
                return new SnailFishNumber
                {
                    One = Parse(s.Substring(0, i)),
                    Two = Parse(s.Substring(i + 1)),
                    Action = s[i],
                };
        }

        if (s.StartsWith("("))
            return Parse(s.Substring(1, s.Length - 2));
        return new SnailFishNumber
        {
            Value = long.Parse(s),
        };
    }

    internal static SnailFishNumber Parse2(string s) =>
        FindAction(s, '*') ??
        FindAction(s, '+') ??
        (
            s.StartsWith("(")
                ? Parse2(s.Substring(1, s.Length - 2))
                : new SnailFishNumber
                {
                    Value = long.Parse(s),
                }
        );

    private static SnailFishNumber FindAction(string s, char action)
    {
        var countOfParentheses = 0;
        for (var i = 0; i < s.Length; i++)
        {
            if (s[i] == '(')
                countOfParentheses++;
            else if (s[i] == ')')
                countOfParentheses--;
            else if (s[i] == action && countOfParentheses == 0)
                return new SnailFishNumber
                {
                    One = Parse2(s.Substring(0, i)),
                    Two = Parse2(s.Substring(i + 1)),
                    Action = action,
                };
        }

        return null;
    }

    internal long? Value;
    internal char Action;
    internal SnailFishNumber One, Two;

    internal long Calculate() => Value.HasValue
        ? Value.Value
        : Action == '+' 
            ? One.Calculate() + Two.Calculate()
            : One.Calculate() * Two.Calculate();
}