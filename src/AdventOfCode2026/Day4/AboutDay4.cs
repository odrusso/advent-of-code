using System.Runtime.CompilerServices;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AdventOfCode2026.Day4;

[TestClass]
public class AboutDay
{
    private static string[] ReadInput(string filename, [CallerFilePath] string? filePath = null)
    {
        var directory = Path.GetDirectoryName(filePath);
        var inputPath = Path.Combine(directory!, filename);
        return File.ReadAllLines(inputPath);
    }

    [TestMethod]
    [DataRow("rgbrgbrgbr", 3)]
    [DataRow("?rv", 2)]
    [DataRow("o??v???y", 5)]
    [DataRow("??bg?v??", 4)]
    [DataRow("??b?????", 1)]
    [DataRow("???", 1)]
    [DataRow("vyy??y??", 3)]
    [DataRow("o??by?r", 5)]
    [DataRow("oo????", 1)]
    [DataRow("?????rg?", 2)]
    [DataRow("??????v?", 1)]
    [DataRow("???????", 1)]
    [DataRow("b?vvv", 5)]
    public void PartOne_Micro(string input, int expected)
    {
        var result = new Day4().ProcessPartOne([input]);

        Assert.AreEqual(expected, result);
    }

    [TestMethod]
    [DataRow("rro??\n?g\n?g???\n??r?????\n??g?\n??\nyy?v?o\n???v\nb?g??\n?y??v?or\n????r?o\n??\n?????\n?r??v?r", 16)]
    public void PartTwo_Micro(string input, int expected)
    {
        var result = new Day4().ProcessPartTwo(input.Split("\n"));

        Assert.AreEqual(expected, result);
    }

    [TestMethod]
    public void PartOne()
    {
        var input = ReadInput("input.txt");

        var result = new Day4().ProcessPartOne(input);

        Assert.AreEqual(7964, result);
    }

    [TestMethod]
    public void PartTwo()
    {
        var input = ReadInput("input.txt");

        var result = new Day4().ProcessPartTwo(input);

        Assert.AreEqual(1579, result);
    }
}