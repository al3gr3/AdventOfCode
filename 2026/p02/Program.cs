var line = File.ReadAllText("TextFile1.txt");

Console.WriteLine(PathLength(line));

var chars = line.CountBy(x => x).ToDictionary();
var longest = string.Concat("rvbgyo".Select(ch => new string(ch, chars.GetOrDefault(ch))));
Console.WriteLine(PathLength(longest));

static int PathLength(string line)
{
    var seq = "roygbv" + "roygbv";
    var pos = 0;
    var result = 0;
    foreach (var ch in line)
    {
        var next = seq.IndexOf(ch, pos + 1);
        result += next - pos;
        pos = next % 6;
    }

    return result;
}