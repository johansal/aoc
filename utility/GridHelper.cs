namespace aoc.utility;

public static class GridHelper
{
    /// <summary>
    /// Maps all occurrences of the specified legend character in the grid and returns their coordinates.
    /// </summary>
    /// <param name="legend">The character to search for in the grid.</param>
    /// <param name="grid">The grid represented as an array of strings.</param>
    /// <returns>A HashSet of points representing the coordinates (Y, X) where the legend character is found.</returns>
    public static HashSet<Point> MapLegends(char legend, string[] grid)
    {
        HashSet<Point> legends = [];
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
    
    /// <summary>
    /// Maps all sets of four points that form squares in the given set of points.
    /// </summary>
    /// <param name="points">The set of points to check for squares.</param>
    /// <param name="allowRotated">Indicates whether rotated squares should be considered.</param>
    /// <returns>A HashSet of HashSets, each containing four points that form a square.</returns>
    public static HashSet<HashSet<Point>> MapSquares(HashSet<Point> points, bool allowRotated)
    {
        HashSet<HashSet<Point>> squares = [];
        for (int i = 0; i < points.Count - 3; i++)
        {
            for (int j = i + 1; j < points.Count; j++)
            {
                var t = points.ElementAt(i);
                var t2 = points.ElementAt(j);

                if (!allowRotated && t.X != t2.X && t.Y != t2.Y)
                    continue;

                //if t and t2 are points of square 
                // there has to be t3 and t4 to form a square with t and t2
                int dY = t2.Y - t.Y;
                int dX = t2.X - t.X;

                // t3 and t4 would be (t.Y + dX, t.X - dY) and (t2.Y + dX, t2.X - dY) for a square
                var t3 = new Point { Y = t.Y + dX, X = t.X - dY };
                var t4 = new Point { Y = t2.Y + dX, X = t2.X - dY };
                if (points.Contains(t3) && points.Contains(t4) &&
                    !squares.Any(s => s.Contains(t) && s.Contains(t2) && s.Contains(t3) && s.Contains(t4)))
                {
                    squares.Add([t, t2, t3, t4]);
                }
            }
        }
        return squares;
    }
}
public readonly record struct Point(int Y, int X);