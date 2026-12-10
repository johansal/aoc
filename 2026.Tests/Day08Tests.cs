using aoc.utility;

namespace aoc._2026.Tests;

public class Day08Tests
{
    private IDay _day = new Day08();

    [Theory]
    [InlineData("test.txt", "dceacbed")]
    public void Part1Test(string file, string expected) =>
        Assert.Equal(expected, _day.Part1(TestHelper.ReadInput(file, _day)));
/*
    [Theory]
    [InlineData("test.txt", "edebcaac")]
    public void Part2Test(string file, string expected) =>
        Assert.Equal(expected, _day.Part2(TestHelper.ReadInput(file, _day)));

*/ 
}
