using aoc.utility;

namespace aoc._2026.Tests;

public class Day09Tests
{
    private IDay _day = new Day09();

    [Theory]
    [InlineData("test.txt", "290521")]
    public void Part1Test(string file, string expected) =>
        Assert.Equal(expected, _day.Part1(TestHelper.ReadInput(file, _day)));
}
