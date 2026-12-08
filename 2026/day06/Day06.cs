using aoc.utility;

namespace aoc._2026;

public class Day06 : IDay
{
    public string Part1(string[] lines)
    {
        // Parse grid
        Dictionary<int, List<int>> grid = [];
        foreach (var line in lines)
        {
            var parts = line.Split('-');
            int start = int.Parse(parts[0]);
            List<int> ends = parts[1].Split(',').Select(int.Parse).ToList();
            if(!grid.ContainsKey(start))
                grid[start] = [];
            grid[start].AddRange(ends);
            foreach (var end in ends)
            {
                if(!grid.ContainsKey(end))
                    grid[end] = [];
                grid[end].Add(start);
            }
        }
        // Find corners
        var corners = grid.Where(kv => kv.Value.Count == 2).Select(kv => kv.Key).ToList();
        
        // Distance to each node from corners
        Dictionary<int, int> distance = [];
        Queue<int> queue = [];
        foreach (var corner in corners)
        {
            distance[corner] = 0;
            queue.Enqueue(corner);
        }
        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            foreach (var neighbor in grid[current])
            {
                if (!distance.ContainsKey(neighbor))
                {
                    distance[neighbor] = distance[current] + 1;
                    queue.Enqueue(neighbor);
                }
            }
        }
        // Return the node with the maximum distance from any corner (middle of the grid)
        return distance.MaxBy(kvp => kvp.Value).Key.ToString();

    }
    public string Part2(string[] lines) => "2";

    
}