using aoc.utility;

namespace aoc._2026.Tests;

public class Day01Tests
{
    private IDay _day = new Day01();

    [Theory]
    [InlineData("test.txt", "186276")]
    [InlineData("input.txt", "126865256")]
    public void Part1Test(string file, string expected) =>
        Assert.Equal(expected, _day.Part1(TestHelper.ReadInput(file, _day)));

    [Theory]
    [InlineData("test.txt", "193050")]
    [InlineData("input.txt", "22929900")]
    public void Part2Test(string file, string expected) =>
        Assert.Equal(expected, _day.Part2(TestHelper.ReadInput(file, _day)));
    
}
