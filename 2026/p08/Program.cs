var lines = File.ReadAllLines("TextFile1.txt");
var seed = lines[0].Split(' ').Last();
var passwordStart = int.Parse(lines[1].Split(" ").Last());
var passwordLength = int.Parse(lines[2].Split(" ").Last());

var step = 0;
while (seed.Length < passwordStart + passwordLength)
{
    seed += new string([.. seed.Substring(step, step + 1).Reverse()]);
    step++;
}

Console.WriteLine(seed.Substring(passwordStart - 1, passwordLength));