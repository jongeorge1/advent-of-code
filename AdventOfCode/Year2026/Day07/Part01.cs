namespace AdventOfCode.Year2026.Day07;

using System.Collections.Generic;
using AdventOfCode;

public class Part01 : ISolution
{
    public string Solve(string[] input)
    {
        // We won't parse the instructions up front because we won't necessarily need them all.
        // We'll just do a basic split to find out which location each line identifies.
        Dictionary<string, string> locations = new();
        foreach (string line in input)
        {
            string[] parts = line.Split(' ');
            string location = parts[0];
            locations[location] = line[(location.Length + 4)..];
        }

        Dictionary<string, (int X, int Y)> knownLocations = new();

        (int X, int Y) target = GetLocation("SHOVEL", locations, knownLocations);

        return $"{target.X},{target.Y}";
    }

    private static (int X, int Y) GetLocation(string location, Dictionary<string, string> locations, Dictionary<string, (int X, int Y)> knownLocations)
    {
        if (knownLocations.ContainsKey(location))
        {
            return knownLocations[location];
        }

        string instruction = locations[location];
        string[] parts = instruction.Split(' ', ',');

        (int X, int Y) result;

        if (parts[0] == "at")
        {
            result = (int.Parse(parts[1]), int.Parse(parts[2]));
        }
        else if (parts[2] == "from")
        {
            (int X, int Y) source = GetLocation(parts[3], locations, knownLocations);
            int dx = int.Parse(parts[0]);
            int dy = int.Parse(parts[1]);
            result = (source.X + dx, source.Y + dy);
        }
        else if (parts[0] == "between")
        {
            (int X, int Y) first = GetLocation(parts[1], locations, knownLocations);
            (int X, int Y) second = GetLocation(parts[3], locations, knownLocations);
            result = ((first.X + second.X) / 2, (first.Y + second.Y) / 2);
        }
        else
        {
            throw new System.Exception("Unknown instruction");
        }

        knownLocations[location] = result;
        return result;
    }
}
