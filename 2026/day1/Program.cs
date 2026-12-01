internal class Program
{
    private static void Main(string[] args)
    {
        string input = string.Empty;
        if(args.Length > 0)
        {
            input = args[0];
        }
        else
        {
            input = "input.txt";
        }

        var lines = System.IO.File.ReadAllLines(input);
        var counts = new Dictionary<string, int>();
        foreach (var line in lines)
        {
            if (counts.ContainsKey(line))
            {
                counts[line]++;
            }
            else
            {
                counts[line] = 1;
            }
        }
        var topThree = counts.OrderByDescending(kvp => kvp.Value).Take(3);
        var part1 = 1;
        foreach (var kvp in topThree)
        {
            part1 *= int.Parse(kvp.Key);
        }
        Console.WriteLine(part1);

        var bottomThree = counts.OrderBy(kvp => kvp.Value).Take(3);
        var part2 = 1;
        foreach (var kvp in bottomThree)
        {
            part2 *= int.Parse(kvp.Key);
        }
        Console.WriteLine(part2);
    }
}