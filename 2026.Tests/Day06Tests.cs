using aoc.utility;

namespace aoc._2026.Tests;

public class Day06Tests
{
    private IDay _day = new Day06();

    [Theory]
    [InlineData("test.txt", "6")]
    public void Part1Test(string file, string expected) =>
        Assert.Equal(expected, _day.Part1(TestHelper.ReadInput(file, _day)));

    [Theory]
    [InlineData("test.txt", "2")]
    public void Part2Test(string file, string expected) =>
        Assert.Equal(expected, _day.Part2(TestHelper.ReadInput(file, _day)));
}
