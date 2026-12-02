const string SEQ = "roygbv";
var line = File.ReadAllText("TextFile1.txt");

Console.WriteLine(PathLength(line));

var chars = line.CountBy(x => x).ToDictionary();
var sortOrder = SEQ[0] + string.Concat(SEQ.Skip(1).Reverse());
var longest = string.Concat(sortOrder.Select(ch => new string(ch, chars.GetOrDefault(ch))));
Console.WriteLine(PathLength(longest));

static int PathLength(string line)
{
    var seq = SEQ + SEQ;
    var pos = 0;
    var result = 0;
    foreach (var ch in line)
    {
        var next = seq.IndexOf(ch, pos + 1);
        result += next - pos;
        pos = next % SEQ.Length;
    }

    return result;
}