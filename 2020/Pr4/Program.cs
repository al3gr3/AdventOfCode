using System.Diagnostics.Metrics;
using System.Drawing;

var text = File.ReadAllText("TextFile1.txt").Replace("\r\n", "\n");

// passports are separated by a blank line; fields are "key:value" separated by a space or a newline
var passports = text
    .Split("\n\n", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
    .Select(block => block
        .Split([' ', '\n'], StringSplitOptions.RemoveEmptyEntries)
        .Select(field => field.Split(':'))
        .ToDictionary(kv => kv[0], kv => kv[1]))
    .ToList();

Console.WriteLine(passports.Count(IsValid));

bool IsValid(Dictionary<string, string> pass) =>
    new[]
    {
        "byr",
        "iyr",
        "eyr",
        "hgt",
        "hcl",
        "ecl",
        "pid",
        //"cid",
    }.All(x => pass.ContainsKey(x));