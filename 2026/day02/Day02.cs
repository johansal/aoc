using aoc.utility;

namespace aoc._2026;

public class Day02 : IDay
{
    private string waypoints = "roygbv";
    public string Part1(string[] lines) => TravelDistance(lines[0]).ToString();

    public string Part2(string[] lines) => ReArrangedTravelDistance(lines[0]).ToString();

    private int ReArrangedTravelDistance(string program)
    {
        int stepCounter = 0;
        int waypointIndex = 0;
        int skips = 0;
        for (int i = 0; i < waypoints.Length; i++)
        {
            int counts = program.Count(c => c == waypoints[waypointIndex]);
            stepCounter += counts * waypoints.Length;

            // account for moving to next color and skipped waypoints between current and next
            if(counts == 0)
                skips++;
            else if(i != 0)
            {
                stepCounter -= (1+skips);
                skips = 0;
            }
            
            // Next waypoint in the sequence
            waypointIndex--;
            if (waypointIndex < 0)
                waypointIndex = waypoints.Length - 1;
        }
        return stepCounter;
    }

    private int TravelDistance(string program)
    {
        int stepCounter = 0;
        int curentWaypointIndex = 0;
        int currentProgramPosition = 0;
        while (currentProgramPosition < program.Length)
        {
            var nextWaypointColor = program[currentProgramPosition];
            int nextWaypointIndex = waypoints.IndexOf(nextWaypointColor);
            if(nextWaypointIndex > curentWaypointIndex)
                stepCounter += nextWaypointIndex - curentWaypointIndex;
            else if(nextWaypointIndex < curentWaypointIndex)
                stepCounter += waypoints.Length - (curentWaypointIndex - nextWaypointIndex);
            else 
                stepCounter += waypoints.Length;
            curentWaypointIndex = nextWaypointIndex;
            currentProgramPosition++;
        }
        return stepCounter;
    }

}

// xxxxxx
// 1---1-