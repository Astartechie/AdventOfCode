using AdventOfCode.Common;

namespace AdventOfCode.Year2026;

public class Day03 : IPuzzle
{
    private const char TreeSymbol = '#';

    public string FirstChallenge(string input)
    {
        var squares = 0;
        var table = input.Split(Environment.NewLine);
        for (var y = 0; y < table.Length; y++)
        {
            for (var x = 0; x < table.Length - 1; x++)
            {
                if (!IsTree(table, x, y)) continue;
                if (IsSquare(table, x, y))
                {
                    squares++;
                }
            }
        }

        return squares.ToString();
    }

    public string SecondChallenge(string input)
    {
        var squares = 0;
        var table = input.Split(Environment.NewLine);

        var height = table.Length;
        var width = table[0].Length;

        for (var y = 0; y < height - 1; y++)
        {
            var maxOffsetY = height - y - 1;

            for (var x = 0; x < width - 1; x++)
            {
                if (!IsTree(table, x, y)) continue;

                var maxOffsetX = width - x - 1;
                for (var offsetY = 0; offsetY <= Math.Min(x, maxOffsetY - 1); offsetY++)
                {
                    for (var offsetX = 1; offsetX <= Math.Min(maxOffsetX, maxOffsetY - offsetY); offsetX++)
                    {
                        if (IsTree(table, x + offsetX, y + offsetY)
                            && IsTree(table, x + offsetX - offsetY, y + offsetX + offsetY)
                            && IsTree(table, x - offsetY, y + offsetX)
                           )
                        {
                            squares++;
                        }
                    }
                }
            }
        }

        return squares.ToString();
    }

    private static bool IsSquare(string[] table, int x, int y)
    {
        for (var offset = 1; offset < table.Length - x; offset++)
        {
            if (!IsTree(table, x + offset, y)) continue;
            if (!IsTree(table, x, y + offset)) continue;
            if (!IsTree(table, x + offset, y + offset)) continue;
            return true;
        }

        return false;
    }

    private static bool IsTree(string[] table, int x, int y)
        => x >= 0 && x < table.Length && y >= 0 && y < table.Length && table[y][x] == TreeSymbol;
}