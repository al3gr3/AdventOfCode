var numbers = File.ReadAllLines("TextFile1.txt").Select(int.Parse).ToArray();
var card = numbers[0];
var door = numbers[1];
var cardCycles = FindCycles(card);
var res = 1L;
for (var i = 0; i < cardCycles; i++)
    res = res * door % 20201227;
Console.WriteLine(res);

int FindCycles(int number)
{
    var current = 1;
    var result = 0;
    while (current != number)
    {
        current = 7 * current % 20201227;
        result++;
    }
    return result;
}