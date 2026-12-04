using aoc.utility;

namespace aoc._2026;

public class Day04 : IDay
{
    public string Part1(string[] lines)
    {
        var count = 0;
        foreach (var line in lines)
        {
            for (int p = 1; p <= line.Length; p++)
            {
                if(Works(line, p))
                {
                    count += p;
                    break;
                }
            } 
        }
        return count.ToString();
    }
    public string Part2(string[] lines) => Part1([string.Join("", lines)]);

    // p = test sequence length
    private static bool Works(string line, int p)
    {
        // known stores the first non-'?' character for each position in the test sequence
        var known = new char[p];

        for (int i = 0; i < line.Length; i++)
        {
            char c = line[i];
            if (c == '?')
                continue;

            // group is the position within the test sequence i = r, r+p, r+2p, ...
            int group = i % p;
            // check if we already have a known character for this group and if it conflicts with the current character
            if (known[group] != '\0' && known[group] != c)
                return false;
            // if no conflict, update the known character for this group
            known[group] = c;
        }
        return true;
    }
}