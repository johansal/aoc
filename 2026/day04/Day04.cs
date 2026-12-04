using aoc.utility;

namespace aoc._2026;

public class Day04 : IDay
{
    private readonly string _colors = "roygbv";
    public string Part1(string[] lines)
    {
        var count = 0;
        foreach (var line in lines)
        {
            List<string> candidates = [""];
            outerloop:
            for (int i = 0; i < line.Length; i++)
            {
                if(line[i] == '?')
                {
                    List<string> newCandidates = [];
                    foreach (var color in _colors)
                    {
                        foreach (var candidate in candidates)
                        {
                            newCandidates.Add(candidate + color);
                        }
                    }
                    candidates = newCandidates;
                }
                else
                {
                    for (int j = 0; j < candidates.Count; j++)
                    {
                        candidates[j] += line[i];
                    }
                }

                foreach (var candidate in candidates)
                {
                    if (TestRepeatingSequence(candidate, line))
                    {
                        //Console.WriteLine($"Found min seq: {candidate} for line: {line}");
                        count += candidate.Length;
                        break outerloop;
                    }
                }
            }
            
        }
        return count.ToString();
    }
    public string Part2(string[] lines)
    {
        return Part1([string.Join("", lines)]);
    }

    private bool TestRepeatingSequence(string candidate, string line)
    {
        candidate = candidate.Repeat(line.Length);
        for (int i = 0; i < line.Length; i++)
        {
            if (line[i] != '?' && candidate[i] != line[i])
                return false;
        }
        return true;
    }
}