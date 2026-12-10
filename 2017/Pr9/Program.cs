var stream = File.ReadAllText("TextFile1.txt");

var nestedGroups = 0;
var groupResults = 0;
for (int i = 0; i < stream.Length; i++)
{
    if (stream[i] == '{')
    {
        nestedGroups++;
    }
    else if (stream[i] == '}')
    {
        groupResults += nestedGroups;
        nestedGroups--;
    }
    else if (stream[i] == '<')
    {
        while (stream[i] != '>')
        {
            i++;
            if (stream[i] == '!')
                i += 2;
        }
    }
}
Console.WriteLine(groupResults);