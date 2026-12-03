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
            if (lines[y][x] == '#') // topmost 
            {
                for (var y1 = y + 1; y1 < dim; y1++)
                {
                    for (var x1 = x + 1; x1 < dim; x1++)
                        if (lines[y1][x1] == '#') // rightmost
                        {
                            if (y1 + (x1 - x) >= dim)
                                goto nextTop;
                            if (x - (y1 - y) < 0)
                                goto nextRow;
                            
                            if (lines[y1 + (x1 - x)][x1 - (y1 - y)] == '#' // bottom
                                && lines[y + (x1 - x)][x - (y1 - y)] == '#') // leftmost
                                res++;
                        }
                    nextRow:;
                }
                nextTop:;
            }

    return res + First();
}

int First()
{
    var res = 0;
    for (int y = 0; y < dim; y++)
        for (int x = 0; x < dim; x++)
            if (lines[y][x] == '#') // this is leftmost topmost
            {
                for (var x1 = x + 1; x1 < dim; x1++)
                    if (lines[y][x1] == '#') // right top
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