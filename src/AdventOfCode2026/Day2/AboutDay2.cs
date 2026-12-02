using System.Runtime.CompilerServices;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AdventOfCode2026.Day2;

[TestClass]
public class AboutDay2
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

        var result = new Day2().ProcessPartOne(input);

        Assert.AreEqual(16, result);
    }

    [TestMethod]
    [DataRow("rybryb", 32)]
    [DataRow("vrvbvg", 33)]
    [DataRow("groovyyoyo", 55)]
    [DataRow("roygbvroygbvroygbv", 103)]
    public void PartTwo_Micro(string input, int expected)
    {
        var result = new Day2().ProcessPartTwo([input]);

        Assert.AreEqual(expected, result);
    }

    [TestMethod]
    public void PartOne()
    {
        var input = ReadInput("input.txt");

        var result = new Day2().ProcessPartOne(input);

        Assert.AreEqual(3969, result);
    }

    [TestMethod]
    public void PartTwo()
    {
        var input = ReadInput("input.txt");

        var result = new Day2().ProcessPartTwo(input);

        Assert.AreEqual(6463, result);
    }
}