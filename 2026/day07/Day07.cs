using aoc.utility;
using System.Numerics;

namespace aoc._2026;

public class Day07 : IDay
{
    private Dictionary<string, (int x, int y)> knownCoordinates = [];
    public string Part1(string[] lines) => Solve(lines,"SHOVEL");

    public string Part2(string[] lines) => GaussianSolve(lines,"X");

    // Gaussian elimination solver for 2D coordinates.
    // TODO: add to utility library
    public string GaussianSolve(string[] lines, string target)
    {
        static (BigInteger x, BigInteger y) ParsePair(string text)
        {
            var parts = text.Split(',');
            if (parts.Length != 2)
                throw new FormatException($"Invalid coordinates: {text}");

            return (BigInteger.Parse(parts[0]), BigInteger.Parse(parts[1]));
        }

        var equations = lines.Select(line =>
        {
            var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            return parts switch
            {
                [var name, "is", "at", var coordinates] =>
                    (terms: new[] { (name, 1) },
                    rhs: ParsePair(coordinates)),

                [var name, "is", var offset, "from", var origin] =>
                    (terms: new[] { (name, 1), (origin, -1) },
                    rhs: ParsePair(offset)),

                [var name, "is", "between", var a, "and", var b] =>
                    (terms: new[] { (name, 2), (a, -1), (b, -1) },
                    rhs: (x: BigInteger.Zero, y: BigInteger.Zero)),

                _ => throw new FormatException($"Invalid line: {line}")
            };
        }).ToArray();

        var names = equations
            .SelectMany(e => e.terms.Select(t => t.Item1))
            .Distinct()
            .ToList();

        // Move target to the last column to isolate it.
        if (!names.Remove(target))
            throw new InvalidOperationException($"No clue mentions {target}.");

        names.Add(target);

        var columns = names.Select((name, i) => (name, i))
            .ToDictionary(p => p.name, p => p.i);

        int n = names.Count;

        var matrix = equations.Select(e =>
        {
            var row = new BigInteger[n + 2];

            foreach (var (name, coefficient) in e.terms)
                row[columns[name]] += coefficient;

            row[n] = e.rhs.x;
            row[n + 1] = e.rhs.y;
            return row;
        }).ToArray();

        int nextRow = 0;
        int targetRow = -1;

        for (int col = 0; col < n && nextRow < matrix.Length; col++)
        {
            int selected = nextRow;
            while (selected < matrix.Length && matrix[selected][col].IsZero)
                selected++;

            if (selected == matrix.Length)
                continue;

            (matrix[nextRow], matrix[selected]) =
                (matrix[selected], matrix[nextRow]);

            var pivot = matrix[nextRow];

            for (int r = nextRow + 1; r < matrix.Length; r++)
            {
                var row = matrix[r];
                if (row[col].IsZero)
                    continue;

                // Cross-multiply instead of introducing fractions.
                var gcd = BigInteger.GreatestCommonDivisor(pivot[col], row[col]);
                var rowScale = pivot[col] / gcd;
                var pivotScale = row[col] / gcd;

                BigInteger common = 0;
                for (int j = col; j < n + 2; j++)
                {
                    row[j] = rowScale * row[j] - pivotScale * pivot[j];
                    common = BigInteger.GreatestCommonDivisor(common, row[j]);
                }

                // Keep intermediate integers small without losing precision.
                if (common > 1)
                {
                    for (int j = col; j < n + 2; j++)
                        row[j] /= common;
                }
            }

            if (col == n - 1)
                targetRow = nextRow;

            nextRow++;
        }

        for (int r = nextRow; r < matrix.Length; r++)
        {
            if (!matrix[r][n].IsZero || !matrix[r][n + 1].IsZero)
                throw new InvalidOperationException("The clues are inconsistent.");
        }

        if (targetRow < 0)
            throw new InvalidOperationException(
                $"The clues do not uniquely determine {target}.");

        var result = matrix[targetRow];
        var divisor = result[n - 1];

        if (result[n] % divisor != 0 || result[n + 1] % divisor != 0)
            throw new InvalidOperationException(
                $"{target} does not have integer coordinates.");

        return $"{result[n] / divisor},{result[n + 1] / divisor}";
    }

    private string Solve(string[] lines,string target)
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