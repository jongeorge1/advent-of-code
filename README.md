# Advent of Code

My solutions to the [Advent of Code](https://adventofcode.com/) puzzles, from 2015 onwards, in C# on .NET 10.

I originally kept each year in its own repository, some in JavaScript and some in .NET. Most of that work is now combined here, but not all of it: see [Status](#status) for what's missing.

## What's here

| Location | Contents |
|---|---|
| `AdventOfCode/YearYYYY/DayDD/` | The solution to each part (`Part01.cs`, `Part02.cs`) and any supporting code. My puzzle input (`input.txt`) goes here too, but isn't committed |
| `AdventOfCode/YearYYYY/AoCTestCases.cs` | Tests for that year, mostly the examples from the puzzle pages plus a few edge cases of my own |
| `AdventOfCode/Helpers/` | Code shared between puzzles, such as grids, directions and number theory |
| `AdventOfCode.Benchmarks/` | Benchmarks for each day |

## Running it

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download), or you can open the repository in its dev container.

```bash
# Run a solution against its input.txt: year, day, part
dotnet run --project AdventOfCode -c Release -- 2024 1 1

# Run a year's tests
dotnet test AdventOfCode --filter "FullyQualifiedName~Year2025"
```

To run a solution, you first need to add your own [puzzle input](#puzzle-inputs). The tests don't need it.

In VS Code, the **Run AoC solution** launch profile asks for the year, day and part, and defaults to today's puzzle. **Benchmark AoC solution** does the same for benchmarks, and can run both parts.

To run a day's benchmarks (add `1` or `2` at the end for a single part):

```bash
dotnet run --project AdventOfCode.Benchmarks -c Release -- 2024 1
```

A few tests are known to fail, and one 2024 test never seems to finish, so avoid running the whole suite at once. The details are in [AGENTS.md](AGENTS.md#known-test-failures).

## Puzzle inputs

Advent of Code asks people not to share their puzzle inputs, so mine aren't in this repository. Git ignores every `input.txt`, and I removed the old ones from the history in December 2026. If you cloned the repository before then, please make a fresh clone.

To run a solution, save your own input as `input.txt` in that day's folder, for example `AdventOfCode/Year2024/Day01/input.txt`.

I keep a private backup of my inputs outside the repository, because git no longer holds a copy. It has to be refreshed by hand when I add new ones. [AGENTS.md](AGENTS.md#puzzle-inputs) explains where it is and how to restore it.

## Status

As of December 2026. "Solved" means solved on the Advent of Code website, whether or not the solution is in this repository.

| Year | Puzzles | Solved | Solution here | Solution missing | Not solved |
|---|--:|--:|--:|--:|--:|
| 2015 | 49 | 49 | 49 | 0 | 0 |
| 2016 | 49 | 49 | 49 | 0 | 0 |
| 2017 | 49 | 49 | 5 | 44 | 0 |
| 2018 | 49 | 49 | 48 | 1 | 0 |
| 2019 | 49 | 40 | 24 | 16 | 9 |
| 2020 | 49 | 49 | 48 | 1 | 0 |
| 2021 | 49 | 46 | 46 | 0 | 3 |
| 2022 | 49 | 49 | 49 | 0 | 0 |
| 2023 | 49 | 37 | 35 | 2 | 12 |
| 2024 | 49 | 41 | 41 | 0 | 8 |
| 2025 | 23 | 20 | 19 | 1 | 3 |
| 2026 | 23 | 4 | 4 | 0 | 19 |
| **Total** | **536** | **482** | **417** | **65** | **54** |

Each cell below shows part 1, then part 2.

| Symbol | Meaning |
|:-:|---|
| ✅ | Solved, and the solution is here |
| 📊 | Solved in Excel; the workbook is here |
| 📦 | Solved, but the solution here is missing or incomplete |
| 🚧 | Not solved, but there's some code here |
| ⬜ | Not solved |
| ➖ | No puzzle |

| Day | 2015 | 2016 | 2017 | 2018 | 2019 | 2020 | 2021 | 2022 | 2023 | 2024 | 2025 | 2026 |
|--:|:-:|:-:|:-:|:-:|:-:|:-:|:-:|:-:|:-:|:-:|:-:|:-:|
| 1 | ✅✅ | ✅✅ | ✅✅ | ✅✅ | ✅✅ | ✅✅ | ✅✅ | ✅✅ | ✅✅ | ✅✅ | ✅✅ | ✅✅ |
| 2 | ✅✅ | ✅✅ | ✅✅ | ✅✅ | ✅✅ | ✅✅ | ✅✅ | ✅✅ | ✅✅ | ✅✅ | ✅✅ | ✅✅ |
| 3 | ✅✅ | ✅✅ | ✅📦 | ✅✅ | ✅✅ | ✅✅ | ✅✅ | ✅✅ | ✅✅ | ✅✅ | ✅✅ | ⬜⬜ |
| 4 | ✅✅ | ✅✅ | 📦📦 | ✅✅ | ✅✅ | ✅✅ | ✅✅ | ✅✅ | ✅✅ | ✅✅ | ✅✅ | ⬜⬜ |
| 5 | ✅✅ | ✅✅ | 📦📦 | ✅✅ | ✅✅ | ✅✅ | ✅✅ | ✅✅ | ✅✅ | ✅✅ | ✅✅ | ⬜⬜ |
| 6 | ✅✅ | ✅✅ | 📦📦 | ✅✅ | ✅✅ | ✅✅ | ✅✅ | ✅✅ | ✅✅ | ✅✅ | ✅✅ | ⬜⬜ |
| 7 | ✅✅ | ✅✅ | 📦📦 | ✅✅ | ✅✅ | ✅✅ | 📊📊 | ✅✅ | ✅✅ | ✅✅ | ✅✅ | ⬜⬜ |
| 8 | ✅✅ | ✅✅ | 📦📦 | ✅✅ | ✅✅ | ✅✅ | ✅✅ | ✅✅ | ✅✅ | ✅✅ | ✅✅ | ⬜⬜ |
| 9 | ✅✅ | ✅✅ | 📦📦 | ✅✅ | ✅✅ | ✅✅ | ✅✅ | ✅✅ | ✅✅ | ✅✅ | ✅✅ | ⬜⬜ |
| 10 | ✅✅ | ✅✅ | 📦📦 | 📊📊 | ✅✅ | ✅✅ | ✅✅ | ✅✅ | ✅✅ | ✅✅ | ✅🚧 | ⬜⬜ |
| 11 | ✅✅ | ✅✅ | 📦📦 | ✅✅ | ✅✅ | ✅✅ | ✅✅ | ✅✅ | ✅✅ | ✅✅ | 📦⬜ | ⬜⬜ |
| 12 | ✅✅ | ✅✅ | 📦📦 | ✅✅ | ✅✅ | ✅✅ | ✅✅ | ✅✅ | ✅✅ | ✅✅ | ⬜➖ | ⬜➖ |
| 13 | ✅✅ | ✅✅ | 📦📦 | ✅✅ | 📦📦 | ✅✅ | ✅✅ | ✅✅ | ✅✅ | ✅✅ |  |  |
| 14 | ✅✅ | ✅✅ | 📦📦 | ✅✅ | 📦📦 | ✅✅ | ✅✅ | ✅✅ | ✅✅ | ✅✅ |  |  |
| 15 | ✅✅ | ✅✅ | 📦📦 | ✅✅ | 📦📦 | ✅✅ | ✅✅ | ✅✅ | ✅✅ | ✅✅ |  |  |
| 16 | ✅✅ | ✅✅ | 📦📦 | ✅✅ | 📦📦 | ✅✅ | ✅✅ | ✅✅ | 📦📦 | ✅✅ |  |  |
| 17 | ✅✅ | ✅✅ | 📦📦 | ✅✅ | 📦📦 | ✅✅ | ✅✅ | ✅✅ | ✅✅ | ✅✅ |  |  |
| 18 | ✅✅ | ✅✅ | 📦📦 | ✅✅ | 📦📦 | ✅✅ | ✅✅ | ✅✅ | ✅✅ | ✅✅ |  |  |
| 19 | ✅✅ | ✅✅ | 📦📦 | ✅📦 | 📦⬜ | ✅✅ | ✅✅ | ✅✅ | ✅🚧 | ✅✅ |  |  |
| 20 | ✅✅ | ✅✅ | 📦📦 | ✅✅ | 📦📦 | ✅📦 | ✅✅ | ✅✅ | ⬜⬜ | ✅✅ |  |  |
| 21 | ✅✅ | ✅✅ | 📦📦 | ✅✅ | ⬜⬜ | ✅✅ | ✅✅ | ✅✅ | ⬜⬜ | ✅🚧 |  |  |
| 22 | ✅✅ | ✅✅ | 📦📦 | ✅✅ | ⬜⬜ | ✅✅ | ✅✅ | ✅✅ | ⬜⬜ | ⬜⬜ |  |  |
| 23 | ✅✅ | ✅✅ | 📦📦 | ✅✅ | ⬜⬜ | ✅✅ | ✅✅ | ✅✅ | ⬜⬜ | ⬜⬜ |  |  |
| 24 | ✅✅ | ✅✅ | 📦📦 | ✅✅ | 📦⬜ | ✅✅ | 🚧⬜ | ✅✅ | ⬜⬜ | ⬜⬜ |  |  |
| 25 | ✅➖ | ✅➖ | 📦➖ | ✅➖ | ⬜➖ | ✅➖ | ⬜➖ | ✅➖ | ⬜➖ | ⬜➖ |  |  |

The final day of each event has no second puzzle: its last star is awarded for collecting all the others. That's day 25 up to 2024, and day 12 in 2025. I've assumed 2026 works the same way.

## How Claude is used

I use [Claude Code](https://claude.com/claude-code) to look after the project, but **solving the puzzles is my job**. The rules I've set are:

- **No solving.** Claude never writes code that solves a puzzle, or part of one.
- **Scaffolding is fine.** When I ask, it can set up a new day: empty solution classes, tests and an input file.
- **Hands off solutions.** It doesn't edit them, except for mechanical fixes I explicitly ask for, such as input parsing, that leave the solving logic alone.
- **No spoilers.** It gives hints, reviews or explanations only when I ask.
- **Shared helpers only on request.** It adds or changes them only when I ask for that specific helper.
- **Tests stay honest.** It never changes an expected result to make a test pass.
- **It only downloads puzzle data when I ask.** When setting up a day, it can fetch that day's puzzle page and my input from the Advent of Code website. It never submits answers, and never commits or deletes my inputs.
- **Work happens on `main`.** No branches or worktrees unless I ask.

The full instructions are in [AGENTS.md](AGENTS.md).
