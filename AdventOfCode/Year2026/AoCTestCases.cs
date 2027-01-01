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
    [DataRow(3, 1, "#...#\r\n.....\r\n.....\r\n.....\r\n#...#", "1", DisplayName = "Day 03, Part 1 - Example 1")]
    [DataRow(3, 1, ".#..#\r\n.....\r\n.....\r\n.#..#\r\n.....", "1", DisplayName = "Day 03, Part 1 - Example 2")]
    [DataRow(3, 1, ".....\r\n.....\r\n.##..\r\n.##..\r\n.....", "1", DisplayName = "Day 03, Part 1 - Example 3")]
    [DataRow(3, 1, "#.###\r\n.##.#\r\n##.##\r\n.#.#.\r\n.##.#", "1", DisplayName = "Day 03, Part 1 - Example 4")]
    [DataRow(3, 1, "#..#\r\n.##.\r\n.##.\r\n#..#", "2", DisplayName = "Day 03, Part 1 - Example 5")]
    [DataRow(3, 1, "#...#\r\n.....\r\n..#.#\r\n.....\r\n#.#.#", "2", DisplayName = "Day 03, Part 1 - Example 6")]
    [DataRow(3, 1, "#...#..\r\n.......\r\n..#...#\r\n.......\r\n#...#..\r\n.......\r\n..#...#", "2", DisplayName = "Day 03, Part 1 - Example 7")]
    [DataRow(3, 1, ".##..\r\n.##.#\r\n.....\r\n#.##.\r\n..##.", "2", DisplayName = "Day 03, Part 1 - Example 8")]
    [DataRow(3, 1, "#.#.#\r\n.....\r\n#.#.#\r\n.....\r\n#.#.#", "5", DisplayName = "Day 03, Part 1 - Example 9")]
    [DataRow(3, 1, "#####\r\n#####\r\n#####\r\n#####\r\n#####", "30", DisplayName = "Day 03, Part 1 - Example 10")]
    [DataRow(3, 2, "#...#\r\n.....\r\n.....\r\n.....\r\n#...#", "1", DisplayName = "Day 03, Part 2 - Example 1")]
    [DataRow(3, 2, ".#...\r\n....#\r\n.....\r\n#....\r\n...#.", "1", DisplayName = "Day 03, Part 2 - Example 2")]
    [DataRow(3, 2, "..#..\r\n.....\r\n#...#\r\n.....\r\n..#..", "1", DisplayName = "Day 03, Part 2 - Example 3")]
    [DataRow(3, 2, "....#..\r\n.......\r\n#......\r\n.......\r\n......#\r\n.......\r\n..#....", "1", DisplayName = "Day 03, Part 2 - Example 4")]
    [DataRow(3, 2, "#..#..#\r\n.......\r\n.......\r\n#..#..#\r\n.......\r\n.......\r\n#..#..#", "6", DisplayName = "Day 03, Part 2 - Example 5")]
    [DataRow(3, 2, "..#....\r\n....#..\r\n.#....#\r\n...#...\r\n#....#.\r\n..#....\r\n....#..", "6", DisplayName = "Day 03, Part 2 - Example 6")]
    [DataRow(3, 2, "#.###\r\n.##.#\r\n##.##\r\n.#.#.\r\n.##.#", "5", DisplayName = "Day 03, Part 2 - Example 7")]
    [DataRow(3, 2, "#######\r\n#######\r\n#######\r\n#######\r\n#######\r\n#######\r\n#######", "196", DisplayName = "Day 03, Part 2 - Example 8")]
    [DataRow(4, 1, "rgbrgbrgbr\r\n?rv\r\no??v???y\r\n??bg?v??\r\n??b?????\r\n???", "16", DisplayName = "Day 04, Part 1 - Example")]
    [DataRow(4, 1, "rgbrgbrgbr", "3", DisplayName = "Day 04, Part 1 - Sub-Example 1")]
    [DataRow(4, 1, "?rv", "2", DisplayName = "Day 04, Part 1 - Sub-Example 2")]
    [DataRow(4, 1, "o??v???y", "5", DisplayName = "Day 04, Part 1 - Sub-Example 3")]
    [DataRow(4, 1, "??bg?v??", "4", DisplayName = "Day 04, Part 1 - Sub-Example 4")]
    [DataRow(4, 1, "??b?????", "1", DisplayName = "Day 04, Part 1 - Sub-Example 5")]
    [DataRow(4, 1, "???", "1", DisplayName = "Day 04, Part 1 - Sub-Example 6")]
    [DataRow(4, 2, "rro??\r\n?g\r\n?g???\r\n??r?????\r\n??g?\r\n??\r\nyy?v?o\r\n???v\r\nb?g??\r\n?y??v?or\r\n????r?o\r\n??\r\n?????\r\n?r??v?r", "16", DisplayName = "Day 04, Part 2 - Example")]
    [DataRow(5, 1, "[9] [*9] [/2] [1->9] [oct] [bksp]", "4268", DisplayName = "Day 05, Part 1 - Example")]
    [DataRow(5, 2, "[9] [*9] [/2] [1->9] [oct] [bksp]", "35332647", DisplayName = "Day 05, Part 2 - Example")]
    [DataRow(6, 1, "7-8\r\n6-9,8\r\n1-4,6\r\n5-7,6,2\r\n9-2,4\r\n3-1\r\n8-3", "6", DisplayName = "Day 06, Part 1 - Example")]
    [DataRow(6, 2, "TEST\r\n7-8\r\n6-9,8\r\n1-4,6\r\n5-7,6,2\r\n9-2,4\r\n3-1\r\n8-3", "12,22", DisplayName = "Day 06, Part 2 - Example")]
    [DataRow(7, 1, "A is at 10606,13707\r\nB is +17,-161 from A\r\nC is -91,+60 from D\r\nE is at 10379,13888\r\nG is +0,-0 from H\r\nSHOVEL is between F and C\r\nF is at 9960,13817\r\nD is between E and B", "10185,13797", DisplayName = "Day 07, Part 1 - Example")]
    [DataRow(7, 2, "", "", DisplayName = "Day 07, Part 2 - Example")]
    public void Tests(int day, int part, string input, string expectedResult)
    {
        ISolution solution = SolutionFactory.GetSolution(2026, day, part);
        string result = solution.Solve(input.Split("\r\n"));
        Assert.AreEqual(expectedResult, result);
    }
}
