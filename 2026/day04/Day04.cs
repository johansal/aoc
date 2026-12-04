using aoc.utility;

namespace aoc._2026;

public class Day04 : IDay
{
    private string colors = "roygbv";
    public string Part1(string[] lines)
    {
        var count = 0;
        foreach (var line in lines)
        {
            int minSeqLen = int.MaxValue;
            // Any ? could be any color, expand to all combinations
            foreach (var combo in Expand(line, colors))
            {
                var tmpMin = FindMinRepeatingSequence("", 0, combo);
                if (tmpMin < minSeqLen)
                    minSeqLen = tmpMin;
            }                
            //Console.WriteLine($"Min repeating sequence length for line '{line}': {minSeqLen}");
            count += minSeqLen;
        }
        return count.ToString();
    }
    public string Part2(string[] lines) => "2";

    private static int FindMinRepeatingSequence(string subline, int n, string line)
    {
        if (!string.IsNullOrEmpty(subline)){
            var testSquence = subline.Repeat(line.Length);
            if (testSquence == line)
            {          
                return subline.Length;
            }
        }
        return FindMinRepeatingSequence(subline + line[n], n + 1, line);
    }

    static IEnumerable<string> Expand(string s, string options)
    {
        int i = s.IndexOf('?');
        if (i < 0) { yield return s; yield break; }

        foreach (char c in options)
            foreach (var r in Expand(s[..i] + c + s[(i + 1)..], options))
                yield return r;
    }
}