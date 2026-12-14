var lines = File.ReadAllLines("TextFile1.txt");

Console.WriteLine(First().Acc);

for (var i = 0; i < lines.Length; i++)
    foreach(var pair in new[] { ("nop", "jmp"), ("jmp", "nop")})
        if (lines[i].StartsWith(pair.Item1))
        {
            lines[i] = lines[i].Replace(pair.Item1, pair.Item2);
            var first = First();
            if (first.IsTerminated)
                Console.WriteLine(first.Acc);
            lines[i] = lines[i].Replace(pair.Item2, pair.Item1);
        }

(bool IsTerminated, int Acc) First()
{
    var pos = 0;
    var acc = 0;
    var visited = new HashSet<int>();
    while (pos < lines.Length)
    {
        if (!visited.Add(pos))
            return (false, acc);
        var number = int.Parse(lines[pos].Substring(4));
        if (lines[pos].StartsWith("acc"))
            acc += number;

        pos += lines[pos].StartsWith("jmp") ? number : 1;
    }
    return (true, acc);
}