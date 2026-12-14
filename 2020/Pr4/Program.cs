using System.Diagnostics.Metrics;
using System.Drawing;
using static System.Runtime.InteropServices.JavaScript.JSType;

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
Console.WriteLine(passports.Count(x => IsValid(x) && IsValid2(x)));

bool IsValid2(Dictionary<string, string> pass)
{
    try
    {
        //byr(Birth Year) - four digits; at least 1920 and at most 2002.
        var byr = int.Parse(pass["byr"]);
        if (1920 > byr || byr > 2002)
            return false;
        //iyr(Issue Year) - four digits; at least 2010 and at most 2020.
        var iyr = int.Parse(pass["iyr"]);
        if (2010 > iyr || iyr > 2020)
            return false;
        //eyr(Expiration Year) - four digits; at least 2020 and at most 2030.
        var eyr = int.Parse(pass["eyr"]);
        if (2020 > eyr || eyr > 2030)
            return false;

        //hgt(Height) - a number followed by either cm or in:
        //If cm, the number must be at least 150 and at most 193.
        //If in, the number must be at least 59 and at most 76.
        var hgt = pass["hgt"];
        var size = int.Parse(hgt.Substring(0, hgt.Length - 2));
        var unit = hgt.Substring(hgt.Length - 2);
        if (unit == "cm")
        {
            if (150 > size || size > 193)
                return false;
        }
        else if (unit == "in")
        {
            if (59 > size || size > 76)
                return false;
        }
        else
            return false;

        //hcl (Hair Color) - a # followed by exactly six characters 0-9 or a-f.
        var hcl = pass["hcl"];
        if (hcl.Length != 7 || hcl[0] != '#' || !hcl.Skip(1).All(c => "0123456789abcdef".Contains(c)))
            return false;
        //ecl (Eye Color) - exactly one of: amb blu brn gry grn hzl oth.
        if (!"amb blu brn gry grn hzl oth".Split(' ').Contains(pass["ecl"]))
            return false;
        
        //pid (Passport ID) - a nine-digit number, including leading zeroes.
        var pid = pass["pid"];
        if (pid.Length != 9 || !pid.All(c => "0123456789".Contains(c)))
            return false;
        
        //cid (Country ID) - ignored, missing or not.
        return true;
    }
    catch
    {
        return false;
    }
}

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