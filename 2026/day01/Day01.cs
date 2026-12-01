using aoc.utility;

namespace aoc._2026;

public class Day01 : IDay
{
    public string Part1(string[] lines) => Product( lines.GroupBy(line => line).OrderByDescending(g => g.Count()).Take(3));

    public string Part2(string[] lines) => Product( lines.GroupBy(line => line).OrderBy(g => g.Count()).Take(3));

    /// <summary>
    /// Calculates the product of the keys of the given groups, where each key is parsed as an integer.
    /// Example: if the groups contain keys "2", "3", and "4", the product will be 2 * 3 * 4 = 24.
    /// </summary>
    /// <param name="groups"></param>
    /// <returns></returns>
    private static string Product(IEnumerable<IGrouping<string, string>> groups)
    {
        var product = 1;
        foreach (var g in groups)
        {
            product *= int.Parse(g.Key);
        }
        return product.ToString();
    }
}