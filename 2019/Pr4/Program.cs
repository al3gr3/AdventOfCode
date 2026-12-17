var lines = File.ReadAllText("TextFile1.txt").Split('-').Select(int.Parse).ToArray();

Console.WriteLine(Count(IsOk1));
Console.WriteLine(Count(IsOk2));

int Count(Func<int, bool> check)
{
    var res = 0;
    for (var i = lines[0]; i <= lines[1]; i++)
        if (check(i))
            res++;

    return res;
}

bool IsOk2(int n) => IsOk(n) &&
    // digits never decrease, so equal digits are adjacent: some digit must occur exactly twice
    n.ToString().CountBy(c => c).Any(g => g.Value == 2);

bool IsOk1(int n) => IsOk(n) &&
    // digits never decrease, so equal digits are adjacent: some digit must occur exactly twice
    n.ToString().CountBy(c => c).Any(g => g.Value >= 2);


bool IsOk(int n)
{
    var numbers = n.ToString().Select(c => int.Parse("" + c)).ToArray();
    var hasPair = false;
    for (var i = 1; i < numbers.Length; i++)
        if (numbers[i] < numbers[i - 1])
            return false;
    return true;
}