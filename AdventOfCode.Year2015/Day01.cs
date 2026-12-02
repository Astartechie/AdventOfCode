using AdventOfCode.Common;

namespace AdventOfCode.Year2015;

public class Day01 : IPuzzle
{
    public string FirstChallenge(string input)
    {
        var floor = input.Sum(ParseCharacter);
        return floor.ToString();
    }

    public string SecondChallenge(string input)
    {
        var currentFloor = 0;
        var currentCharacter = 0;
        foreach (var character in input)
        {
            currentCharacter++;
            currentFloor += ParseCharacter(character);
            if (currentFloor == -1)
            {
                break;
            }
        }

        return currentCharacter.ToString();
    }

    private static int ParseCharacter(char input)
        => input switch
        {
            ')' => -1,
            '(' => 1,
            _ => 0
        };
}