namespace AdventOfCode.Year2026.Day04;

using System.Linq;
using AdventOfCode;

public class Part02 : ISolution
{
    public string Solve(string[] input)
    {
        string bigBarcode = string.Concat(input);
        return MinimumInstructionsToPrint(bigBarcode).ToString();
    }

    private static int MinimumInstructionsToPrint(string barcode)
    {
        for (int chunkSize = 1; chunkSize < barcode.Length; ++chunkSize)
        {
            if (CanPrint(barcode, chunkSize))
            {
                return chunkSize;
            }
        }

        return barcode.Length;
    }

    private static bool CanPrint(string barcode, int chunkSize)
    {
        char[][] chunks = [.. barcode.Chunk(chunkSize)];

        // Use the first chunk as the instruction we'd need to match.
        char[] instruction = chunks[0];

        // Now go through the remaining chunks and see if they match. If the chunk has a character where
        // the instruction has a ?, we update the instruction.
        for (int i = 1; i < chunks.Length; ++i)
        {
            for (int j = 0; j < chunkSize && j < chunks[i].Length; ++j)
            {
                if (instruction[j] == '?' && chunks[i][j] != '?')
                {
                    instruction[j] = chunks[i][j];
                }
                else if (instruction[j] != '?' && chunks[i][j] != '?' && instruction[j] != chunks[i][j])
                {
                    return false;
                }
            }
        }

        return true;
    }
}
