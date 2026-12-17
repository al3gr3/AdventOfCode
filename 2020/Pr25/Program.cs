using System.Numerics;

var numbers = File.ReadAllLines("TextFile1.txt").Select(int.Parse).ToArray();
Console.WriteLine(BigInteger.ModPow(numbers[1], FindCycles(numbers[0]), 20201227));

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