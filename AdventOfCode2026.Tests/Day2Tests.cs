using AdventOfCode2026.Code;

namespace AdventOfCode2026.Tests;

public class Day2Tests
{
    [Fact]
    public void Day2_Solution1()
    {
        var day = new Day2("Day2Test");
        Assert.Equal("21", day.Solution1());
    }

    [Fact]
    public void Day2_Solution2()
    {
        var day = new Day2("Day2Test");
        Assert.Equal("33", day.Solution2());
    }
}