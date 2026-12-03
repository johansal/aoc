namespace aoc.utility;

public static class GridHelper
{
    /// <summary>
    /// Maps all occurrences of the specified legend character in the grid and returns their coordinates.
    /// </summary>
    /// <param name="legend">The character to search for in the grid.</param>
    /// <param name="grid">The grid represented as an array of strings.</param>
    /// <returns>A list of coordinates (i, j) where the legend character is found.</returns>
    public static List<Point> MapLegends(char legend, string[] grid)
    {
        List<Point> legends = [];
        for (int i = 0; i < grid.Length; i++)
        {
            for (int j = 0; j < grid[i].Length; j++)
            {
                if (grid[i][j] == legend)
                    legends.Add(new Point { Y = i, X = j });
            }
        }
        return legends;
    }
}
public readonly record struct Point(int Y, int X);