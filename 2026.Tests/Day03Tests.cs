using aoc.utility;

namespace aoc._2026.Tests;

public class Day03Tests
{
    private IDay _day = new Day03();

    [Theory]
    [InlineData("test3.txt", "1")]
    [InlineData("test4.txt", "2")]
    [InlineData("test5.txt", "2")]
    [InlineData("test2.txt", "5")]
    [InlineData("test.txt", "30")]
    [InlineData("input.txt", "325")]
    public void Part1Test(string file, string expected) =>
        Assert.Equal(expected, _day.Part1(TestHelper.ReadInput(file, _day)));
/*
    [Theory]
    [InlineData("rybryb", "32")]
    [InlineData("vrvbvg", "33")]
    [InlineData("groovyyoyo", "55")]
    [InlineData("roygbvroygbvroygbv", "103")]
    public void Part2TestExampledata(string program, string expected) =>
        Assert.Equal(expected, _day.Part2([program]));

    [Theory]
    [InlineData("input.txt", "6445")]
    public void Part2InputTest(string file, string expected) =>
        Assert.Equal(expected, _day.Part2(TestHelper.ReadInput(file, _day)));
*/
}
