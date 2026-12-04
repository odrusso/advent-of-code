using AdventUtils;

namespace AdventOfCode2026.Day3;

public class Day3 : AbstractDay
{
    public override object ProcessPartOne(string[] input)
    {
        int squares = 0;

        for (int row = 0; row < input.Length; row++)
        {
            for (int col = 0; col < input[row].Length; col++)
            {
                if (input[row][col] != '#') continue;

                // We're at a top-left # now.
                // Now we need to start a scan down-right [c+1][r+1] until we're out of bounds.

                for (int scanRow = row + 1; scanRow < input.Length; scanRow++)
                {
                    for (int scanCol = col + 1; scanCol < input[scanRow].Length; scanCol++)
                    {
                        // Ignore the rectangles...
                        if (scanRow - scanCol != row - col)
                            continue; // Could save a bunch of loops by doing this more smarterer

                        // If we find any #'s in this position, we then need to check the top-right and bottom-left matching corners,
                        // which top-left is [c_0][r_0] and scan position is [c_1][r_1], we need to check [c_1][r_0] and [c_0][r_1] are also #

                        if (input[scanRow][scanCol] != '#') continue;

                        if (input[row][scanCol] != '#') continue;

                        if (input[scanRow][col] != '#') continue;

                        squares++;
                    }
                }
            }
        }

        return squares;
    }

    public override object ProcessPartTwo(string[] input)
    {
        // Go through the entire grid, we're still going to go with the top-left square, find the top-right (or equivalent) 
        // For each, instead of just scanning down in a line, we need to explore the entire space from [row++][col++].
        //   For any matching #'s, we need to work out where the corresponding bottom-left and bottom-right points would be in the grid.
        //   We check if those points are hashes, then increment the count of they are.

        // Now to determine if we've found a square...
        //   Imagine the rotation thing... somehow???
        //   We've got points in [row_0][col_0] and [row_1][col_1], where row_1 >= row_0 and col_1 >= col_0
        //   I think we need to do some row/col delta transposition somehow.
        //   maybe rise/run needs to be turned into run/rise, added to both top-left and top-right,
        //     and then checked to see if they're both hashes (and in range of the grid)

        int squares = 0;

        for (int row = 0; row < input.Length; row++)
        {
            for (int col = 0; col < input[row].Length; col++)
            {
                if (input[row][col] != '#') continue;

                for (int scanRow = row; scanRow < input.Length; scanRow++)
                {
                    for (int scanCol = col + 1; scanCol < input[scanRow].Length; scanCol++)
                    {
                        if (input[scanRow][scanCol] != '#') continue; // Not a top-left corner, skip

                        int rise = scanCol - col;
                        int run = scanRow - row;

                        int bottomLeftRow = row + rise; // maybe...
                        int bottomLeftCol = col - run; // uhh?

                        int bottomRightRow = scanRow + rise; // maybe...
                        int bottomRightCol = scanCol - run; // uhh?

                        // Check if any are out of the grid
                        if (bottomLeftRow < 0 || bottomLeftRow >= input[0].Length) continue;
                        if (bottomLeftCol < 0 || bottomLeftCol >= input.Length) continue;
                        if (bottomRightRow < 0 || bottomRightRow >= input[0].Length) continue;
                        if (bottomRightCol < 0 || bottomRightCol >= input.Length) continue;

                        // Check that both of the 'expected' point are hits
                        if (input[bottomLeftRow][bottomLeftCol] != '#') continue;
                        if (input[bottomRightRow][bottomRightCol] != '#') continue;

                        squares++;
                    }
                }
            }
        }

        return squares;
    }
}