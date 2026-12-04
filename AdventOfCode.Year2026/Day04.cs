using AdventOfCode.Common;

namespace AdventOfCode.Year2026;

public class Day04 : IPuzzle
{
    public string FirstChallenge(string input)
    {
        return input
            .Split(Environment.NewLine)
            .Select(GetMinimumInstruction)
            .Sum(x => x.Length)
            .ToString();
    }

    public string SecondChallenge(string input)
    {
        return GetMinimumInstruction(input.ReplaceLineEndings(string.Empty))
            .Length
            .ToString();
    }

    private static string GetMinimumInstruction(string barcode)
    {
        for (var length = 1; length <= barcode.Length; length++)
        {
            var valid = true;
            var instruction = new char[length];

            for (var index = 0; index < length; index++)
            {
                var known = '?';

                for (var position = index; position < barcode.Length; position += length)
                {
                    var current = barcode[position];

                    if (current == '?')
                        continue;

                    if (known == '?')
                    {
                        known = current;
                    }
                    else if (known != current)
                    {
                        valid = false;
                        break;
                    }
                }

                if (!valid)
                    break;

                instruction[index] = known == '?' ? 'r' : known;
            }

            if (valid)
                return new string(instruction);
        }

        return barcode;
    }
}