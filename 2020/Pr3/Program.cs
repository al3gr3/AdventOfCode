var lines = File.ReadAllLines("TextFile1.txt");
var position = new Point(0, 0);
var result = 0;
while(position.Y < lines.Length)
{
    if (lines[position.Y][(int)position.X] == '#')
        result++;

    position.Y++;
    position.X = (position.X + 3) % lines[0].Length;
}
Console.WriteLine(result);