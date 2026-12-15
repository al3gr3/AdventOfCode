var lines = File.ReadAllLines("TextFile1.txt");

// "mask = 36 chars of 0/1/X" starts a new block, each "mem[address] = value" line belongs to the latest mask
var blocks = new List<(string Mask, List<(long Address, long Value)> Writes)>();
foreach (var line in lines)
{
    var parts = line.Split(" = ");
    if (parts[0] == "mask")
        blocks.Add((parts[1], []));
    else
        blocks[^1].Writes.Add((long.Parse(parts[0]["mem[".Length..^1]), long.Parse(parts[1])));
}

var dict = new Dictionary<long, long>();

foreach (var block in blocks)
{
    var or = Convert.ToInt64(block.Mask.Replace('X', '0'), 2); // force 1s from mask
    var and = Convert.ToInt64(block.Mask.Replace('X', '1'), 2); // force 0s from mask
    foreach (var (address, value) in block.Writes)
        dict[address] = (value & and) | or;
}
Console.WriteLine(dict.Sum(kvp => kvp.Value));

long Mask(string mask, long value)
{
    long result = 0;
    long power2 = 1;
    foreach (var c in mask.Reverse())
    {
        result += power2 * (c == '1' ? 1 : (c == '0' ? 0 : value % 2));
        power2 *= 2;
        value /= 2;
    }
    return result;
}
