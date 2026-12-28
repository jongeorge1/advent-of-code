namespace AdventOfCode.Benchmarks;

using BenchmarkDotNet.Attributes;

[MemoryDiagnoser]
public class Year2026Day01 : BenchmarkBase
{
    public Year2026Day01() : base(2026, 1)
    {
    }
}
