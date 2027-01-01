namespace AdventOfCode.Year2026.Day06;

using System;
using System.Collections.Generic;
using System.Linq;
using AdventOfCode;
using AdventOfCode.Helpers;

public class Part02 : ISolution
{
    public string Solve(string[] input)
    {
        bool testMode = input[0] == "TEST";

        if (testMode)
        {
            input = input[1..];
        }

        string requestedLight = testMode ? "7" : "2026";

        Dictionary<string, (int X, int Y)> testCoordinates = GetTestCoordinates(testMode);

        LightGrid lightGrid = new(input);

        Dictionary<string, (int X, int Y)> lightCoordinates = UntangleLightsIntoGrid(lightGrid);

        var targetLightCoordinates = testCoordinates.Keys.ToDictionary(key => key, key => lightCoordinates[key]);

        Func<(int X, int Y), (int X, int Y)>[] transformations = [
            src => (-src.X, src.Y),
            src => (src.X, -src.Y),
            src => (src.Y, src.X),
        ];

        IEnumerable<Func<(int X, int Y), (int X, int Y)>[]> allTransformations = transformations.GetCombinations(0, transformations.Length);

        foreach (Func<(int X, int Y), (int X, int Y)>[] transformationSet in allTransformations)
        {
            // Apply each transformation in the set to the target light coordinates.
            var transformedCoordinates = targetLightCoordinates.ToDictionary(
                kvp => kvp.Key,
                kvp => transformationSet.Aggregate(kvp.Value, (current, transform) => transform(current)));

            // Because there's no guarantee that the top left is at 0,0, we use the first known light to derive offsets
            // then apply these to check the other two.
            string firstLight = testCoordinates.Keys.First();
            (int X, int Y) offset = (X: testCoordinates[firstLight].X - transformedCoordinates[firstLight].X,
                          Y: testCoordinates[firstLight].Y - transformedCoordinates[firstLight].Y);

            // Now test each of the other lights to see if the transformed coordinates plus the offset match the test coordinates.
            bool allMatch = true;
            foreach (KeyValuePair<string, (int X, int Y)> kvp in testCoordinates)
            {
                if (kvp.Key == firstLight)
                {
                    continue;
                }

                (int X, int Y) transformed = transformedCoordinates[kvp.Key];
                (int X, int Y) expected = (X: transformed.X + offset.X, Y: transformed.Y + offset.Y);
                if (expected != kvp.Value)
                {
                    allMatch = false;
                    break;
                }
            }

            if (allMatch)
            {
                // Found a matching transformation set.
                (int X, int Y) requestedLightCoordinates = transformationSet.Aggregate(lightCoordinates[requestedLight], (current, transform) => transform(current));
                (int X, int Y) adjustedRequestedLightCoordinates = (X: requestedLightCoordinates.X + offset.X, Y: requestedLightCoordinates.Y + offset.Y);
                return $"{adjustedRequestedLightCoordinates.X},{adjustedRequestedLightCoordinates.Y}";
            }
        }

        throw new Exception("No matching transformation set found.");
    }

    private static Dictionary<string, (int X, int Y)> UntangleLightsIntoGrid(LightGrid lightGrid)
    {
        Dictionary<string, (int X, int Y)> lightCoordinates = [];

        // Choose the first corner as (0, 0)
        lightCoordinates[lightGrid.Corners[0]] = (0, 0);

        // Assign coordinates to the remaining corners based on their distances from the first corner.
        string[] remainingCorners = [..lightGrid.Corners[1..].OrderBy(x => lightGrid.LightDistancesFromCorners[lightGrid.Corners[0]][x])];

        int gridSize = lightGrid.LightDistancesFromCorners[lightGrid.Corners[0]][remainingCorners[0]];
        lightCoordinates[remainingCorners[0]] = (gridSize, 0);
        lightCoordinates[remainingCorners[1]] = (0, gridSize);
        lightCoordinates[remainingCorners[2]] = (gridSize, gridSize);

        string topLeft = lightGrid.Corners[0];
        string topRight = remainingCorners[0];

        // Assign co-ordinates to the remaining lights based on their distances from the corners.
        foreach (string light in lightGrid.Grid.Keys.Except(lightGrid.Corners))
        {
            int y = (lightGrid.LightDistancesFromCorners[topLeft][light] + lightGrid.LightDistancesFromCorners[topRight][light] - gridSize) / 2;
            int x = lightGrid.LightDistancesFromCorners[topLeft][light] - y;
            lightCoordinates[light] = (x, y);
        }

        return lightCoordinates;
    }

    private static Dictionary<string, (int X, int Y)> GetTestCoordinates(bool testMode)
    {
        if (testMode)
        {
            return new()
            {
                { "1", (11, 20) },
                { "2", (10, 22) },
                { "3", (12, 20) },
            };
        }

        return new()
        {
            { "1", (47, 30) },
            { "2", (29, 59) },
            { "3", (56, 35) },
        };
    }
}
