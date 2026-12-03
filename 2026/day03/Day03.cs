using aoc.utility;

namespace aoc._2026;

public class Day03 : IDay
{
    public string Part1(string[] lines)
    {
        List<(int i,int j)> trees = [];
        char treeLegend = '#';
        // Find trees
        for (int i = 0; i < lines.Length; i++)
        {
            for (int j = 0; j < lines[i].Length; j++)
            {
                if (lines[i][j] == treeLegend)
                    trees.Add((i, j));
            }
        }
        List<List<(int i,int j)>> squares = [];
        foreach (var tree in trees)
        {
            foreach (var otherTree in trees)
            {
                // Find diagonal trees
                if (tree.i == otherTree.i || 
                    tree.j == otherTree.j || 
                    otherTree.i - tree.i != otherTree.j - tree.j
                )
                    continue;
                // Check if the other two corners of the square exist
                if (trees.Contains((tree.i, otherTree.j)) && 
                    trees.Contains((otherTree.i, tree.j)) &&
                    (!squares.Any(s => 
                        s.Contains((tree.i, tree.j)) && 
                        s.Contains((tree.i, otherTree.j)) && 
                        s.Contains((otherTree.i, tree.j)) && 
                        s.Contains((otherTree.i, otherTree.j)))
                    )
                )
                {
                    squares.Add(new List<(int i,int j)> { (tree.i, tree.j), (tree.i, otherTree.j), (otherTree.i, tree.j), (otherTree.i, otherTree.j) });
                    //Console.WriteLine($"Found new square with corners: ({tree.i},{tree.j}), ({tree.i},{otherTree.j}), ({otherTree.i},{tree.j}), ({otherTree.i},{otherTree.j})");
                }
                    
            }
        }
        return squares.Count.ToString();
    }

    public string Part2(string[] lines)
    {
        List<(int i,int j)> trees = [];
        char treeLegend = '#';
        // Find trees
        for (int i = 0; i < lines.Length; i++)
        {
            for (int j = 0; j < lines[i].Length; j++)
            {
                if (lines[i][j] == treeLegend)
                    trees.Add((i, j));
            }
        }
        List<List<(int i,int j)>> squares = [];
        for (int i = 0; i < trees.Count - 3; i++)
        {
            for (int j = i + 1; j < trees.Count; j++)
            {
                var t = trees[i];
                var t2 = trees[j];

                //if tree and other tree are points of square 
                // there has to be t3 and t4 to form a square with t and t2
                int dI = t2.i - t.i;
                int dJ = t2.j - t.j;
                // t3 and t4 would be (t.i + dJ, t.j - dI) and (t2.i + dJ, t2.j - dI) for a square
                var t3 = (t.i + dJ, t.j - dI);
                var t4 = (t2.i + dJ, t2.j - dI);
                if (trees.Contains(t3) && trees.Contains(t4) &&
                    !squares.Any(s => s.Contains(t) && s.Contains(t2) && s.Contains(t3) && s.Contains(t4)))
                {
                    squares.Add(new List<(int i,int j)> { t, t2, t3, t4 });
                }
            }
        }
        return squares.Count.ToString();
    }

}