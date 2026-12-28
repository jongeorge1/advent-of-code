# Agent Instructions

Jonathan's solutions to the [Advent of Code](https://adventofcode.com/) puzzles, 2015 onwards, in C#. The years were originally in separate repos (some JavaScript, some .NET) and have mostly been combined here. Everything in this repo is now .NET.

## Do not solve the puzzles

**Never write code that solves, or partly solves, an Advent of Code problem.** Solving them is the point of the project, and that is for the user to do. This applies to all years, including unfinished days and failing tests.

| Area | What you may do |
|---|---|
| Scaffolding: stub classes, test cases, benchmarks, `input.txt` placeholders, `.csproj` entries | Write freely when asked to set up a day or year |
| Infrastructure: `Program.cs`, `SolutionFactory.cs`, test methods, benchmark harness, build and dev container config | Change when asked |
| Solutions: `PartNN.cs` and any other solution code under `YearYYYY/` (e.g. `Garden.cs`, `IntCodeVm/`) | Never edit, other than to create the initial stubs. This includes bug fixes, refactoring and style fixes. The one exception is a mechanical fix the user explicitly asks for (such as input parsing or newline handling) that leaves the solving logic alone |
| `AdventOfCode/Helpers` | Add or change a helper only when the user explicitly requests that helper. Never do so on your own initiative or as a route to solving a puzzle |

- Explain failures, review solutions or give hints only when explicitly asked. Even then, discuss; don't edit the solution.
- Don't volunteer algorithms, optimisations or spoilers, including in code comments, test names or summaries.
- If a test fails because of solution code, report it and stop. Never change an expected result to make a test pass.

## Git workflow

Work directly on `main`. Don't create feature branches or worktrees unless specifically asked; this overrides any default to branch first. If a worktree is requested, create it in `/home/vscode/worktrees`.

## Structure

- `AdventOfCode/`: console runner, solutions, helpers and MSTest tests, all in one project (assembly name `aoc`).
  - `YearYYYY/DayDD/`: `Part01.cs`, `Part02.cs`, `input.txt`, and sometimes supporting types or extra tests.
  - `YearYYYY/AoCTestCases.cs`: the example tests for the whole year.
  - `Helpers/`: general-purpose code shared across years (grids, directions, number theory, parsing).
- `AdventOfCode.Benchmarks/`: BenchmarkDotNet project with one `YearYYYY.cs` per year.

Each part implements `ISolution` (`string Solve(string[] input)`), taking the input as lines and returning the answer as a string. `SolutionFactory` finds it by reflection, so the name must be exactly `AdventOfCode.YearYYYY.DayDD.PartNN`, with a public parameterless constructor.

Things that look wrong but are expected:

- Years are incomplete. Missing days, and stubs returning `string.Empty`, are either unsolved or were solved elsewhere and not copied here. The status table in `README.md` shows which.
- 2018 day 10 and 2021 day 7 were solved in Excel (`.xlsx`) and have no code.
- Day 25 traditionally has only one part, so `Part02.cs` may be missing. 2025 has 12 days, not 25.
- Some solutions use different parameters for the example (such as grid size). These tests put a `TEST` marker at the start of the input, which the solution checks for.

## Puzzle inputs

The repo is public, and Advent of Code asks people not to share their inputs, so `input.txt` files exist only on disk. They are in `.gitignore`, and were removed from the whole git history in December 2026.

- Never commit or force-add an `input.txt`, or copy real input into code, tests or docs.
- Never delete one, including with `git clean -x`. Checking out a commit doesn't bring them back.
- Expect them to be missing in a fresh clone or worktree. Tests don't need them; the runner and benchmarks do.

Backups are in `/home/vscode/worktrees/aoc-backup/`, a Docker volume that survives container rebuilds. It isn't a worktree, so don't clean it up.

- `inputs.tar.gz`: all inputs as of 28 December 2026. Later ones aren't included unless the user asks for the backup to be refreshed. To restore missing files without overwriting existing ones, run this from the repo root:

  ```bash
  tar xzf /home/vscode/worktrees/aoc-backup/inputs.tar.gz --skip-old-files
  ```

- `history-before-rewrite.bundle`: the full git history from before the inputs were removed. Never push anything from it, or merge it into this repo, as that would publish the inputs again.

## Scaffolding a new day

The user may supply the puzzle examples and their own input, or ask you to download them. Use placeholders for whatever is missing, such as part 2 before part 1 is solved. Use 2025 as the model.

When downloading from adventofcode.com:

