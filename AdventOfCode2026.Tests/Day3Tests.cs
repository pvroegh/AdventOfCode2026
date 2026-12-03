using AdventOfCode2026.Code;

namespace AdventOfCode2026.Tests;

public class Day3Tests
{
    [Fact]
    public void Day3_Solution1()
    {
        var day = new Day3("Day3Test");
        Assert.Equal("91", day.Solution1());
    }

    [Fact]
    public void Day3_Solution2()
    {
        var day = new Day3("Day3Test");
        Assert.Equal("196", day.Solution2());
    }
}