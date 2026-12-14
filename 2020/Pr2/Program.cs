var lines = File.ReadAllLines("TextFile1.txt");
Console.WriteLine(lines.Count(line => IsValid(line)));

bool IsValid(string line)
{
    //13-15 c: cqbhncccjsncqcc
    var splits = line.Split(['-', ' ', ':']);
    var rangeA = int.Parse(splits[0]);
    var rangeB = int.Parse(splits[1]);
    var actual = splits.Last().Count(c => c == splits[2][0]);
    return rangeA <= actual && actual <= rangeB;
}