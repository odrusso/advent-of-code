using AdventUtils;

namespace AdventOfCode2026.Day6;

public class Day6 : AbstractDay
{
    private record Point(int Id, int[] Targets);

    public override object ProcessPartOne(string[] input)
    {
        // Ok....

        // 7-8
        // 6-9,8
        // 1-4,6
        // 5-7,6,2
        // 9-2,4
        // 3-1
        // 8-3

        // 4--9--2
        // |  |  |
        // 1--6--5
        // |  |  |
        // 3--8--7

        // Presumably we have a n x m grid that's fully packed, and where n and m are odd (there must be a middle).
        // The corners will connect to 2.
        // The edges will connect to 3.
        // The inners will connect to 4.

        // The jumbled nature of the input is confusing.
        // I think we should build up a better structure with complete connections per thing.

        // I'm not convinced the constraints that we have define exactly one grid.
        // 4 rotational & 4 reflection symmetries, so there are 8 symmetries in total. Middle is the same in all.
        // So maybe we just pick any corner, and consider that top-left. 
        // Once we have a corner, there will be 2 edges connected to it. We can then follow one of those edges to the top-right.
        // Then we can look at the row below. Move back to top-left, grab the other edge
        // We can probably run this all the way through the grid until we're at bottom-right?
        // Then just take grid[m/2][n/2] as the middle.
        // And if we need to do anything funky for part 2... at least we'll have the grid?

        // Maybe we could also build this grid with recursion and a 'linked list' shape. 
        // Add points, following the edges, build up the links. As soon as something becomes unsolvable, backtrack to an untaken path.
        // Seems expensive... and confusing data-structure wise.

        Point[] parsedPoints = ParsePoints(input);
        List<List<Point>> grid = [];

        var topLeft = parsedPoints.First(p => p.Targets.Length == 2);
        HashSet<int> seenPoints = [topLeft.Id];

        // Fill out the top row.
        List<Point> row = [topLeft];
        bool cornerFound = false;
        while (!cornerFound)
        {
            // The next edge touches the last edge. 
            var pointsTouchingLast = parsedPoints
                .Single(p => p == row.Last())
                .Targets
                .Where(p => !seenPoints.Contains(p)) // stop back tracking
                .Select(t => parsedPoints.First(p => p.Id == t))
                .ToArray();

            Point? nextPoint =
                pointsTouchingLast.FirstOrDefault(p => p.Targets.Length == 3);

            // Couldn't find an edge, find a corner instead
            if (nextPoint == null)
            {
                nextPoint = pointsTouchingLast.FirstOrDefault(p => p.Targets.Length == 2);
                cornerFound = true;
            }

            if (nextPoint == null) throw new Exception("can't find a point");

            seenPoints.Add(nextPoint.Id);
            row.Add(nextPoint);
        }

        // Top row found. 
        grid.Add(row);

        // Now we can use this build out the rest of the grid.
        // The next row starts with only other point touching grid[row - 1][0], which will be an edge.
        // Then run through; 

        for (int rowNum = 1; rowNum < parsedPoints.Length / grid.First().Count; rowNum++)
        {
            int rowStartId = grid[rowNum - 1].First().Targets
                .Single(t => !seenPoints.Contains(t));

            Point rowStart = parsedPoints.Single(p => p.Id == rowStartId);
            seenPoints.Add(rowStart.Id);
            row = [rowStart];

            for (int columnNum = 1; columnNum < grid.First().Count; columnNum++)
            {
                // We need to find the node that touches row[colNum - 1] and grid[currentRow - 1][row.Count], and isn't in the seen list.
                var thePoint = parsedPoints
                    .Where(pp => row[columnNum - 1].Targets.Contains(pp.Id)) // Touches this point
                    .Where(pp => pp.Targets.Contains(grid[rowNum - 1][columnNum].Id)) // Touches the up-and-right point
                    .Single(pp => !seenPoints.Contains(pp.Id)); // Hasn't been seen before

                // Todo - debug this! 

                row.Add(thePoint);
                seenPoints.Add(thePoint.Id);
            }

            grid.Add(row);
        }

        return grid[grid.Count / 2][grid[0].Count / 2].Id;
    }

    private static Point[] ParsePoints(string[] input)
    {
        Dictionary<int, HashSet<int>> parsedPoints = [];

        foreach (string inputRow in input)
        {
            int id = int.Parse(inputRow.Split('-')[0]);
            int[] targets = inputRow.Split('-')[1].Split(',').Select(int.Parse).ToArray();

            // It's possible we've already seen this ID via a reverse, so we need to do unioning
            if (parsedPoints.ContainsKey(id))
            {
                parsedPoints[id].UnionWith(targets);
            }
            else
            {
                parsedPoints[id] = [.. targets];
            }

            // Now we also add the reverse
            foreach (int target in targets)
            {
                if (parsedPoints.ContainsKey(target))
                {
                    parsedPoints[target].UnionWith([id]);
                }
                else
                {
                    parsedPoints[target] = [id];
                }
            }
        }

        return parsedPoints.Select(p => new Point(p.Key, p.Value.ToArray())).ToArray();
    }

    public override object ProcessPartTwo(string[] input)
    {
        return 0;
    }
}