using Microsoft.VisualBasic;
using System.Diagnostics;
using System.Text.RegularExpressions;

namespace AdventOfCode2026.Code;

public class Day5(string? filename = null) : BaseDay(filename)
{
    private delegate string ButtonOperation(string displayValue, string[] args);
    private Dictionary<string, ButtonOperation> _buttonOperations = new()
    {
        { @"\[(\d)\]", (d, a) => d == "0" ? a[0] : d + a[0] }, // Append
        { @"\[\*(\d)\]", (d, a) => d == "0" ? "0" : (long.Parse(d) * long.Parse(a[0])).ToString() }, // Multiply
        { @"\[\/(\d)\]", (d, a) => d == "0" ? "0" : (long.Parse(d) / long.Parse(a[0])).ToString() }, // Divide
        { @"\[(\d)->(\d)\]", (d, a) => d.Replace(a[0], a[1]) }, // Replace
        { @"\[oct\]", (d, a) => Conversion.Oct(long.Parse(d)) }, // To octal
        { @"\[bksp\]", (d, a) => d.Length == 1 ? "0" : d[..^1] }, // Remove last digit
    };

    public override string Solution1()
    {
        var availableButtons = Input[0].Split(' ');
        var allCombinations = new List<List<string>>();

        foreach (var button1 in availableButtons.Where(x => x is not null))
        {
            allCombinations.Add([button1]);
            foreach (var button2 in availableButtons)
            {
                allCombinations.Add([button1, button2]);
                foreach (var button3 in availableButtons)
                {
                    allCombinations.Add([button1, button2, button3]);
                }
            }
        }
        var distinctValues = new HashSet<long>();
        foreach (var combination in allCombinations)
        {
            var displayValue = "0";
            foreach (var button in combination)
            {
                displayValue = PressButton(displayValue, button);
            }
            distinctValues.Add(long.Parse(displayValue));
        }
          
        return distinctValues.Sum().ToString();
    }

    private string PressButton(string displayValue, string button)
    {
        foreach (var operation in _buttonOperations)
        {
            var match = Regex.Match(button, operation.Key);
            if (match.Success)
            {
                displayValue = operation.Value(displayValue, match.Groups.Values.Skip(1).Select(x => x.Value).ToArray());
                break;
            }
        }

        return displayValue;
    }

    public override string Solution2()
    {
        var availableButtons = Input[0].Split(' ');
        var allCombinations = new List<List<string>>();

        var queue = new Queue<int>();
        queue.Enqueue(0);
        var discovered = new HashSet<int>() { 0 };

        do
        {
            var toDiscover = queue.Dequeue();
            foreach (var button in availableButtons)
            {
                var displayValue = PressButton(toDiscover.ToString(), button);
                if (displayValue.Length <= 4)
                {
                    if (discovered.Add(int.Parse(displayValue)))
                    {
                        queue.Enqueue(int.Parse(displayValue));
                    }
                }
            }
        }
        while (queue.Count > 0);

        return discovered.Sum().ToString();
    }
}
