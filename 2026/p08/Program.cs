var lines = File.ReadAllLines("TextFile1.txt");
var seed = lines[0].Split(' ').Last();
var passwordStart = int.Parse(lines[1].Split(" ").Last());
var passwordLength = int.Parse(lines[2].Split(" ").Last());

string Password(long offset) => new string(Enumerable.Range(passwordStart - 1, passwordLength).Select(i => seed[FindIndexInSeed(offset + i)]).ToArray());

Console.WriteLine(Password(0));
Console.WriteLine(Password(100000000000000L));

int FindIndexInSeed(long index)
{
    if (index < seed.Length)
        return (int)index;

    long LengthAfter(long step) => seed.Length + step * (step + 1) / 2;

    // estimate the step, then correct it (never goes below 0, because LengthAfter(0) == seed.Length <= index)
    var lastStep = (long)Math.Sqrt(2.0 * (index - seed.Length));
    while (LengthAfter(lastStep) > index)
        lastStep--;

    // we have found that after step number (lastStep + 1), password is long enough to contain index
    var offset = index - LengthAfter(lastStep);
    return FindIndexInSeed(lastStep - 1 + (lastStep + 1 - offset));
}