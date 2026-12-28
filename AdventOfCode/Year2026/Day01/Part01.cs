namespace AdventOfCode.Year2026.Day01;

using System.Linq;
using AdventOfCode;

public class Part01 : ISolution
{
    public string Solve(string[] input)
    {
        return input.GroupBy(x => x)
            .Select(g => (g.Key, g.Count()))
            .OrderByDescending(x => x.Item2)
            .Take(3)
            .Aggregate(1, (a, b) => a * int.Parse(b.Key))
            .ToString();
    }
}
