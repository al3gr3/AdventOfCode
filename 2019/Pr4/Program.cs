var lines = File.ReadAllText("TextFile1.txt").Split('-').Select(int.Parse).ToArray();

Console.WriteLine(First());

int First()
{
    var res = 0;
    for (var i = lines[0]; i <= lines[1]; i++)
        if (IsOk(i))
            res++;

    return res;
}

bool IsOk(int n)
{
    var numbers = n.ToString().Select(c => int.Parse("" + c)).ToArray();
    var hasPair = false;
    for (var i = 1; i < numbers.Length; i++)
    {
        if (numbers[i] < numbers[i - 1])
            return false;
        if (numbers[i] == numbers[i - 1])
            hasPair = true;
    }
    return hasPair;
}