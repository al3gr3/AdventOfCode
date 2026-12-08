var lines = File.ReadAllLines("TextFile1.txt");
var seed = lines[0].Split(' ').Last();
var passwordStart = int.Parse(lines[1].Split(" ").Last());
var passwordLength = int.Parse(lines[2].Split(" ").Last());

var result = new string(Enumerable.Range(passwordStart - 1, passwordLength).Select(i => seed[FindIndexInSeed(100000000000000L + i)]).ToArray());
Console.WriteLine(result);

int FindIndexInSeed(long index)
{
    if (index < seed.Length)
        return (int)index;
    if (index == seed.Length)
        return 0;

    var initial = (long)Math.Sqrt(index * 2);
    var checks = Enumerable.Range(-3, 4).Select(x => initial + x);
    foreach (var lastStep in checks)
    {
        var before = seed.Length + lastStep * (lastStep + 1) / 2;
        var after = before + lastStep + 1;
        // we have found that after step number (lastStep + 1), password is long enough to contain index
        if (before <= index && index < after)
            return (FindIndexInSeed(lastStep + lastStep - (index - before)));
    }
    throw new Exception("fail");
}