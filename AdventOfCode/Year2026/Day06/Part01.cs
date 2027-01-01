namespace AdventOfCode.Year2026.Day06;

using System.Diagnostics;
using System.Linq;
using AdventOfCode;

public class Part01 : ISolution
{
    public string Solve(string[] input)
    {
        LightGrid lightGrid = new(input);

        string[] centres = [..lightGrid.LightDistancesFromCorners[lightGrid.Corners[0]].Where(x => lightGrid.LightDistancesFromCorners[lightGrid.Corners[1]][x.Key] == x.Value && lightGrid.LightDistancesFromCorners[lightGrid.Corners[2]][x.Key] == x.Value && lightGrid.LightDistancesFromCorners[lightGrid.Corners[3]][x.Key] == x.Value).Select(x => x.Key)];

        Debug.Assert(centres.Length == 1);

        return centres[0];
    }
}
