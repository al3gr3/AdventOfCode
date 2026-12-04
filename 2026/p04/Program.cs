var lines = File.ReadAllLines("TextFile1.txt");
Console.WriteLine(lines.Select(x => FindShortestInstruction(x)).Sum(x => x.Length));
Console.WriteLine(FindShortestInstruction(string.Concat(lines)).Length);
    
    
string FindShortestInstruction(string line)
{
    for (var len = 1; len <= line.Length; len++)
    {
        var splits = Split(line, len);
        var res = "";
        for (var i = 0; i < len; i++)
        {
            var chars = splits.Select(split => split[i]).Distinct().Order().ToArray();
            if (chars.Length == 1)
                res += chars[0];
            else if (chars.Length == 2 && chars.Contains('?'))
                res += chars[1];
            else
                // this length is bad, have to try next one
                goto nextLength;
        }

        return res;
        nextLength:;
    }
    throw new Exception();
}

List<string> Split(string line, int len)
{
    var result = new List<string>();
    var pos = 0;
    while (pos < line.Length)
    {
        if (pos + len > line.Length)
        {
            var last = line.Substring(pos);
            last += new string('?', pos + len - line.Length);
            result.Add(last);
        }
        else
            result.Add(line.Substring(pos, len));
        pos += len;
    }
    return result;
}