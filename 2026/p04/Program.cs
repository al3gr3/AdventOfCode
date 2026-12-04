var lines = File.ReadAllLines("TextFile1.txt");
Console.WriteLine(lines.Select(x => FindShortestInstruction(x)).Sum(x => x.Length));
Console.WriteLine(FindShortestInstruction(string.Concat(lines)).Length);

string FindShortestInstruction(string line)
{
    for (var len = 1; len <= line.Length; len++)
    {
        var splits = line.Chunk(len).Select(chars => new string(chars)).ToArray();
        splits[^1] = splits[^1].PadRight(len, '?');
        var res = "";
        for (var i = 0; i < len; i++)
        {
            var letters = splits.Select(s => s[i]).Where(c => c != '?').Distinct().ToArray();
            if (letters.Length > 1)
                break; // this length is bad, have to try next one
            res += letters.Length == 1 ? letters[0] : '?';
        }
        if (res.Length == len)
            return res;
    }
    throw new Exception("len = line.Length should always yield result");
}