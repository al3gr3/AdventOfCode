var lines = File.ReadAllLines("TextFile1.txt");
var time = int.Parse(lines[0]);
var buses = lines[1].Split(',').Where(x => x != "x").Select(int.Parse).ToList();

for (var i = time; ; i++)
{
    var bus = buses.FirstOrDefault(b => i % b == 0);
    if (bus != 0)
    {
        Console.WriteLine(bus * (i - time));
        break;
    }
}