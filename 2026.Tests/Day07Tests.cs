using aoc.utility;

namespace aoc._2026.Tests;

public class Day07Tests
{
    private IDay _day = new Day07();

    [Theory]
    [InlineData("test.txt", "10185,13797")]
    public void Part1Test(string file, string expected) =>
        Assert.Equal(expected, _day.Part1(TestHelper.ReadInput(file, _day)));

    [Fact]
    public void TestGaussianElimination()
    {
        string[] lines =
        [
            "M is at 10,20",
            "M is between A and B",
            "C is +2,+4 from A",
            "D is +2,+4 from B",
            "X is between C and D"
        ];

        var day = new Day07();

        Assert.Equal("12,24", day.GaussianSolve(lines, "X"));
        Assert.Throws<InvalidOperationException>(() => day.GaussianSolve(lines, "A"));
    }
}
