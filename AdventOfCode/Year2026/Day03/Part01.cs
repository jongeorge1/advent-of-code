namespace AdventOfCode.Year2026.Day03;

using AdventOfCode;

public class Part01 : ISolution
{
    public string Solve(string[] input)
    {
        int totalSquares = 0;

        for (int y = 0; y < input.Length - 1; y++)
        {
            for (int x = 0; x < input[y].Length - 1; x++)
            {
                totalSquares += CountSquaresFromTopLeft(input, (x, y));
            }
        }

        return totalSquares.ToString();
    }

    private static int CountSquaresFromTopLeft(string[] input, (int X, int Y) topLeft)
    {
        int totalSquares = 0;
        for (int size = 1; size < input.Length - topLeft.Y && size < input[topLeft.Y].Length - topLeft.X; size++)
        {
            if (IsSquare(input, topLeft, size))
            {
                totalSquares++;
            }
        }

        return totalSquares;
    }

    private static bool IsSquare(string[] input, (int X, int Y) topLeft, int size)
    {
        return input[topLeft.Y][topLeft.X] == '#' &&
               input[topLeft.Y][topLeft.X + size] == '#' &&
               input[topLeft.Y + size][topLeft.X] == '#' &&
               input[topLeft.Y + size][topLeft.X + size] == '#';
    }
}
