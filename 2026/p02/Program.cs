const string SEQ = "roygbv";
const string SEQ2 = SEQ + SEQ;

var line = File.ReadAllText("TextFile1.txt");

Console.WriteLine(PathLength(line));
Console.WriteLine(PathLength2(line));

var sortOrder = string.Concat(SEQ2.Reverse().Skip(SEQ.Length - 1).Take(SEQ.Length));
Console.WriteLine(PathLength(line.OrderBy(sortOrder.IndexOf)));
Console.WriteLine(PathLength2(line.OrderBy(sortOrder.IndexOf)));

static int PathLength2(IEnumerable<char> line) =>
    line.Prepend(SEQ[0]).Zip(line, (a, b) => (posA: SEQ2.IndexOf(a), b))
    .Sum(p => SEQ2.IndexOf(p.b, p.posA + 1) - p.posA);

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