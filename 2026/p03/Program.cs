var lines = File.ReadAllLines("TextFile1.txt");

var dim = lines.Length;
First(lines, dim);
Second(lines, dim);

void Second(string[] lines, int dim)
{
    var res = 0;
    var points = new List<Point>();
    for (int y = 0; y < dim; y++)
        for (int x = 0; x < dim; x++)
            if (lines[y][x] == '#')
            {
                // this is topmost 
                for (var y1 = y + 1; y1 < dim; y1++)
                {
                    for (var x1 = x + 1; x1 < dim; x1++)
                        if (lines[y1][x1] == '#')
                        {
                            try
                            {
                                if (lines[y1 + x1 - x][x1 - (y1 - y)] == '#' && lines[y + (x1 - x)][x - (y1 - y)] == '#')
                                    res++;
                            }
                            catch
                            {
                                goto br;
                            }
                        }
                    br:;
                }
            }

    Console.WriteLine(res + First(lines, dim));
}

static int First(string[] lines, int dim)
{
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

    return res;
}