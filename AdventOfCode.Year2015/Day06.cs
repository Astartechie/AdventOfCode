using System.Text.RegularExpressions;
using AdventOfCode.Common;

namespace AdventOfCode.Year2015;

public class Day06 : IPuzzle
{
    private static readonly Regex InstructionFormat = new("([a-z ]+) ([0-9]{1,3}),([0-9]{1,3}) through ([0-9]{1,3}),([0-9]{1,3})", RegexOptions.Compiled);

    public string FirstChallenge(string input)
    {
        var lights = new bool[1000, 1000];

        var instructions = input.Split(Environment.NewLine)
            .Select(ParseInstruction);

        foreach (var instruction in instructions)
        {
            for (var y = instruction.Lights.FirstCorner.Y; y <= instruction.Lights.SecondCorner.Y; y++)
            {
                for (var x = instruction.Lights.FirstCorner.X; x <= instruction.Lights.SecondCorner.X; x++)
                {
                    lights[x, y] = instruction.Operation switch
                    {
                        Operation.On => true,
                        Operation.Off => false,
                        Operation.Toggle => !lights[x, y],
                        _ => lights[x, y]
                    };
                }
            }
        }

        return lights.Cast<bool>().Count(x => x).ToString();
    }

    public string SecondChallenge(string input)
    {
        var lights = new int[1000, 1000];

        var instructions = input.Split(Environment.NewLine)
            .Select(ParseInstruction);

        foreach (var instruction in instructions)
        {
            for (var y = instruction.Lights.FirstCorner.Y; y <= instruction.Lights.SecondCorner.Y; y++)
            {
                for (var x = instruction.Lights.FirstCorner.X; x <= instruction.Lights.SecondCorner.X; x++)
                {
                    lights[x, y] += instruction.Operation switch
                    {
                        Operation.On => 1,
                        Operation.Off => -1,
                        Operation.Toggle => 2,
                        _ => 0
                    };

                    if (lights[x, y] < 0)
                    {
                        lights[x, y] = 0;
                    }
                }
            }
        }

        return lights.Cast<int>().Sum().ToString();
    }

    private Instruction ParseInstruction(string input)
    {
        var groups = InstructionFormat.Match(input).Groups;

        return new Instruction(
            ParseOperation(groups[1].Value),
            new Rectangle(
                ParsePosition(groups[2].Value, groups[3].Value),
                ParsePosition(groups[4].Value, groups[5].Value)
            ));
    }

    private Operation ParseOperation(string input)
        => input switch
        {
            "turn off" => Operation.Off,
            "turn on" => Operation.On,
            "toggle" => Operation.Toggle
        };

    private Position ParsePosition(string x, string y)
        => new(int.Parse(x), int.Parse(y));

    private enum Operation
    {
        Off,
        On,
        Toggle
    }

    private record Position(int X, int Y);

    private record Rectangle(Position FirstCorner, Position SecondCorner);

    private record Instruction(Operation Operation, Rectangle Lights);
}