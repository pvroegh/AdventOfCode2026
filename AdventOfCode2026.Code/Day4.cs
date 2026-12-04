using System.Security.Cryptography.X509Certificates;
using System.Text.RegularExpressions;

namespace AdventOfCode2026.Code;

public class Day4(string? filename = null) : BaseDay(filename)
{
    public override string Solution1()
    {
        var totalInstructionCount = 0;
        foreach (var barcode in Input)
        {
            for (var instructionCount = 1; instructionCount < barcode.Length; instructionCount++)
            {
                if (IsMatch(barcode, barcode.Substring(0, instructionCount)))
                {
                    totalInstructionCount += instructionCount;
                    break;
                }
            }
        }
        return totalInstructionCount.ToString();
    }

    private bool IsMatch(string barcode, string pattern)
    {
        var repeatedRegexPattern = 
            string.Concat(
                Enumerable.Repeat(pattern, (int)Math.Ceiling(barcode.Length / (decimal)pattern.Length)))
            .Substring(0, barcode.Length)
            .Replace("?", "x");
        
        return Regex.IsMatch(barcode.Replace("?", "x"), repeatedRegexPattern);
    }

    public override string Solution2()
    {
        return "";
    }

}
