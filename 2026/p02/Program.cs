const string SEQ = "roygbv";
const string SEQ2 = SEQ + SEQ;

var line = File.ReadAllText("TextFile1.txt");

Console.WriteLine(PathLength(line));

var chars = line.CountBy(x => x).ToDictionary();
var sortOrder = string.Concat(SEQ2.Reverse().Skip(SEQ.Length - 1).Take(SEQ.Length));
var longest = string.Concat(sortOrder.Select(ch => new string(ch, chars.GetOrDefault(ch))));
Console.WriteLine(PathLength(longest));

static int PathLength(string line)
{
    var pos = 0;
    var result = 0;
    foreach (var ch in line)
    {
        var next = SEQ2.IndexOf(ch, pos + 1);
        result += next - pos;
        pos = next % SEQ.Length;
    }

    return result;
}