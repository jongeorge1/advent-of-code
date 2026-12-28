namespace AdventOfCode.Year2026.Day02;

using System;
using System.Collections.Generic;
using System.Linq;
using AdventOfCode;

public class Part02 : ISolution
{
    public string Solve(string[] input)
    {
        const string order = "rvbgyo";
        const string map = "roygbv";

        Dictionary<(char, char), int> transitions = new()
        {
            { ('r', 'r'), 6 },
            { ('r', 'v'), 5 },
            { ('r', 'b'), 4 },
            { ('r', 'g'), 3 },
            { ('r', 'y'), 2 },
            { ('r', 'o'), 1 },
            { ('v', 'v'), 6 },
            { ('v', 'b'), 5 },
            { ('v', 'g'), 4 },
            { ('v', 'y'), 3 },
            { ('v', 'o'), 2 },
            { ('b', 'b'), 6 },
            { ('b', 'g'), 5 },
            { ('b', 'y'), 4 },
            { ('b', 'o'), 3 },
            { ('g', 'g'), 6 },
            { ('g', 'y'), 5 },
            { ('g', 'o'), 4 },
            { ('y', 'y'), 6 },
            { ('y', 'o'), 5 },
            { ('o', 'o'), 6 },
        };

        char current = 'r';
        int distance = 0;

        char[] optimizedRoute = input[0].OrderBy(c => order.IndexOf(c)).ToArray();

        foreach (char next in optimizedRoute)
        {
            distance += transitions[(current, next)];
            current = next;
        }

        return distance.ToString();
    }
}
