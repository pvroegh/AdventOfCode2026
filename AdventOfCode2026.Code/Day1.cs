namespace AdventOfCode2026.Code;

public class Day1(string? filename = null) : BaseDay(filename)
{
    public override string Solution1()
    {
        return Input
            .Select(int.Parse)
            .GroupBy(n => n)
            .OrderByDescending(g => g.Count())
            .Select(g => g.Key)
            .Take(3)
            .Aggregate(1, (x, y) => x * y)
            .ToString();
    }

    public override string Solution2()
    {
        return Input
            .Select(int.Parse)
            .GroupBy(n => n)
            .OrderBy(g => g.Count())
            .Select(g => g.Key)
            .Take(3)
            .Aggregate(1, (x, y) => x * y)
            .ToString();
    }
}
