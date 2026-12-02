var line = File.ReadAllText("TextFile1.txt");

int res = PathLength(line);
Console.WriteLine(res);

var chars = line.CountBy(x => x).ToDictionary();

var longest = String.Concat("rvbgyo".SelectMany(ch => chars.ContainsKey(ch) ? new string(ch, chars[ch]) : ""));
Console.WriteLine(PathLength(longest));

static int PathLength(string line)
{
    var seq = "roygbv" + "roygbv";
    var pos = 0;
    var res = 0;
    foreach (var ch in line)
    {
        var next = seq.IndexOf(ch, pos + 1);
        res += next - pos;
        pos = next % 6;
    }

    return res;
}