namespace AdventOfCode.Year2026.Day03;

using System;
using AdventOfCode;

public class Part02 : ISolution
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
        if (input[topLeft.Y][topLeft.X] != '#')
        {
            return 0;
        }

        int totalSquares = 0;
        for (int y = topLeft.Y; y < input.Length; ++y)
        {
            for (int x = topLeft.X + 1; x < input[y].Length; ++x)
            {
                if (input[y][x] == '#' && IsSquare(input, topLeft, (x, y)))
                {
                    totalSquares++;
                }
            }
        }

        return totalSquares;
    }

    private static bool IsSquare(string[] input, (int X, int Y) topLeft, (int X, int Y) topRight)
    {
        int yOffset = topRight.Y - topLeft.Y;
        int xOffset = topRight.X - topLeft.X;
        (int X, int Y) bottomLeft = (topLeft.X - yOffset, topLeft.Y + xOffset);
        (int X, int Y) bottomRight = (topRight.X - yOffset, topRight.Y + xOffset);

        if (IsValidCoordinate(input, bottomLeft) && IsValidCoordinate(input, bottomRight) &&
               input[bottomLeft.Y][bottomLeft.X] == '#' && input[bottomRight.Y][bottomRight.X] == '#')
        {
            return true;
        }

        return false;
    }

    private static bool IsValidCoordinate(string[] input, (int X, int Y) coordinate)
    {
        return coordinate.Y >= 0 && coordinate.Y < input.Length &&
               coordinate.X >= 0 && coordinate.X < input[coordinate.Y].Length;
    }
}
