namespace AdventOfCode.Year2026.Day05;

using System;
using System.Collections.Generic;
using System.Linq;
using AdventOfCode;

public class Part02 : ISolution
{
    public string Solve(string[] input)
    {
        string[] instructions = ParseInstructions(input[0]);
        HashSet<int> allResults = [0];
        HashSet<int> lastRoundResults = [0];

        while (lastRoundResults.Count > 0)
        {
            HashSet<int> thisRoundResults = [];

            foreach (int result in lastRoundResults)
            {
                foreach (string instruction in instructions)
                {
                    int newResult = GetOutput(result, instruction);
                    if (allResults.Add(newResult))
                    {
                        thisRoundResults.Add(newResult);
                    }
                }
            }

            lastRoundResults = thisRoundResults;
        }

        return allResults.Sum().ToString();
    }

    private static int GetOutput(int input, string instruction)
    {
        int result = input;

        if (instruction == "oct")
        {
            result = int.Parse(Convert.ToString(input, 8));
        }
        else if (instruction == "bksp")
        {
            result = input / 10;
        }
        else if (instruction.StartsWith("/"))
        {
            result = input / int.Parse(instruction[1..]);
        }
        else if (instruction.StartsWith("*"))
        {
            result = input * int.Parse(instruction[1..]);
        }
        else if (instruction.Contains("->"))
        {
            string current = input.ToString();
            string[] parts = instruction.Split("->", StringSplitOptions.RemoveEmptyEntries);
            current = current.Replace(parts[0], parts[1]);
            result = int.Parse(current);
        }
        else
        {
            // It's just a number
            result = (input * 10) + int.Parse(instruction);
        }

        if (result > 9999)
        {
            return input;
        }

        return result;
    }

    private static string[] ParseInstructions(string input)
    {
        return input.Split(['[', ']', ' '], StringSplitOptions.RemoveEmptyEntries);
    }
}
