using aoc.utility;

namespace aoc._2026.Tests;

public class Day04Tests
{
    private IDay _day = new Day04();

    [Theory]
    [InlineData("test.txt", "16")]
    [InlineData("input.txt", "8157")]
    public void Part1Test(string file, string expected) =>
        Assert.Equal(expected, _day.Part1(TestHelper.ReadInput(file, _day)));

    [Theory]
    [InlineData("test.txt", "2")]
    //[InlineData("input.txt", "22929900")]
    public void Part2Test(string file, string expected) =>
        Assert.Equal(expected, _day.Part2(TestHelper.ReadInput(file, _day)));
    
}
