const string SEQ = "roygbv";
const string SEQ2 = SEQ + SEQ;

var line = File.ReadAllText("TextFile1.txt");

Console.WriteLine(PathLength(line));
Console.WriteLine(PathLength2(line));
Console.WriteLine(PathLength2a(line));
Console.WriteLine(PathLength3(line));

var sortOrder = string.Concat(SEQ2.Reverse().Skip(SEQ.Length - 1).Take(SEQ.Length));
var sortedLine = line.OrderBy(sortOrder.IndexOf);
Console.WriteLine(PathLength(sortedLine));
Console.WriteLine(PathLength2(sortedLine));
Console.WriteLine(PathLength2a(sortedLine));
Console.WriteLine(PathLength3(sortedLine));

static int PathLength2(IEnumerable<char> line) =>
    line.Prepend(SEQ[0]).Zip(line, (a, b) => (posA: SEQ2.IndexOf(a), b))
    .Sum(p => SEQ2.IndexOf(p.b, p.posA + 1) - p.posA);

static int PathLength2a(IEnumerable<char> line) =>
    line.Zip(line.Skip(1), (a, b) => (posA: SEQ2.IndexOf(a), b))
    .Sum(p => SEQ2.IndexOf(p.b, p.posA + 1) - p.posA)
    + SEQ2.IndexOf(line.First(), 1);

static int PathLength3(IEnumerable<char> line) =>
    line.Aggregate((pos: 0, result: 0), (acc, ch) =>
    {
        var next = SEQ2.IndexOf(ch, acc.pos + 1);
        return (next % SEQ.Length, acc.result + next - acc.pos);
    }).result;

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