using AdventOfCode2026.Code;

namespace AdventOfCode2026.Tests;

public class Day4Tests
{
    [Fact]
    public void Day4_Solution1()
    {
        var day = new Day4("Day4Test");
        Assert.Equal("31", day.Solution1());
    }

    [Fact]
    public void Day4_Solution2()
    {
        var day = new Day4("Day4Test");
        Assert.Equal("16", day.Solution2());
    }
}