- Only do so when the user asks for a day to be set up, or for its part 2 example once part 1 is solved. Fetch only that day's puzzle page and input, and don't fetch an input that is already on disk.
- Never submit an answer. The user does that on the site.
- The input needs the user's session cookie. Ask for it if you don't have it, preferably as the path of a private file outside the repo. Send it only to adventofcode.com, keep it out of command lines and output, never write it to the repo or memory, and delete any temporary copy.
- Take only the examples and expected results from the page. Don't copy puzzle text into the repo, or summarise or hint at the puzzle.

1. Create `Part01.cs` and `Part02.cs` in `AdventOfCode/YearYYYY/DayDD/`, containing only the stub:

   ```csharp
   namespace AdventOfCode.Year2025.Day12;

   using AdventOfCode;

   public class Part01 : ISolution
   {
       public string Solve(string[] input)
       {
           return string.Empty;
       }
   }
   ```

2. Create `input.txt` in the same folder, empty if the user hasn't supplied the input. Never overwrite one that has content. See [Puzzle inputs](#puzzle-inputs).
3. Add an entry for `input.txt` to `AdventOfCode.csproj`. There is no wildcard, and the runner and benchmarks can't find the file without it:

   ```xml
   <None Update="Year2025\Day12\input.txt">
     <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
   </None>
   ```

4. Add `DataRow`s (day, part, input, expected result) to the year's `AoCTestCases.cs`, in day and part order. Use `\r\n` between input lines:

   ```csharp
   [DataRow(12, 1, "line 1\r\nline 2", "42", DisplayName = "Day 12, Part 1 - Example")]
   ```

   Give each `DataRow` a unique `DisplayName`, numbering them where a part has several examples ("Example 1", "Example 2").

   Where there is no example yet, use `""` for both input and expected result. This passes against the stub.
5. Add a `[MemoryDiagnoser]` class named `YearYYYYDayDD`, deriving from `BenchmarkBase`, to `AdventOfCode.Benchmarks/YearYYYY.cs`. `BenchmarkBase` creates both parts, so it throws if either class is missing.

For a new year, also create `AoCTestCases.cs` (with the year updated in its `SolutionFactory.GetSolution` call) and the benchmarks file.

Test cases generally come from the puzzle pages. The user sometimes adds their own for edge cases, so don't remove tests that aren't in the puzzle text.

When the user says a part is solved, or adds a missing solution, update both status tables in `README.md`.

## Commands

Run from the repo root unless stated otherwise.

```bash
dotnet build

# Tests: one year, or one day within a year
dotnet test AdventOfCode --filter "FullyQualifiedName~Year2025"
dotnet test AdventOfCode --filter "FullyQualifiedName~Year2025&Name~Day 12"

# Run against input.txt: year day part [executions]. More than one execution reports timings
# Year and day also accept "today". The VS Code launch profile "Run AoC solution" prompts for all three
dotnet run --project AdventOfCode -c Release -- 2025 12 1

# Benchmark a day. Must run from the output folder, as input paths are relative to the working directory
dotnet build -c Release
cd AdventOfCode.Benchmarks/bin/Release/net10.0 && dotnet AdventOfCode.Benchmarks.dll 2025 12
```

- Prefer filtered test runs: some tests in 2016, 2020, 2021 and 2024 are slow, taking from tens of seconds to minutes.
- The day filter matches the `DisplayName` set on each `DataRow`, but through the `Name` property; filtering on `DisplayName` matches nothing. Older years don't all set one, so filter by year instead.

## Newlines

The code runs on both Windows and Linux (including the dev container):

- Example inputs use `\r\n`, and tests split them on a literal `"\r\n"`. Don't use `Environment.NewLine` for this; it breaks on Linux.
- Solutions receive rows, including blank ones. Those that need blank-line-separated blocks join the rows with `Environment.NewLine`, then split on two of them.

## Known test failures

These also fail with Windows newlines, and look like unfinished solutions or solving faults (not all have been investigated). Leave them for the user:

- 2022 day 15 part 2: gives different answers from run to run, so it sometimes passes.
- 2023 day 10 part 2 (one example) and day 19 part 2.
- 2024 day 18 part 2: did not finish within 60 seconds and may never finish, so running all of 2024 or the whole suite can appear to hang. Exclude it with `--filter "FullyQualifiedName~Year2024&Name!~Day 18, Part 2"`.
- 2024 day 21 part 2.
- 2025 day 10 part 2 (four examples).

Any other failure is new.

## Code style

StyleCop and `.editorconfig` apply. The build has no warnings; keep it that way. In new files, use file-scoped namespaces with `using` directives inside the namespace, `this.` for instance members, and explicit types unless the type is apparent.
