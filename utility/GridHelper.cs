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
    /// Maps all occurrences of the specified legend characters in the grid and returns their coordinates grouped by legend.
    /// </summary>
    /// <param name="legends">The array of legend characters to search for in the grid.</param>
    /// <param name="grid">The grid represented as an array of strings.</param>
    /// <returns>A dictionary mapping each legend character to a HashSet of points representing its coordinates (Y, X) in the grid.</returns>
    public static Dictionary<char, HashSet<Point>> MapLegends(char[] legends, string[] grid)
    {
        Dictionary<char,HashSet<Point>> ret = new Dictionary<char, HashSet<Point>>();
        foreach (var legend in legends)
            ret[legend] = [];

        for (int i = 0; i < grid.Length; i++)
        {
            for (int j = 0; j < grid[i].Length; j++)
            {
                if (ret.TryGetValue(grid[i][j], out HashSet<Point>? value))
                    value.Add(new Point { Y = i, X = j });
            }
        }
        return ret;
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
    /// <summary>
    /// Gets the neighbouring points of the specified point in the grid.
    /// </summary>
    /// <param name="p">The point for which to find neighbours.</param>
    /// <param name="grid">The grid represented as an array of strings.</param>
    /// <returns>A dictionary mapping direction indices (0: up, 1: right, 2: down, 3: left) to neighbouring points.</returns>
    public static Dictionary<int, ValuePoint> GetNeighbours(Point p, string[] grid)
    {
        Dictionary<int, ValuePoint> neighbours = [];
        int[] dY = [-1, 0, 1, 0];
        int[] dX = [0, 1, 0, -1];
        for (int i = 0; i < 4; i++)
        {
            int newY = p.Y + dY[i];
            int newX = p.X + dX[i];
            if (newY >= 0 && newY < grid.Length && newX >= 0 && newX < grid[newY].Length)
                neighbours[i] = new ValuePoint { Point = new Point { Y = newY, X = newX }, Value = grid[newY][newX] };
        }
        return neighbours;
    }
    public static string[] GetGrid(Dictionary<char, HashSet<Point>> maps)
    {
        int maxY = maps.Values.SelectMany(v => v).Max(p => p.Y);
        int maxX = maps.Values.SelectMany(v => v).Max(p => p.X);
        string[] grid = new string[maxY + 1];
        for (int i = 0; i <= maxY; i++)
        {
            char[] row = new char[maxX + 1];
            for (int j = 0; j <= maxX; j++)
                row[j] = '.';
            grid[i] = new string(row);
        }
        foreach (var kvp in maps)
        {
            char c = kvp.Key;
            foreach (var p in kvp.Value)
                grid[p.Y] = grid[p.Y].Remove(p.X, 1).Insert(p.X, c.ToString());
        }
        return grid;
    }
}
public readonly record struct Point(int Y, int X);
public readonly record struct ValuePoint(Point Point, char Value);