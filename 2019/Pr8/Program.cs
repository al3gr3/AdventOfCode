var input = File.ReadAllText("TextFile1.txt");
var width = 25;
var height = 6;
var layers = input.Chunk(width * height).ToArray();
var fewest0 = layers.MinBy(x => x.Count(c => c == '0'));
Console.WriteLine(fewest0.Count(c => c == '1') * fewest0.Count(c => c == '2'));
layers[0].Select((c,i) => layers.Select(x => x[i]).FirstOrDefault(c => "01".Contains(c)))
    .Chunk(width).ToList().ForEach(x => Console.WriteLine(new string(x).Replace('0', '.')));