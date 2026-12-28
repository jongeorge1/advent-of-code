namespace AdventOfCode.Year2020.Day04
{
    using System;
    using System.Linq;
    using AdventOfCode;

    public class Part01 : ISolution
    {
        public string Solve(string[] input)
        {
            return string.Join(Environment.NewLine, input).Split(Environment.NewLine + Environment.NewLine, StringSplitOptions.RemoveEmptyEntries)
                .Select(x => new Passport(x))
                .Count(x => x.ContainsAllRequiredFields)
                .ToString();
        }
    }
}
