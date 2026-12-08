using aoc.utility;

namespace aoc._2026;

public class Day06 : IDay
{
    public string Part1(string[] lines) => GetMiddleNode(ParseGrid(lines)).ToString();

    public string Part2(string[] lines)
    {
        int searchId = 2026;
        Dictionary<int, (int x, int y)> knownCoordinates = [];
        knownCoordinates[1] = (47, 30);
        knownCoordinates[2] = (29, 59);
        knownCoordinates[3] = (56, 35);

        // Find corners
        var grid = ParseGrid(lines);
        var corners = grid.Where(kv => kv.Value.Count == 2).Select(kv => kv.Key).ToList();

        // Find 2 corners on same axis
        var corner1 = corners[0]; //(u,v) 0,0
        var corner2 = corners[1]; //default (u,v) side,0
        var side = int.MaxValue;
        for (int i = 1; i < corners.Count; i++)
        {
            var distance = GetMinDistance(grid, corner1, corners[i]);
            if (distance < side)
            {
                side = distance;
                corner2 = corners[i];
            }
        }
        // Find (u,v) for known coordinates, add corners on one side to make sure the known points are not collinear
        Dictionary<int, (int u, int v)> uvCoordinates = [];
        uvCoordinates[corner1] = (0,0);
        uvCoordinates[corner2] = (side, 0);
        // using corners as reference points for the local uv coordinate system
        foreach (var kvp in knownCoordinates)
        {
            var id = kvp.Key;
            var dA = GetMinDistance(grid, corner1, id);
            var dB = GetMinDistance(grid, corner2, id);
            // dA = u + v; dB = (L-u) + v
            var u = (dA - dB + side) / 2;
            var v = dA - u;
            uvCoordinates[id] = (u,v);
        }
        // mapper to convert local uv coordinates to global xy coordinates
        var mapper = FindMapping(uvCoordinates, knownCoordinates);
        // Triangulate the coordinates of the searchId in local uv space and map to global xy space
        var (x, y) = mapper(TriangulateCoordinates(lines, searchId, uvCoordinates));
        return $"{x},{y}";
    }

    private Func<(int u, int v), (int x, int y)> FindMapping(Dictionary<int, (int u, int v)> localCoordinates, Dictionary<int, (int x, int y)> globalCoordinates)
    {
        var (u, v) = localCoordinates[1];
        var (x, y) = globalCoordinates[1];

        // Try all possible orientations (swap axes, flip signs) to find a mapping that matches all known coordinates
        foreach (bool swap in new[] { false, true })
        foreach (int xSign in new[] { 1, -1 })
        foreach (int ySign in new[] { 1, -1 })
        {
            (int x, int y) Map((int u, int v) point)
            {
                int du = point.u - u;
                int dv = point.v - v;
                var (dx, dy) = swap ? (dv, du) : (du, dv);
                return (x + xSign * dx, y + ySign * dy);
            }
            // Select the map that correctly maps all known local coordinates to their corresponding global coordinates
            if (globalCoordinates.All(kv => Map(localCoordinates[kv.Key]) == kv.Value))
                return Map;
        }

        throw new InvalidOperationException("No orientation matches the known coordinates.");
    }
    public (int x, int y) TriangulateCoordinates(string[] lines, int searchId, Dictionary<int, (int x, int y)> knownCoordinates)
    {
        var grid = ParseGrid(lines);
        
        Dictionary<int, int> distances = [];
        foreach (var kvp in knownCoordinates)
        {
            distances[kvp.Key] = GetMinDistance(grid, searchId, kvp.Key);
        }

        List<(int x, int y)> possibleCoordinates = [];
        foreach (var kvp in distances)
        {
            var startCoord = knownCoordinates[kvp.Key];
            var distance = kvp.Value;
            if(kvp.Key == distances.Keys.First())
                possibleCoordinates = GetPossibleCoordinates(startCoord, distance);
            else
            {
                possibleCoordinates = possibleCoordinates.Intersect(GetPossibleCoordinates(startCoord, distance)).ToList();
            }
        }

        if(possibleCoordinates.Count != 1)
            throw new InvalidOperationException("Expected exactly one possible coordinate.");
        return possibleCoordinates[0];
    }

    private static Dictionary<int, List<int>> ParseGrid(string[] lines)
    {
        var grid = new Dictionary<int, List<int>>();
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
        return grid;
    }
    private static int GetMinDistance(Dictionary<int, List<int>> grid, int start, int end)
    {
        // Distance to each node from start
        Dictionary<int, int> distance = [];
        Queue<int> queue = [];
        distance[start] = 0;
        queue.Enqueue(start);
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
        return distance[end];
    }
    private List<(int x, int y)>  GetPossibleCoordinates((int x, int y) startCoord, int distance)
    {
        List<(int x, int y)> possibleCoordinates = [];
        for(int dx = -distance; dx <= distance; dx++)
        {
            int dy = distance - Math.Abs(dx);
            possibleCoordinates.Add((startCoord.x + dx, startCoord.y + dy));
            if(dy != 0)
                possibleCoordinates.Add((startCoord.x + dx, startCoord.y - dy));
        }
        return possibleCoordinates;
    }
    private static int GetMiddleNode(Dictionary<int, List<int>> grid)
    {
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
        return distance.MaxBy(kvp => kvp.Value).Key;
    }
}