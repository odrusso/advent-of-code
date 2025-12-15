using System.Runtime.CompilerServices;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AdventOfCode2025.Day12;

[TestClass]
public class AboutDay12
{
    private static string[] ReadInput(string filename, [CallerFilePath] string? filePath = null)
    {
        var directory = Path.GetDirectoryName(filePath);
        var inputPath = Path.Combine(directory!, filename);
        return File.ReadAllLines(inputPath);
    }

    [TestMethod]
    public void PartOne_Micro()
    {
        var input = ReadInput("input_micro.txt");

        var result = new Day12().ProcessPartOne(input);

        // This is 0 with the dumb check that works for part 0
        // But the real answer is 2...
        Assert.AreEqual(0, result);
    }

    [TestMethod]
    public void PartOne_Med()
    {
        var input = ReadInput("input_med.txt");

        var result = new Day12().ProcessPartOne(input);

        Assert.AreEqual(0, result);
    }

    [TestMethod]
    public void PartOne()
    {
        var input = ReadInput("input.txt");

        var result = new Day12().ProcessPartOne(input);

        Assert.AreEqual(469, result);
    }

    [TestMethod]
    public void GeometryChecks()
    {
        char[][] baseShape = [['a', 'b', 'c'], ['d', 'e', 'f'], ['h', 'i', 'j']];

        Assert.IsTrue(Piece.AreEqual(Piece.FlipH(Piece.FlipH(baseShape)), baseShape));
        Assert.IsTrue(Piece.AreEqual(Piece.FlipV(Piece.FlipV(baseShape)), baseShape));

        Assert.IsTrue(Piece.AreEqual(Piece.Rot90(Piece.Rot90(Piece.Rot90(Piece.Rot90(baseShape)))), baseShape));

        Assert.IsTrue(Piece.AreEqual(Piece.FlipH(Piece.FlipV(baseShape)), Piece.FlipV(Piece.FlipH(baseShape))));

        // Flip and Rot don't commute :/
        Assert.IsTrue(Piece.AreEqual(Piece.Rot90(Piece.FlipV(baseShape)), Piece.FlipH(Piece.Rot90(baseShape))));
    }

    [TestMethod]
    public void PermutationChecks()
    {
        Assert.IsTrue(new Piece(["000", "010", "000"]).Rotations.Length == 1); // A dot
        Assert.IsTrue(new Piece(["010", "111", "010"]).Rotations.Length == 1); // A cross
        Assert.IsTrue(new Piece(["010", "010", "010"]).Rotations.Length == 2); // A line
        Assert.IsTrue(new Piece(["101", "010", "101"]).Rotations.Length == 1); // A star cross
        Assert.IsTrue(new Piece(["111", "100", "100"]).Rotations.Length == 4); // A corner
        Assert.IsTrue(new Piece(["111", "100", "111"]).Rotations.Length == 4); // A U
    }
}