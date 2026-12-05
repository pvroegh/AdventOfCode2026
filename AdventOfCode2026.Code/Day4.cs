using System.Diagnostics;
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
            for (var instructionCount = 1; instructionCount <= barcode.Length; instructionCount++)
            {
                if (IsMatch(barcode, barcode.Substring(0, instructionCount), out var resultPattern))
                {
                    totalInstructionCount += instructionCount;
                    break;
                }
            }
        }
        return totalInstructionCount.ToString();
    }

    private bool IsMatch(string barcode, string pattern, out string resultPattern)
    {
        resultPattern = pattern;
        var currentPattern = pattern;
        var partsToScan = (int)Math.Ceiling(barcode.Length / (double)pattern.Length);
        var barcodePadded = barcode.PadRight(partsToScan * pattern.Length, '?');

        for (var partIndex = 1; partIndex < partsToScan; partIndex++)
        {
            var part = barcodePadded.Substring(partIndex * pattern.Length, pattern.Length);
            if (!CanMatch(part, currentPattern))
            {
                return false;
            }
            currentPattern = MergePattern(currentPattern, part);
        }

        resultPattern = currentPattern;
        return true;
    }

    private bool CanMatch(string barcodePart, string pattern)
    {
        for (var i = 0; i < pattern.Length; i++)
        {
            if (pattern[i] != '?' && barcodePart[i] != '?' && pattern[i] != barcodePart[i])
            {
                return false;
            }
        }
        return true;
    }

    private string MergePattern(string pattern, string barcodePart)
    {
        var merged = "";
        for (var i = 0; i < pattern.Length; i++)
        {
            if (barcodePart[i] == '?')
            {
                merged += pattern[i];
            }
            else if (pattern[i] == '?')
            {
                merged += barcodePart[i];
            }
            else if (barcodePart[i] == pattern[i])
            {
                merged += pattern[i];
            }
        }
        return merged;
    }

    public override string Solution2()
    {
        var barcode = string.Concat(Input);
        for (var instructionCount = 1; instructionCount <= barcode.Length; instructionCount++)
        {
            if (IsMatch(barcode, barcode.Substring(0, instructionCount), out var resultPattern))
            {
                return instructionCount.ToString();
            }
        }
        throw new InvalidOperationException("You're dumb...");
    }

}
