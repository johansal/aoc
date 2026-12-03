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
                if (tree.i == otherTree.i || 
                    tree.j == otherTree.j || 
                    otherTree.i - tree.i != otherTree.j - tree.j
                )
                    continue;

                if(
                    trees.Contains((tree.i, otherTree.j)) && 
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

    public string Part2(string[] lines) => "2";

}