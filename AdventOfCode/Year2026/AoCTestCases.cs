namespace AdventOfCode.Year2026;

using AdventOfCode;
using Microsoft.VisualStudio.TestTools.UnitTesting;

[TestClass]
public class AoCTestCases
{
    [TestMethod]
    [DataRow(1, 1, "57\r\n57\r\n55\r\n57\r\n76\r\n78\r\n57\r\n45\r\n43\r\n78\r\n43\r\n76\r\n43\r\n78\r\n57\r\n45\r\n57\r\n76\r\n43\r\n43\r\n76", "186276", DisplayName = "Day 01, Part 1 - Example")]
    [DataRow(1, 2, "57\r\n57\r\n55\r\n57\r\n76\r\n78\r\n57\r\n45\r\n43\r\n78\r\n43\r\n76\r\n43\r\n78\r\n57\r\n45\r\n57\r\n76\r\n43\r\n43\r\n76", "193050", DisplayName = "Day 01, Part 2 - Example")]
    [DataRow(2, 1, "obbvb", "16", DisplayName = "Day 02, Part 1 - Example 1")]
    [DataRow(2, 1, "roygbv", "11", DisplayName = "Day 02, Part 1 - Example 2")]
    [DataRow(2, 1, "vbgyor", "30", DisplayName = "Day 02, Part 1 - Example 3")]
    [DataRow(2, 1, "vvvvvv", "35", DisplayName = "Day 02, Part 1 - Example 4")]
    [DataRow(2, 2, "rybryb", "32", DisplayName = "Day 02, Part 2 - Example 1")]
    [DataRow(2, 2, "vrvbvg", "33", DisplayName = "Day 02, Part 2 - Example 2")]
    [DataRow(2, 2, "groovyyoyo", "55", DisplayName = "Day 02, Part 2 - Example 3")]
    [DataRow(2, 2, "roygbvroygbvroygbv", "103", DisplayName = "Day 02, Part 2 - Example 4")]
    public void Tests(int day, int part, string input, string expectedResult)
    {
        ISolution solution = SolutionFactory.GetSolution(2026, day, part);
        string result = solution.Solve(input.Split("\r\n"));
        Assert.AreEqual(expectedResult, result);
    }
}
