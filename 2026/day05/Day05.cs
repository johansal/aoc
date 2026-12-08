using aoc.utility;

namespace aoc._2026;

public class Day05 : IDay
{
    public string Part1(string[] lines) => Works(lines[0].Split(' '), 3);
    public string Part2(string[] lines) => Works2(lines[0].Split(' '), 4);

    private string Works2(string[] buttons, int maxValueLength)
    {
        HashSet<string> values = ["0"];
        HashSet<string> tmpValues = PressAllButtons("0", buttons, maxValueLength);
        HashSet<string> newValues = [];

        bool newValue = true;
        while (newValue)
        {
            newValue = false;
            newValues = [];
            foreach (var value in tmpValues)
            {
                if (values.Add(value))
                {
                    newValue = true;
                    newValues.Add(value);
                }
            }
            tmpValues = [];
            foreach (var value in newValues)
            {
                tmpValues.UnionWith(PressAllButtons(value, buttons, maxValueLength));
            }
        }

        return values.Sum(int.Parse).ToString();
    }

    private HashSet<string> PressAllButtons(string currentValue, string[] buttons, int maxValueLength)
    {
        HashSet<string> newValues = [];
        foreach (var button in buttons)
        {
            var nextValue = Action(currentValue, button);
            if (nextValue.Length <= maxValueLength && newValues.Add(nextValue))
            {
                // Do nothing, just add to newValues
            }
        }
        return newValues;
    }

    private string Works(string[] buttons, int maxComboLength)
    {
        Dictionary<string, string> combos = [];
        HashSet<int> values = [0];
        combos[""] = "0";

        combos = PressButton(buttons, combos, maxComboLength);
        bool newValue = true;
        while(newValue)
        {
            newValue = false;
            foreach (var kvp in combos)
            {
                
                if (!values.Contains(int.Parse(kvp.Value)))
                {
                    newValue = true;
                    values.Add(int.Parse(kvp.Value));
                }
            }
            combos = PressButton(buttons, combos, maxComboLength);
        }
 
        return values.Sum().ToString();
    }
    private Dictionary<string, string> PressButton(string[] buttons, Dictionary<string, string> combos, int maxComboLength)
    {
        Dictionary<string, string> pressedButtons = [];
        foreach (var combo in combos)
        {
            for (int i = 0; i < buttons.Length; i++)
            {
                var nextKey = combo.Key + i.ToString();
                if(nextKey.Length <= maxComboLength)
                {
                    var nextValue = Action(combo.Value, buttons[i]);
                    pressedButtons[nextKey] = nextValue;
                }
            }
        }
        return pressedButtons;
    }

    public static string Action(string value, string button)
    {
        // Generic buttons: ["[A]", "[*A]", "[/A]", "[A->B]", "[oct]", "[bksp]"];
        var mask = Array.FindIndex(["*", "/", "->", "[oct]", "[bksp]"], button.Contains);
        return mask switch
        {
            0 => (int.Parse(value) * int.Parse(button[2].ToString())).ToString(),
            1 => (int.Parse(value) / int.Parse(button[2].ToString())).ToString(),
            2 => value.Replace(button[1],button[4]),
            3 => Octals.DecToOct(value),
            4 => value.Length == 1 ? "0" : value[0..^1],
            _ =>  value == "0" ? button[1].ToString() : value + button[1]
        };
    }
    
}