using AdventOfCode2026.Code;

namespace AdventOfCode2026.Tests;

public class Day5Tests
{
    [Fact]
    public void Day5_Solution1()
    {
        var day = new Day5("Day5Test");
        Assert.Equal("4268", day.Solution1());
    }

    [Fact]
    public void Day5_Solution2()
    {
        var day = new Day5("Day5Test");
        Assert.Equal("35332647", day.Solution2());
    }
}