using aoc.utility;

namespace aoc._2026;

public class Day03 : IDay
{
    public string Part1(string[] lines)
    {
        var trees = GridHelper.MapLegends('#', lines).ToHashSet();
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
    }

    public string Part2(string[] lines)
    {
        List<Point> trees = GridHelper.MapLegends('#', lines);
        var treePositions = trees.ToHashSet();
        List<List<Point>> squares = [];
        for (int i = 0; i < trees.Count - 3; i++)
        {
            for (int j = i + 1; j < trees.Count; j++)
            {
                var t = trees[i];
                var t2 = trees[j];

                //if t and t2 are points of square 
                // there has to be t3 and t4 to form a square with t and t2
                int dY = t2.Y - t.Y;
                int dX = t2.X - t.X;
                // t3 and t4 would be (t.Y + dX, t.X - dY) and (t2.Y + dX, t2.X - dY) for a square
                var t3 = new Point { Y = t.Y + dX, X = t.X - dY };
                var t4 = new Point { Y = t2.Y + dX, X = t2.X - dY };
                if (treePositions.Contains(t3) && treePositions.Contains(t4) &&
                    !squares.Any(s => s.Contains(t) && s.Contains(t2) && s.Contains(t3) && s.Contains(t4)))
                {
                    squares.Add([t, t2, t3, t4]);
                }
            }
        }
        return squares.Count.ToString();
    }

}