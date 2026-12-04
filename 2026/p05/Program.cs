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
            var letters = splits.Select(split => split[i]).Where(c => c != '?').Distinct().ToArray();
            if (letters.Length > 1)
                // this length is bad, have to try next one
                break;
            res += letters.Length == 1 ? letters[0] : '?';
        }
        if (res.Length == len)
            return res;        
    }
    throw new Exception("len = line.Length should always yield result");
}

List<string> Split(string line, int len)
{
    var result = new List<string>();
    var pos = 0;
    var lineLength = line.Length;
    line += new string('?', lineLength);
    while (pos < lineLength)
    {
        result.Add(line.Substring(pos, len));
        pos += len;
    }
    return result;
}