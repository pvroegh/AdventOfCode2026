using AdventOfCode2026.Code;

namespace AdventOfCode2026.Tests;

public class Day7Tests
{
    [Fact]
    public void Day7_Solution1()
    {
        var day = new Day7("Day7Test");
        Assert.Equal("10185,13797", day.Solution1());
    }

    [Fact]
    public void Day7_Solution2()
    {
        var day = new Day7("Day7Test2");
        Assert.Equal("1,1", day.Solution2());
    }
}