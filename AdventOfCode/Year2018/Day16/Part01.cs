namespace AdventOfCode.Year2018.Day16
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class Part01 : ISolution
    {
        public string Solve(string[] input)
        {
            (Sample[] samples, Instruction[] instructions) = Parser.Parse(string.Join(Environment.NewLine, input));

            IEnumerable<(Sample, int)> testResults = samples.Select(x => (x, x.GetMatchingOperationsCount()));

            int result = testResults.Count(x => x.Item2 >= 3);

            return result.ToString();
        }
    }
}
