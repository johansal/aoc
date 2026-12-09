using aoc.utility;

namespace aoc._2026;

public class Day07 : IDay
{
    private Dictionary<string, (int x, int y)> knownCoordinates = [];
    public string Part1(string[] lines)
    {
        Queue<string> unknownLines = new(lines);
        while (!knownCoordinates.ContainsKey("SHOVEL"))
        {
            var line = unknownLines.Dequeue();
            if (!TryParseCoordinates(line))
            {
                unknownLines.Enqueue(line);
            }
        }
        return $"{knownCoordinates["SHOVEL"].x},{knownCoordinates["SHOVEL"].y}";

    }

    public string Part2(string[] lines) => "2";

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
            else
            {
                return false;
            }
        }
        else if (line.Contains("between"))
        {
            if(knownCoordinates.TryGetValue(parts[3], out (int x, int y) value) && knownCoordinates.TryGetValue(parts[5], out (int x, int y) value1))
            {
                var x = (value.x + value1.x) / 2 + (value.x + value1.x) % 2;
                var y = (value.y + value1.y) / 2 + (value.y + value1.y) % 2;
                knownCoordinates[parts[0]] = (x, y);
                return true;
            }
            else
            {
                return false;
            }
        }
        else
        {
            throw new Exception($"Unable to parse coordinates from line: {line}");
        }
    }
}