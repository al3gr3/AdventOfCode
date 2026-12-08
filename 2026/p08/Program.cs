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

    long LengthAfter(long step) => seed.Length + step * (step + 1) / 2;

    // estimate the step, then correct it (never goes below 0, because Before(0) == seed.Length <= index)
    var lastStep = (long)Math.Sqrt(2.0 * (index - seed.Length));
    while (LengthAfter(lastStep) > index)
        lastStep--;
    while (LengthAfter(lastStep + 1) <= index)
        lastStep++;

    // we have found that after step number (lastStep + 1), password is long enough to contain index
    return FindIndexInSeed(lastStep + lastStep - (index - LengthAfter(lastStep)));
}