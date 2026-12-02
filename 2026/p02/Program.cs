const string SEQ = "roygbv";
const string SEQ2 = SEQ + SEQ;

var line = File.ReadAllText("TextFile1.txt");

Console.WriteLine(PathLength(line));

var sortOrder = string.Concat(SEQ2.Reverse().Skip(SEQ.Length - 1).Take(SEQ.Length));
Console.WriteLine(PathLength(line.OrderBy(sortOrder.IndexOf)));

static int PathLength(IEnumerable<char> line)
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