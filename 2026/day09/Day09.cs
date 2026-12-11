using aoc.utility;

namespace aoc._2026;

public class Day09 : IDay
{
    private readonly char[] _legends = ['|', '-', 'F', '7', 'L', 'J', '.', '#'];
    private readonly int[] _printTimes = [2,3,5,7,11,13];
    public string Part1(string[] lines)
    {
        int totalPrintTime = 0;


        var maps = GridHelper.MapLegends(_legends, lines);
        int damagedCount = int.MaxValue;
        while (maps['.'].Count < damagedCount)
        {
            damagedCount = maps['.'].Count;

            //Check neighbours of damaged traces and deduce 
            HashSet<Point> newDamagedTraces = [];
            foreach (var damagedPoint in maps['.'])
            {
                var neighbours = GridHelper.GetNeighbours(damagedPoint, lines);

                // Corners
                if (neighbours.Count == 2)
                {
                    if(neighbours.ContainsKey(1) && neighbours.ContainsKey(2))
                    {
                        maps['F'].Add(damagedPoint);
                        totalPrintTime += GetPrintTime('F', damagedPoint);
                    }
                    else if(neighbours.ContainsKey(2) && neighbours.ContainsKey(3))
                    {
                        maps['7'].Add(damagedPoint);
                        totalPrintTime += GetPrintTime('7', damagedPoint);
                    }
                    else if(neighbours.ContainsKey(3) && neighbours.ContainsKey(0))
                    {
                        maps['J'].Add(damagedPoint);
                        totalPrintTime += GetPrintTime('J', damagedPoint);
                    }
                    else if(neighbours.ContainsKey(0) && neighbours.ContainsKey(1))
                    {
                        maps['L'].Add(damagedPoint);
                        totalPrintTime += GetPrintTime('L', damagedPoint);
                    }
                    else
                        throw new InvalidOperationException("Unexpected corner configuration.");
                }
                // Edges next to obstacles
                else if (neighbours.Count - neighbours.Values.Count(v => v.Value == '#') == 2)
                {
                    var valids = neighbours.Where(n => n.Value.Value != '#').Select(n => n.Key).ToList();
                    if (valids.Contains(0) && valids.Contains(2))
                    {
                        maps['|'].Add(damagedPoint);
                        totalPrintTime += GetPrintTime('|', damagedPoint);
                    }
                    else if (valids.Contains(1) && valids.Contains(3))
                    {
                        maps['-'].Add(damagedPoint);
                        totalPrintTime += GetPrintTime('-', damagedPoint);
                    }
                    else if (valids.Contains(0) && valids.Contains(1))
                    {
                        maps['L'].Add(damagedPoint);
                        totalPrintTime += GetPrintTime('L', damagedPoint);
                    }
                    else if (valids.Contains(0) && valids.Contains(3))
                    {
                        maps['J'].Add(damagedPoint);
                        totalPrintTime += GetPrintTime('J', damagedPoint);
                    }
                    else if (valids.Contains(2) && valids.Contains(1))
                    {
                        maps['F'].Add(damagedPoint);
                        totalPrintTime += GetPrintTime('F', damagedPoint);
                    }
                    else if (valids.Contains(3) && valids.Contains(2))
                    {
                        maps['7'].Add(damagedPoint);
                        totalPrintTime += GetPrintTime('7', damagedPoint);
                    }
                    else
                        throw new InvalidOperationException("Unexpected edge configuration.");
                }
                // Other cases
                else
                {
                    // |
                    if (neighbours.TryGetValue(0, out var top) && top.Value is '|' or '7' or 'F' &&
                    neighbours.TryGetValue(2, out var bottom) && bottom.Value is '|' or 'L' or 'J')
                    {
                        maps['|'].Add(damagedPoint);
                        totalPrintTime += GetPrintTime('|', damagedPoint);
                    }
                    // - 
                    else if (neighbours.TryGetValue(1, out var right) && right.Value is '-' or '7' or 'J' &&
                             neighbours.TryGetValue(3, out var left) && left.Value is '-' or 'F' or 'L')
                    {
                        maps['-'].Add(damagedPoint);
                        totalPrintTime += GetPrintTime('-', damagedPoint);
                    }
                    // F
                    else if (neighbours.TryGetValue(1, out var topF) && topF.Value is '-' or '7' or 'J' &&
                             neighbours.TryGetValue(2, out var leftF) && leftF.Value is '|' or 'L' or 'J')
                    {
                        maps['F'].Add(damagedPoint);
                        totalPrintTime += GetPrintTime('F', damagedPoint);
                    }
                    // 7
                    else if (neighbours.TryGetValue(3, out var top7) && top7.Value is '-' or 'L' or 'F' &&
                             neighbours.TryGetValue(2, out var right7) && right7.Value is '|' or 'L' or 'J')
                    {
                        maps['7'].Add(damagedPoint);
                        totalPrintTime += GetPrintTime('7', damagedPoint);
                    }
                    // J
                    else if (neighbours.TryGetValue(0, out var topJ) && topJ.Value is 'F' or '|' or '7' &&
                             neighbours.TryGetValue(3, out var leftJ) && leftJ.Value is '-' or 'F' or 'L')
                    {
                        maps['J'].Add(damagedPoint);
                        totalPrintTime += GetPrintTime('J', damagedPoint);
                    }
                    // L
                    else if (neighbours.TryGetValue(0, out var topL) && topL.Value is '7' or '|' or 'F' &&
                             neighbours.TryGetValue(1, out var rightL) && rightL.Value is '7' or '-' or 'J')
                    {
                        maps['L'].Add(damagedPoint);
                        totalPrintTime += GetPrintTime('L', damagedPoint);
                    }
                    // All cases where the neigbours dont alogn and leave exactly 2 nodes to enter and leave 
                    else if (TODO)
                    else
                    {
                        newDamagedTraces.Add(damagedPoint);
                    }
                }
            }
            maps['.'] = newDamagedTraces;
        }
        var grid = GridHelper.GetGrid(maps);
        foreach (var row in grid)
            Console.WriteLine(row);
        return totalPrintTime.ToString();
    }

    public string Part2(string[] lines) => "2";

    private int GetPrintTime(char c, Point p)
    {
        return _printTimes[Array.IndexOf(_legends, c)] * (1+ p.X + (p.Y * 1000));
    }
    
}