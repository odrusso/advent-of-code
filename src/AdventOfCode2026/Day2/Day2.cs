using AdventUtils;

namespace AdventOfCode2026.Day2;

public class Day2 : AbstractDay
{
    private const string Waypoints = "roygbv";

    public override object ProcessPartOne(string[] input)
    {
        string program = input.Single();

        int waypointPosition = 0;

        foreach (char instruction in program)
        {
            // Increment the position by 1 always, we never want to stand still.
            waypointPosition++;

            char waypointPositionLocation = Waypoints[waypointPosition % Waypoints.Length];

            while (waypointPositionLocation != instruction)
            {
                waypointPosition++;
                waypointPositionLocation = Waypoints[waypointPosition % Waypoints.Length];
            }
        }

        return waypointPosition;
    }

    public override object ProcessPartTwo(string[] input)
    {
        // int accum = 0;
        // int valueOfThisWaypoint = 6;
        //
        // foreach (var waypoint in Waypoints)
        // {
        //     int countOfThisWaypoint = input.Single().Count(x => x == waypoint);
        //     accum += countOfThisWaypoint * valueOfThisWaypoint;
        //     valueOfThisWaypoint--;
        // }
        //
        // return accum;

        string baseProgram = input.Single();

        // Resort baseProgram to be in the same order as Waypoints
        char[] program = baseProgram.OrderBy(c => Waypoints.IndexOf(c)).ToArray();

        int waypointPosition = 0;

        foreach (char instruction in program)
        {
            // Increment the position by 1 always, we never want to stand still.
            waypointPosition++;

            char waypointPositionLocation = Waypoints[waypointPosition % Waypoints.Length];

            while (waypointPositionLocation != instruction)
            {
                waypointPosition++;
                waypointPositionLocation = Waypoints[waypointPosition % Waypoints.Length];
            }
        }

        return waypointPosition;
    }
}