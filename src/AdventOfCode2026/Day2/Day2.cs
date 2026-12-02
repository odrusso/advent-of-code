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
        int accum = 0;

        char currentPosition = 'r';

        List<char> program = input.Single().ToList();

        while (program.Any())
        {
            var numOfThisPosition = program.Count(c => c == currentPosition);
            program = program.Where(c => c != currentPosition).ToList(); // Remove this from the list

            accum += numOfThisPosition * Waypoints.Length; // max moves for each of the same

            // We start from currentPosition. From the distinct remaining chars in program, we need to find out which is farthest.
            // We can go through each remainder (which won't include our own), and just itt through some val until we get reach it. Sure.

            int bestNextDistance = -1;
            char nextCharacter = '\0';
            foreach (char instruction in program.Distinct())
            {
                int distance = MathUtils.Mod(Waypoints.IndexOf(instruction) - Waypoints.IndexOf(currentPosition), Waypoints.Length);
                if (distance > bestNextDistance)
                {
                    bestNextDistance = distance;
                    nextCharacter = instruction;
                }
            }

            if (nextCharacter == '\0') continue;

            currentPosition = nextCharacter;
            accum += bestNextDistance; // We also need to remove 1 instance of this from the program
            program.RemoveAt(program.IndexOf(nextCharacter)); // maybe this'll do it
        }

        return accum;
    }
}