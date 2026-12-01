using AdventOfCode2026.Code;

namespace AdventOfCode2026.Tests;

public class Day1Tests
{
    [Fact]
    public void Day1_Solution1()
    {
        var day = new Day1("Day1Test");
        Assert.Equal("186276", day.Solution1());
    }

    [Fact]
    public void Day1_Solution2()
    {
        var day = new Day1("Day1Test");
        Assert.Equal("193050", day.Solution2());
    }
}