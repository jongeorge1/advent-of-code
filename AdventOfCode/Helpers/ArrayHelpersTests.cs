namespace AdventOfCode.Helpers;

using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;

[TestClass]
public class ArrayHelpersTests
{
    [TestMethod]
    [DataRow(new[] { 1, 2, 3 }, 0, 2, "[][1][2][3][1,2][1,3][2,3]", DisplayName = "0 to 2 of 3")]
    [DataRow(new[] { 1, 2, 3 }, 1, 2, "[1][2][3][1,2][1,3][2,3]", DisplayName = "1 to 2 of 3")]
    [DataRow(new[] { 1, 2, 3 }, 1, 3, "[1][2][3][1,2][1,3][2,3][1,2,3]", DisplayName = "1 to 3 of 3")]
    [DataRow(new[] { 1, 2, 3 }, 2, 2, "[1,2][1,3][2,3]", DisplayName = "Exactly 2 of 3")]
    [DataRow(new[] { 1, 2, 3, 4 }, 2, 3, "[1,2][1,3][1,4][2,3][2,4][3,4][1,2,3][1,2,4][1,3,4][2,3,4]", DisplayName = "2 to 3 of 4")]
    [DataRow(new[] { 5, 5, 6 }, 1, 2, "[5][5][6][5,5][5,6][5,6]", DisplayName = "Matching values")]
    [DataRow(new[] { 1, 2, 3 }, 0, 0, "[]", DisplayName = "Only the empty set")]
    [DataRow(new[] { 1, 2, 3 }, 3, 5, "[1,2,3]", DisplayName = "Maximum above the array size")]
    [DataRow(new[] { 1, 2, 3 }, 4, 5, "", DisplayName = "Minimum above the array size")]
    [DataRow(new[] { 1, 2, 3 }, 2, 1, "", DisplayName = "Minimum above the maximum")]
    [DataRow(new[] { 1, 2, 3 }, -1, 1, "[][1][2][3]", DisplayName = "Negative minimum")]
    [DataRow(new int[0], 0, 2, "[]", DisplayName = "Empty array")]
    public void GetCombinations(int[] input, int minLength, int maxLength, string expected)
    {
        string result = string.Concat(input.GetCombinations(minLength, maxLength).Select(c => $"[{string.Join(",", c)}]"));
        Assert.AreEqual(expected, result);
    }

    [TestMethod]
    public void GetCombinationsOfLargerArray()
    {
        // Every subset of 10 elements, including the empty one.
        int[][] result = Enumerable.Range(0, 10).ToArray().GetCombinations(0, 10).ToArray();
        Assert.HasCount(1024, result);
        Assert.AreEqual(1024, result.Select(c => string.Join(",", c)).Distinct().Count());
    }
}
