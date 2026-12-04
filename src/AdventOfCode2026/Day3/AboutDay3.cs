using System.Runtime.CompilerServices;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AdventOfCode2026.Day3;

[TestClass]
public class AboutDay3
{
    private static string[] ReadInput(string filename, [CallerFilePath] string? filePath = null)
    {
        var directory = Path.GetDirectoryName(filePath);
        var inputPath = Path.Combine(directory!, filename);
        return File.ReadAllLines(inputPath);
    }

    [TestMethod]
    [DataRow("#...#\n.....\n.....\n.....\n#...#", 1)]
    [DataRow(".#..#\n.....\n.....\n.#..#\n.....", 1)]
    [DataRow(".....\n.....\n.##..\n.##..\n.....", 1)]
    [DataRow("#.###\n.##.#\n##.##\n.#.#.\n.##.#", 1)]
    [DataRow("#..#\n.##.\n.##.\n#..#", 2)]
    [DataRow("#...#\n.....\n..#.#\n.....\n#.#.#", 2)]
    [DataRow("#...#..\n.......\n..#...#\n.......\n#...#..\n.......\n..#...#", 2)]
    [DataRow(".##..\n.##.#\n.....\n#.##.\n..##.", 2)]
    [DataRow("#.#.#\n.....\n#.#.#\n.....\n#.#.#", 5)]
    [DataRow("#####\n#####\n#####\n#####\n#####", 30)]
    public void PartOne_Micro(string input, int expected)
    {
        var result = new Day3().ProcessPartOne(input.Split('\n'));

        Assert.AreEqual(expected, result);
    }

    [TestMethod]
    [DataRow("#...#\n.....\n.....\n.....\n#...#", 1)]
    [DataRow(".#...\n....#\n.....\n#....\n...#.", 1)]
    [DataRow("..#..\n.....\n#...#\n.....\n..#..", 1)]
    [DataRow("....#..\n.......\n#......\n.......\n......#\n.......\n..#....", 1)]
    [DataRow("#..#..#\n.......\n.......\n#..#..#\n.......\n.......\n#..#..#", 6)]
    [DataRow("..#....\n....#..\n.#....#\n...#...\n#....#.\n..#....\n....#..", 6)]
    [DataRow("#######\n#######\n#######\n#######\n#######\n#######\n#######", 196)]
    public void PartTwo_Micro(string input, int expected)
    {
        var result = new Day3().ProcessPartTwo(input.Split('\n'));

        Assert.AreEqual(expected, result);
    }

    [TestMethod]
    public void PartOne()
    {
        var input = ReadInput("input.txt");

        var result = new Day3().ProcessPartOne(input);

        Assert.AreEqual(408, result);
    }

    [TestMethod]
    public void PartTwo()
    {
        var input = ReadInput("input.txt");

        var result = new Day3().ProcessPartTwo(input);

        Assert.AreEqual(2529, result);
    }
}