using aoc.utility;

namespace aoc._2026.Tests;

public class Day02Tests
{
    private IDay _day = new Day02();

    [Theory]
    [InlineData("test.txt", "16")]
    [InlineData("input.txt", "3960")]
    public void Part1Test(string file, string expected) =>
        Assert.Equal(expected, _day.Part1(TestHelper.ReadInput(file, _day)));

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
    
}
