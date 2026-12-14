var lines = File.ReadAllLines("TextFile1.txt").Select(Parse);

(int, int, char, string) Parse(string line)
{
    var splits = line.Split(['-', ' ', ':']);
    return (int.Parse(splits[0]), int.Parse(splits[1]), splits[2][0], splits.Last());
}

Console.WriteLine(lines.Count(IsValid));
Console.WriteLine(lines.Count(IsValid2));

bool IsValid((int, int, char, string) pass)
{
    var actual = pass.Item4.Count(c => c == pass.Item3);
    return pass.Item1 <= actual && actual <= pass.Item2;
}

bool IsValid2((int, int, char, string) pass) =>
    pass.Item4[pass.Item1 - 1] == pass.Item3 ^ pass.Item4[pass.Item2 - 1] == pass.Item3;
