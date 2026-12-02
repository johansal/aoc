using aoc.utility;
using System.Reflection;

if (args.Length is < 1 or > 2 ||
    !int.TryParse(args[0], out int day) ||
    day is < 1 or > 12)
{
    Console.Error.WriteLine("Usage: 2026 <day> [input-path]");
    return 1;
}

var type = Assembly.GetExecutingAssembly().GetType($"aoc._2026.Day{day:D2}");

if (type is null || !typeof(IDay).IsAssignableFrom(type))
{
    Console.Error.WriteLine($"Day {day} is not implemented.");
    return 1;
}

var puzzle = (IDay)Activator.CreateInstance(type)!;
var inputPath = args.Length == 2
    ? args[1]
    : Path.Combine(AppContext.BaseDirectory, $"day{day:D2}", "input.txt");

var lines = File.ReadAllLines(inputPath);
Console.WriteLine($"Part 1: {puzzle.Part1(lines)}");
Console.WriteLine($"Part 2: {puzzle.Part2(lines)}");
return 0;
