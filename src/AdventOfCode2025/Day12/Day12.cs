using AdventUtils;

namespace AdventOfCode2025.Day12;

public class Piece
{
    private readonly char[][] _bpa;
    public readonly char[][][] Rotations;

    public Piece(string[] basePart)
    {
        _bpa = basePart.Select(line => line.ToCharArray()).ToArray();
        Rotations = BuildRotations();
    }

    private char[][][] BuildRotations()
    {
        char[][] rot0 = _bpa;
        char[][] rot90 = Rot90(_bpa);
        char[][] rot120 = Rot90(Rot90(_bpa));
        char[][] rot270 = Rot90(Rot90(Rot90(_bpa)));

        char[][] flipHrot0 = FlipH(_bpa);
        char[][] flipHrot90 = FlipH(Rot90(_bpa));
        char[][] flipHrot120 = FlipH(Rot90(Rot90(_bpa)));
        char[][] flipHrot270 = FlipH(Rot90(Rot90(Rot90(_bpa))));

        char[][] flipVrot0 = FlipV(_bpa);
        char[][] flipVrot90 = FlipV(Rot90(_bpa));
        char[][] flipVrot120 = FlipV(Rot90(Rot90(_bpa)));
        char[][] flipVrot270 = FlipV(Rot90(Rot90(Rot90(_bpa))));

        char[][][] rotations =
        [
            rot0,
            rot90,
            rot120,
            rot270,
            flipHrot0,
            flipHrot90,
            flipHrot120,
            flipHrot270,
            flipVrot0,
            flipVrot90,
            flipVrot120,
            flipVrot270,
        ];

        return rotations.Distinct(new CharArrayComparer()).ToArray();
    }

    public static char[][] Rot90(char[][] i)
    {
        return
        [
            [i[2][0], i[1][0], i[0][0]],
            [i[2][1], i[1][1], i[0][1]],
            [i[2][2], i[1][2], i[0][2]],
        ];
    }

    public static char[][] FlipH(char[][] i)
    {
        return
        [
            [i[0][2], i[0][1], i[0][0]],
            [i[1][2], i[1][1], i[1][0]],
            [i[2][2], i[2][1], i[2][0]],
        ];
    }

    public static char[][] FlipV(char[][] i)
    {
        return
        [
            [i[2][0], i[2][1], i[2][2]],
            [i[1][0], i[1][1], i[1][2]],
            [i[0][0], i[0][1], i[0][2]],
        ];
    }

    public static bool AreEqual(char[][] a, char[][] b)
    {
        if (a.Length != b.Length) return false;

        for (int i = 0; i < a.Length; i++)
        {
            if (!a[i].SequenceEqual(b[i])) return false;
        }

        return true;
    }

    private class CharArrayComparer : IEqualityComparer<char[][]>
    {
        public bool Equals(char[][] x, char[][] y) => AreEqual(x, y);

        public int GetHashCode(char[][] obj)
        {
            var hash = new HashCode();
            foreach (var row in obj)
            {
                foreach (var ch in row)
                {
                    hash.Add(ch);
                }
            }

            return hash.ToHashCode();
        }
    }
}

public record Grid(int YSize, int XSize, int[] Request);

public class Day12 : AbstractDay
{
    private HashSet<string> _memo = [];

    public override object ProcessPartOne(string[] input)
    {
        (Piece[] pieces, Grid[] grids) = ParseInput(input);

        int solveables = 0;

        foreach (var grid in grids)
        {
            // char[][] empty = EmptyGrid(grid.YSize, grid.XSize);
            // if (IsSolvable(empty, pieces, grid.Request)) solveables++;
            if ((grid.XSize / 3) * (grid.YSize / 3) >= grid.Request.Sum()) solveables++;
        }

        return solveables;
    }

