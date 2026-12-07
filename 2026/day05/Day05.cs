using System.Reflection;
using aoc.utility;

namespace aoc._2026;

public class Day05 : IDay
{
    public string Part1(string[] lines)
    {
        var buttons = lines[0].Split(' ');


        
        return buttons.Length.ToString();
    }
    public string Part2(string[] lines) => "2";

    public static string Action(string value, string button)
    {
        return button switch
        {
            "[9]" => value == "0" ? "9" : value + "9",
            "[*9]" => (int.Parse(value) * 9).ToString(),
            "[/2]" => (int.Parse(value) / 2).ToString(),
            "[1->9]" => value.Replace('1','9'),
            "[oct]" => Octals.DecToOct(value),
            "[bksp]" => value.Length == 1 ? "0" : value[0..^1],
            _ => throw new NotImplementedException(button),
        };
    }
    
}