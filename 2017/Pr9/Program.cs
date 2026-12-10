var stream = File.ReadAllText("TextFile1.txt").Trim();
var depth = 0;
var score = 0;
var garbage = 0;
var inGarbage = false;
for (var i = 0; i < stream.Length; i++)
{
    var c = stream[i];
    if (c == '!')
        i++;
    else if (inGarbage)
    {
        if (c == '>')
            inGarbage = false;
        else
            garbage++;
    }
    else if (c == '<')
        inGarbage = true;
    else if (c == '{')
        score += ++depth;
    else if (c == '}')
        depth--;
}
Console.WriteLine(score);
Console.WriteLine(garbage);
