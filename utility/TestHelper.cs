namespace aoc.utility;

public static class TestHelper
{
    /// <summary>
    /// Reads the input file for the specified day and returns its contents as an array of strings.
    /// </summary>
    /// <param name="file">The name of the input file.</param>
    /// <param name="day">The day instance for which to read the input.</param>
    /// <returns>An array of strings containing the lines of the input file.</returns>
    public static string[] ReadInput(string file, IDay day) =>
        File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, day.GetType().Name.ToLowerInvariant(), file));
}