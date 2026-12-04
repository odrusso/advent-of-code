using AdventUtils;

namespace AdventOfCode2026.Day4;

public class Day4 : AbstractDay
{
    public override object ProcessPartOne(string[] input)
    {
        // Start at pos 1 of input and increase out
        // We need to try every possible combination in the substr betwen [0 and i]. Feed into machine, see if it matches
        // Return early on the first match. Because start at the left, we know the first match is the shorted.
        // Will probably be slow as fuck, but whatevs

        return input.Sum(MinInstructionLength);
    }

    private static int MinInstructionLength(string line)
    {
        for (int charPos = 1; charPos <= line.Length; charPos++)
        {
            string baseInstruction = line[..charPos];
            if (ValidWithThisInstruction(baseInstruction, line)) return charPos;
        }

        // Unreachable
        throw new ArgumentException($"Couldn't solve.");
    }

    private static bool ValidWithThisInstruction(string instruction, string target)
    {
        // No more recursion needed, just test this case against the target

        if (!instruction.Contains('?'))
        {
            return RunBarcodeMachine(instruction, target);
        }

        // See if we can rule this out entirely
        if (!RunBarcodeMachine(instruction, target)) return false;

        // We've still got some unknowns - we need to work through them.

        // Find the position of the first '?'
        int wildcardPosition = instruction.IndexOf('?');

        // And run this recursively, now that we've cemented one of the wildcards
        return
            ValidWithThisInstruction(Replace(instruction, wildcardPosition, 'r'), target) ||
            ValidWithThisInstruction(Replace(instruction, wildcardPosition, 'o'), target) ||
            ValidWithThisInstruction(Replace(instruction, wildcardPosition, 'y'), target) ||
            ValidWithThisInstruction(Replace(instruction, wildcardPosition, 'g'), target) ||
            ValidWithThisInstruction(Replace(instruction, wildcardPosition, 'b'), target) ||
            ValidWithThisInstruction(Replace(instruction, wildcardPosition, 'v'), target);
    }

    private static bool RunBarcodeMachine(string instruction, string target)
    {
        var repeats = (target.Length / instruction.Length) + 1;
        var repeated = new string(string.Concat(Enumerable.Repeat(instruction, repeats)).Take(target.Length).ToArray());

        return BarcodeCompare(repeated, target);
    }

    private static bool BarcodeCompare(string barcode, string target)
    {
        foreach (var (barChar, tarChar) in barcode.Zip(target))
        {
            if (tarChar == '?') continue;
            if (barChar == '?') continue;
            if (barChar != tarChar) return false;
        }

        return true;
    }

    private static string Replace(string instruction, int position, char replacement)
    {
        return string.Create(instruction.Length, (instruction, position, replacement), (span, state) =>
        {
            state.instruction.AsSpan().CopyTo(span);
            span[state.position] = state.replacement;
        });
    }

    public override object ProcessPartTwo(string[] input)
    {
        // Okay. I can either rethink the approach (something about right-to-left...?)
        // Or we think about optimizations. What branches from this tree can we entirely rule out
        // Can we take the substr we're looking at (near top of loop) and see if it matches the next 2 sections at all.
        // If there are strict incompatibilities, we can rule out without exploring the full tree

        return MinInstructionLength(string.Join("", input));

    }
}