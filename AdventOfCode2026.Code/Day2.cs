namespace AdventOfCode2026.Code;

public class Day2(string? filename = null) : BaseDay(filename)
{
    private string _waypoints = "roygbv";
    
    public override string Solution1()
    {
        return CalculateDistance(Input[0]);
    }

    private string CalculateDistance(string program)
    {
        var totalSteps = 0;
        var pos = 0;
        foreach (var chr in program)
        {
            var posInWaypoints = _waypoints.IndexOf(chr);
            totalSteps += posInWaypoints > pos ? posInWaypoints - pos : posInWaypoints + (_waypoints.Length - pos);
            pos = posInWaypoints;
        }
        
        return totalSteps.ToString();
    }

    public override string Solution2()
    {
        var distancesFromZero = new Dictionary<char, int>()
        {
            { 'r', 6 },
            { 'o', 1 },
            { 'y', 2 },
            { 'g', 3 },
            { 'b', 4 },
            { 'v', 5 },
        };

        var grouped = new String(Input[0]
            .GroupBy(c => distancesFromZero[c])
            .OrderByDescending(g => g.Key)    
            .SelectMany(g => g).ToArray());

        return CalculateDistance(grouped);
    }
}
