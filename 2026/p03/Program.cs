var lines = File.ReadAllLines("TextFile1.txt");

var dim = lines.Length;

var res = 0;
for (int y = 0; y < dim; y++)
{
    var points = new List<Point>();
    for (int x = 0; x < dim; x++)
        if (lines[y][x] == '#')
            points.Add(new Point { X = x, Y = y });

    for (int i = 0; i < points.Count() - 1; i++)
        for (int j = i + 1; j < points.Count(); j++)
        {
            var size = points[j].X - points[i].X;
            if (y + size < dim && lines[y + size][points[i].X] == '#' && lines[y + size][points[j].X] == '#')
                res++;
        }
}

Console.WriteLine(res);