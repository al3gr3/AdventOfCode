var orig = File.ReadAllText("TextFile1.txt").Split(',').Select(int.Parse).ToArray();

Console.WriteLine(TryPair(12, 2));

Console.WriteLine(Second());

int TryPair(int a, int b)
{
    var numbers = orig.ToArray();
    numbers[1] = a;
    numbers[2] = b;
    var i = 0;
    while (numbers[i] != 99)
    {
        (var n1, var n2, var n3) = (numbers[i + 1], numbers[i + 2], numbers[i + 3]);
        if (numbers[i] == 1)
            numbers[n3] = numbers[n1] + numbers[n2];
        else if (numbers[i] == 2)
            numbers[n3] = numbers[n1] * numbers[n2];
        else
            throw new Exception();
        i += 4;
    }

    return numbers[0];
}

int Second()
{
    for (var i = 0; i <= 99; i++)
        for (var j = 0; j <= 99; j++)
            try
            {
                if (TryPair(i, j) == 19690720)
                    return 100 * i + j;
            }
            catch { }
    throw new Exception();
}