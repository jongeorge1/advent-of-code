namespace AdventOfCode.Benchmarks;

using BenchmarkDotNet.Attributes;

/// <summary>
/// Benchmarks the solutions for a single day, chosen on the command line.
/// </summary>
/// <remarks>
/// The static properties only reach the benchmark because it runs in-process (see Program.cs). To run it in a separate
/// process, pass them another way, such as in environment variables.
/// </remarks>
[MemoryDiagnoser]
public class SolutionBenchmark
{
    private string[] data = [];

    private ISolution solution = null!;

    public static int Year { get; set; }

    public static int Day { get; set; }

    public static int[] Parts { get; set; } = [];

    [ParamsSource(nameof(Parts))]
    public int Part { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        string path = Path.Combine(AppContext.BaseDirectory, $"Year{Year:D4}", $"Day{Day:D2}", "input.txt");
        this.data = File.ReadAllLines(path);
        this.solution = SolutionFactory.GetSolution(Year, Day, this.Part);
    }

    [Benchmark]
    public string Solve() => this.solution.Solve(this.data);
}
