namespace AdventOfCode.Year2026.Day05;

using System;
using System.Collections.Generic;
using System.Linq;
using AdventOfCode;

public class Part01 : ISolution
{
    public string Solve(string[] input)
    {
        string[] instructions = ParseInstructions(input[0]);
        HashSet<int> results = [];

        for (int button1 = 0; button1 < instructions.Length; ++button1)
        {
            int button1Result = GetOutput(0, instructions[button1]);
            results.Add(button1Result);

            for (int button2 = 0; button2 < instructions.Length; ++button2)
            {
                int button2Result = GetOutput(button1Result, instructions[button2]);
                results.Add(button2Result);

                for (int button3 = 0; button3 < instructions.Length; ++button3)
                {
                    int button3Result = GetOutput(button2Result, instructions[button3]);
                    results.Add(button3Result);
                }
            }
        }

        return results.Sum().ToString();
    }

    private static int GetOutput(int input, string instruction)
    {
        if (instruction == "oct")
        {
            return int.Parse(Convert.ToString(input, 8));
        }
        else if (instruction == "bksp")
        {
            return input / 10;
        }
        else if (instruction.StartsWith("/"))
        {
            return input / int.Parse(instruction[1..]);
        }
        else if (instruction.StartsWith("*"))
        {
            return input * int.Parse(instruction[1..]);
        }
        else if (instruction.Contains("->"))
        {
            string current = input.ToString();
            string[] parts = instruction.Split("->", StringSplitOptions.RemoveEmptyEntries);
            current = current.Replace(parts[0], parts[1]);
            return int.Parse(current);
        }
        else
        {
            // It's just a number
            return (input * 10) + int.Parse(instruction);
        }
    }

    private static string[] ParseInstructions(string input)
    {
        return input.Split(['[', ']', ' '], StringSplitOptions.RemoveEmptyEntries);
    }
}
