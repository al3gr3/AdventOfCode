var numbers = File.ReadAllLines("TextFile1.txt").Select(int.Parse).ToArray();
var cardCycles = FindCycles(numbers[0]);
var res = 1L;
for (var i = 0; i < cardCycles; i++)
    res = res * numbers[1] % 20201227;
Console.WriteLine(res);

int FindCycles(int number)
{
    var current = 1;
    var result = 0;
    while (current != number)
    {
        current = current * 7 % 20201227;
        result++;
    }
    return result;
}