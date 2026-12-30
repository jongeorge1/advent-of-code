namespace AdventOfCode.Year2026.Day06;

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using AdventOfCode;

public class Part01 : ISolution
{
    public string Solve(string[] input)
    {
        Dictionary<string, HashSet<string>> grid = ParseInput(input);

        // Find the corners
        string[] corners = [..grid.Where(x => x.Value.Count == 2).Select(x => x.Key)];

        Debug.Assert(corners.Length == 4);

        // Now, for each corner we need to find the distance of every light from that corner.
        // The light that's equidistant from all corners will be the center.
        Dictionary<string, int>[] distances = [..corners.Select(corner => FindAllDistances(corner, grid))];

        string[] centres = [..distances[0].Where(x => distances[1][x.Key] == x.Value && distances[2][x.Key] == x.Value && distances[3][x.Key] == x.Value).Select(x => x.Key)];

        Debug.Assert(centres.Length == 1);

        return centres[0];
    }

    private static Dictionary<string, int> FindAllDistances(string start, Dictionary<string, HashSet<string>> grid)
    {
        // BFS from the corner to all other lights.
        Dictionary<string, int> distances = [];
        Queue<string> queue = [];
        queue.Enqueue(start);
        distances[start] = 0;

        while (queue.Count > 0)
        {
            string current = queue.Dequeue();
            int currentDistance = distances[current];

            if (grid.TryGetValue(current, out HashSet<string>? neighbors))
            {
                foreach (string neighbor in neighbors)
                {
                    if (!distances.ContainsKey(neighbor))
                    {
                        distances[neighbor] = currentDistance + 1;
                        queue.Enqueue(neighbor);
                    }
                }
            }
        }

        return distances;
    }

    private static Dictionary<string, HashSet<string>> ParseInput(string[] input)
    {
        Dictionary<string, HashSet<string>> grid = [];

        foreach (string line in input)
        {
            string[] components = line.Split('-', StringSplitOptions.RemoveEmptyEntries);
            Debug.Assert(components.Length == 2);

            string[] destinations = components[1].Split(',', StringSplitOptions.RemoveEmptyEntries);
            foreach (string destination in destinations)
            {
                AddLink(grid, components[0], destination);
                AddLink(grid, destination, components[0]);
            }
        }

        return grid;
    }

    private static void AddLink(Dictionary<string, HashSet<string>> grid, string from, string to)
    {
        if (!grid.TryGetValue(from, out HashSet<string>? set))
        {
            set = [];
            grid[from] = set;
        }

        set.Add(to);
    }
}
