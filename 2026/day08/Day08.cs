using aoc.utility;
using System.Numerics;

namespace aoc._2026;

public class Day08 : IDay
{
    private int _cut = 0;
    public string Part1(string[] lines) => new Day08().Solve(lines, 0);

    public string Part2(string[] lines) => new Day08().Solve(lines, 100000000000000);

    private string Solve(string[] lines, long strength)
    {
        _cut = 0;
        var seed = lines[0].Split(" ")[^1];
        var start = int.Parse(lines[1].Split(" ")[^1]) + strength;
        var length = int.Parse(lines[2].Split(" ")[^1]);
        int N = 1;
        while (seed.Length + _cut < start + length)
        {
            seed = CutString(seed, N-1);
            seed = ExtendString(seed, N);
            N++;
        }

        return seed.Substring((int)(start - 1 - _cut), length);
    }

    private string ExtendString(string s, int step)
    {   
        return s + new string([.. s[..step].Reverse()]);
    }
    private string CutString(string s, int step)
    {
        s = s[(step - _cut)..];
        _cut = step;
        return s;
    }
}