using aoc.utility;

namespace aoc._2026;

public class Day03 : IDay
{
    public string Part1(string[] lines)
    {
        var trees = GridHelper.MapLegends('#', lines);
        List<List<Point>> squares = [];
        foreach (var tree in trees)
        {
            foreach (var otherTree in trees)
            {
                // Find diagonal trees
                if (tree.Y == otherTree.Y || 
                    tree.X == otherTree.X || 
                    otherTree.Y - tree.Y != otherTree.X - tree.X
                )
                    continue;
                // Check if the other two corners of the square exist
                if (trees.Contains(new Point { Y = tree.Y, X = otherTree.X }) && 
                    trees.Contains(new Point { Y = otherTree.Y, X = tree.X }) &&
                    (!squares.Any(s => 
                        s.Contains(new Point { Y = tree.Y, X = tree.X }) && 
                        s.Contains(new Point { Y = tree.Y, X = otherTree.X }) && 
                        s.Contains(new Point { Y = otherTree.Y, X = tree.X }) && 
                        s.Contains(new Point { Y = otherTree.Y, X = otherTree.X }))
                    )
                )
                {
                    squares.Add([new Point { Y = tree.Y, X = tree.X }, new Point { Y = tree.Y, X = otherTree.X }, new Point { Y = otherTree.Y, X = tree.X }, new Point { Y = otherTree.Y, X = otherTree.X }]);
                }
                    
            }
        }
        return squares.Count.ToString();

        //works with helper but is slower
        //return GridHelper.MapSquares(GridHelper.MapLegends('#', lines), false).Count.ToString();
    }

    public string Part2(string[] lines)
    {
        return GridHelper.MapSquares(GridHelper.MapLegends('#', lines), true).Count.ToString();
    }

}