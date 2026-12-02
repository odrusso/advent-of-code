using AdventUtils;

namespace AdventOfCode2026.Day1;

public class Day1 : AbstractDay
{
    public override object ProcessPartOne(string[] input)
    {
        long[] numbers = [.. input.Select(long.Parse)];

        return numbers
            .Distinct()
            .ToDictionary(x => x, x => numbers.Count(v => v == x))
            .OrderByDescending(x => x.Value)
            .Take(3)
            .Aggregate(1L, (acc, n) => acc * n.Key);
    }

    public override object ProcessPartTwo(string[] input)
    {
        long[] numbers = [.. input.Select(long.Parse)];

        return numbers
            .Distinct()
            .ToDictionary(x => x, x => numbers.Count(v => v == x))
            .OrderBy(x => x.Value)
            .Take(3)
            .Aggregate(1L, (acc, n) => acc * n.Key);
    }
}