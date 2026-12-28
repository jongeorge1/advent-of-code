namespace AdventOfCode.Year2026.Day02;

using System.Collections.Generic;
using AdventOfCode;

public class Part01 : ISolution
{
    public string Solve(string[] input)
    {
        const string map = "roygbv";
        Dictionary<(char, char), int> transitions = BuildTransitions(map);

        char current = 'r';
        int distance = 0;

        foreach (char next in input[0])
        {
            distance += transitions[(current, next)];
            current = next;
        }

        return distance.ToString();
    }

    private static Dictionary<(char Start, char End), int> BuildTransitions(string map)
    {
        Dictionary<(char Start, char End), int> transitions = new();
        string doubleMap = map + map;

        for (int start = 0; start < map.Length; ++start)
        {
            char startChar = map[start];

            transitions[(startChar, startChar)] = map.Length;

            foreach (char endChar in map)
            {
                if (startChar != endChar)
                {
                    int distance = doubleMap.IndexOf(endChar, start) - start;
                    transitions[(startChar, endChar)] = distance;
                }
            }
        }

        return transitions;
    }
}
