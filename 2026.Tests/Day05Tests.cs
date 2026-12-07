using aoc.utility;

namespace aoc._2026.Tests;

public class Day05Tests
{
    private IDay _day = new Day05();

    [Theory]
    [InlineData("[9]", "0", "9")]
    [InlineData("[9]", "8", "89")]
    [InlineData("[*9]", "0", "0")]
    [InlineData("[*9]", "1", "9")]
    [InlineData("[/2]", "0", "0")]
    [InlineData("[/2]", "13", "6")]
    [InlineData("[1->9]", "0", "0")]
    [InlineData("[1->9]", "101", "909")]
    [InlineData("[oct]", "123", "173")]
    [InlineData("[oct]", "173", "255")]
    [InlineData("[oct]", "0", "0")]
    [InlineData("[bksp]", "0", "0")]
    [InlineData("[bksp]", "10", "1")]
    public void ButtonActionTest(string button, string current, string expected) =>
        Assert.Equal(expected, Day05.Action(current, button));

    [Theory]
    [InlineData("[9] [*9] [/2] [1->9] [oct] [bksp]", "4268")]
    public void Part1Test(string input, string expected) =>
        Assert.Equal(expected, _day.Part1([input]));

    [Theory]
    [InlineData("[9] [*9] [/2] [1->9] [oct] [bksp]", "35332647")]
    public void Part2Test(string input, string expected) =>
        Assert.Equal(expected, _day.Part2([input]));

    [Theory]
    [InlineData(0, "000", false)]
    [InlineData(0, "001", true)]
    [InlineData(0, "000111", false)]
    public void Test(int i, string key, bool expected)
    {
        var nextKey = key + i.ToString();
        Assert.Equal(expected, (nextKey.Length - nextKey.Replace(i.ToString(), "").Length) <= 3);
    }
}
