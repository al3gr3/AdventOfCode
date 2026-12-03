var lines = File.ReadAllLines("TextFile1.txt");
var dim = lines.Length;

Console.WriteLine(First());
Console.WriteLine(Second());

int Second()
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
                                if (lines[y1 + (x1 - x)][x1 - (y1 - y)] == '#' && lines[y + (x1 - x)][x - (y1 - y)] == '#')
                                    res++;
                            }
                            catch
                            {
                                break;
                            }
                        }
                }
            }

    return res + First();
}

int First()
{
    var res = 0;
    for (int y = 0; y < dim; y++)
        for (int x = 0; x < dim; x++)
            if (lines[y][x] == '#')
            {
                // this is leftmost topmost

                for (var x1 = x + 1; x1 < dim; x1++)
                    if (lines[y][x1] == '#')
                    {
                        var size = x1 - x;
                        if (y + size < dim)
                        {
                            if (lines[y + size][x] == '#' && lines[y + size][x1] == '#')
                                res++;
                        }
                        else
                            break;
                    }
            }

    return res;
}