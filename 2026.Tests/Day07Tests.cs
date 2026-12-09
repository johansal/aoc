using aoc.utility;

namespace aoc._2026.Tests;

public class Day07Tests
{
    private IDay _day = new Day07();

    [Theory]
    [InlineData("test.txt", "10185,13797")]
    public void Part1Test(string file, string expected) =>
        Assert.Equal(expected, _day.Part1(TestHelper.ReadInput(file, _day)));

    [Theory]
    [InlineData("test.txt", "2")]
    public void Part2Test(string file, string expected) =>
        Assert.Equal(expected, _day.Part2(TestHelper.ReadInput(file, _day)));
}
