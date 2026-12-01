namespace aoc.utility;

public static class TestHelper
{
    public static string[] ReadInput(string file, IDay day) =>
        File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, day.GetType().Name.ToLowerInvariant(), file));
}