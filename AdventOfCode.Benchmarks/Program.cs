using AdventOfCode;
using AdventOfCode.Benchmarks;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Running;

int year = int.Parse(args[0]);
int day = int.Parse(args[1]);
int[] requestedParts = args.Length == 3 ? [int.Parse(args[2])] : [1, 2];

// Some days have only one part, so leave out any that don't exist.
int[] parts = requestedParts
    .Where(part => typeof(ISolution).Assembly.GetType($"AdventOfCode.Year{year:D4}.Day{day:D2}.Part{part:D2}") is not null)
    .ToArray();

if (parts.Length == 0)
{
    throw new NotImplementedException("The requested solution does not exist");
}

SolutionBenchmark.Year = year;
SolutionBenchmark.Day = day;
SolutionBenchmark.Parts = parts;

BenchmarkRunner.Run<SolutionBenchmark>(new DebugInProcessConfig());