    private bool IsSolvable(char[][] grid, Piece[] pieces, int[] gridRequest)
    {
        // Given this grid, we need to check across every request, for each rotation, for each VALID x & y, if it's solveable.

        // if (_memo.Contains(Hash(grid, gridRequest)))
        // {
        //     return false;
        // }

        // There might be other early exists we should consider... TODO
        if (gridRequest.All(gr => gr == 0)) return true; // Every piece is in the grid!

        for (var requestIndex = 0; requestIndex < gridRequest.Length; requestIndex++)
        {
            if (gridRequest[requestIndex] == 0) continue;
            var requestPiece = pieces[requestIndex];
            foreach (var rotation in requestPiece.Rotations)
            {
                for (int y = 0; y <= grid.Length - 3; y++)
                {
                    for (int x = 0; x <= grid[0].Length - 3; x++)
                    {
                        if (!CanUpdate(grid, rotation, y, x)) continue;

                        UpdateGrid(grid, rotation, y, x);

                        gridRequest[requestIndex]--;

                        if (IsSolvable(grid, pieces, gridRequest)) return true;

                        // Backtrack - undo the placement
                        // _memo.Add(Hash(grid, gridRequest));
                        gridRequest[requestIndex]++;
                        UndoUpdateGrid(grid, rotation, y, x); // restore grid
                    }
                }
            }
        }

        return false;
    }

    private static string Hash(char[][] grid, int[] gridRequest)
    {
        return string.Join(string.Join("", grid.Select(row => new string(row))), ",", gridRequest);
    }

    private static void UpdateGrid(char[][] grid, char[][] rotation, int y, int x)
    {
        // With the [0, 0] of rotation at [y, x] in the grid, we need to go through [y, y+1, y+2]
        for (int dy = 0; dy < 3; dy++)
        {
            for (int dx = 0; dx < 3; dx++)
            {
                if (rotation[dy][dx] == '#')
                {
                    grid[y + dy][x + dx] = '#';
                }
            }
        }
    }

    private static void UndoUpdateGrid(char[][] grid, char[][] rotation, int y, int x)
    {
        // With the [0, 0] of rotation at [y, x] in the grid, we need to go through [y, y+1, y+2]
        for (int dy = 0; dy < 3; dy++)
        {
            for (int dx = 0; dx < 3; dx++)
            {
                if (rotation[dy][dx] == '#')
                {
                    grid[y + dy][x + dx] = '.';
                }
            }
        }
    }

    private static bool CanUpdate(char[][] grid, char[][] rotation, int y, int x)
    {
        // With the [0, 0] of rotation at [y, x] in the grid, we need to go through [y, y+1, y+2]
        for (int dy = 0; dy < 3; dy++)
        {
            for (int dx = 0; dx < 3; dx++)
            {
                // Check if the square is already occupied and the rotation is trying to occupy it.
                // If either or both are '.' then it's fine.
                if (grid[y + dy][x + dx] == '#' && rotation[dy][dx] == '#') return false;
            }
        }

        return true;
    }

    private static char[][] EmptyGrid(int gridYSize, int gridXSize)
    {
        char[][] grid = new char[gridYSize][];
        for (int y = 0; y < gridYSize; y++)
        {
            var row = new char[gridXSize];
            for (int x = 0; x < gridXSize; x++)
            {
                row[x] = '.';
            }

            grid[y] = row;
        }

        return grid;
    }

    public override object ProcessPartTwo(string[] input)
    {
        return 0L;
    }

    private (Piece[] pieces, Grid[] grids) ParseInput(string[] input)
    {
        string[][] pieceStrings =
            [input[1..4], input[6..9], input[11..14], input[16..19], input[21..24], input[26..29]];
        var pieces = pieceStrings.Select(ps => new Piece(ps)).ToArray();

        Grid[] aGrids = input[30..].Select(grid =>
        {
            var gridYSize = int.Parse(grid.Split("x")[0]);
            var gridXSize = int.Parse(grid.Split("x")[1].Split(":")[0]);
            var requests = grid.Split(" ")[1..].Select(int.Parse).ToArray();
            return new Grid(gridYSize, gridXSize, requests);
        }).ToArray();

        return (pieces, aGrids);
    }
}