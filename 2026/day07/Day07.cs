using aoc.utility;

namespace aoc._2026;

public class Day07 : IDay
{
    private Dictionary<string, (int x, int y)> knownCoordinates = [];
    public string Part1(string[] lines) => SolveFor(lines,"SHOVEL");

    public string Part2(string[] lines) => SolveFor(lines,"X");

    private string SolveFor(string[] lines,string target)
    {
        Queue<string> unknownLines = new(lines);
        Queue<string> tempQueue = [];
        int unknowns = unknownLines.Count;
        while (!knownCoordinates.ContainsKey(target))
        {

            var line = unknownLines.Dequeue();
            if (!TryParseCoordinates(line))
            {
                tempQueue.Enqueue(line);
            }
            // Check queue after full pass
            if (unknownLines.Count == 0)
            {
                Console.WriteLine($"Unknown lines remaining: {tempQueue.Count}");
                if (tempQueue.Count == unknowns)
                {
                    throw new Exception("No new coordinates could be resolved");
                }
                unknownLines = tempQueue;
                unknowns = unknownLines.Count;
                tempQueue = [];
            }
        }
        return $"{knownCoordinates[target].x},{knownCoordinates[target].y}";
    }

    private bool TryParseCoordinates(string line)
    {
        var parts = line.Split(' ');
        if (line.Contains("is at"))
        {
            var coordinates = parts[3].Split(',');
            knownCoordinates[parts[0]] = (int.Parse(coordinates[0]), int.Parse(coordinates[1]));
            return true;
        }
        else if (line.Contains("from"))
        {
            if (knownCoordinates.TryGetValue(parts[4], out (int x, int y) value))
            {
                var coordinates = parts[2].Split(',');
                var x = value.x + int.Parse(coordinates[0]);
                var y = value.y + int.Parse(coordinates[1]);
                knownCoordinates[parts[0]] = (x, y);
                return true;
            }
            else if (knownCoordinates.TryGetValue(parts[0], out (int x, int y) value1))
            {
                var coordinates = parts[2].Split(',');
                var x = value1.x + (-1 * int.Parse(coordinates[0]));
                var y = value1.y + (-1 * int.Parse(coordinates[1]));
                knownCoordinates[parts[4]] = (x, y);
                return true;
            }
            return false;
        }
        else if (line.Contains("between"))
        {
            var a = knownCoordinates.TryGetValue(parts[0], out (int x, int y) valueA);
            var b = knownCoordinates.TryGetValue(parts[3], out (int x, int y) valueB);
            var c = knownCoordinates.TryGetValue(parts[5], out (int x, int y) valueC);
            
            if (a && b)
            {
                var x = valueA.x + (valueA.x - valueB.x);
                var y = valueA.y + (valueA.y - valueB.y);
                knownCoordinates[parts[5]] = (x, y);
                return true;
            }
            else if(a && c)
            {
                var x = valueA.x - (valueC.x - valueA.x);
                var y = valueA.y - (valueC.y - valueA.y);
                knownCoordinates[parts[3]] = (x, y);
                return true;
            }
            else if(b && c)
            {
                var x = (valueB.x + valueC.x) / 2 + (valueB.x + valueC.x) % 2;
                var y = (valueB.y + valueC.y) / 2 + (valueB.y + valueC.y) % 2;
                knownCoordinates[parts[0]] = (x, y);
                return true;
            }
            return false;
        }
        else
        {
            throw new Exception($"Unable to parse coordinates from line: {line}");
        }
    }
}