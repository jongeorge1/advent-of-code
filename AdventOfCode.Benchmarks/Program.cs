using AdventOfCode;
using AdventOfCode.Benchmarks;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Running;

// Puzzles unlock at midnight US Eastern time (UTC-5 in December), so "today" means the date there.
DateTime today = DateTime.UtcNow.AddHours(-5);
int year = args[0] == "today" ? today.Year : int.Parse(args[0]);
int day = args[1] == "today" ? today.Day : int.Parse(args[1]);
int[] requestedParts = args.Length < 3 || args[2] == "both" ? [1, 2] : [int.Parse(args[2])];

// Some days have only one part, so leave out any that don't exist.
int[] parts = requestedParts
    .Where(part => typeof(ISolution).Assembly.GetType($"AdventOfCode.Year{year:D4}.Day{day:D2}.Part{part:D2}") is not null)
    .ToArray();

if (parts.Length == 0)
{
    throw new NotImplementedException($"There is no solution for {year} day {day}, part {string.Join(" or ", requestedParts)}");
}

SolutionBenchmark.Year = year;
SolutionBenchmark.Day = day;
SolutionBenchmark.Parts = parts;

BenchmarkRunner.Run<SolutionBenchmark>(new DebugInProcessConfig());
