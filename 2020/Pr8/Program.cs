var lines = File.ReadAllLines("TextFile1.txt");

Console.WriteLine(First());

int First()
{
    var pos = 0;
    var acc = 0;
    var visited = new HashSet<int>();
    while (true)
    {
        if (visited.Contains(pos))
            return acc;
        visited.Add(pos);
        if (lines[pos].StartsWith("nop"))
            pos++;
        else if (lines[pos].StartsWith("acc"))
        {
            acc += int.Parse(lines[pos].Substring(4));
            pos++;
        }
        else if (lines[pos].StartsWith("jmp"))
            pos += int.Parse(lines[pos].Substring(4));
    }
    throw new Exception();
}