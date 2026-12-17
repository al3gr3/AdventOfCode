var lines = File.ReadAllText("TextFile1.txt").Split('-').Select(int.Parse).ToArray();

Console.WriteLine(Count(IsOk1));
Console.WriteLine(Count(IsOk2));

int Count(Func<string, bool> check)
{
    var res = 0;
    for (var i = lines[0]; i <= lines[1]; i++)
        if (check(i.ToString()))
            res++;

    return res;
}

bool IsOk2(string n) => IsOk(n) &&
    // digits never decrease, so equal digits are adjacent: some digit must occur exactly twice
    n.CountBy(c => c).Any(g => g.Value == 2);

bool IsOk1(string n) => IsOk(n) &&
    n.CountBy(c => c).Any(g => g.Value >= 2);

bool IsOk(string n) => n.Select((c, i) => (c, i)).Skip(1).All(x => x.c >= n[x.i - 1]);