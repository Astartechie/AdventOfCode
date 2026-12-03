using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode.Year2026.Tests;

[TestClass]
public class Day03Tests
{
    [TestMethod]
    [DataRow("#...#\r\n.....\r\n.....\r\n.....\r\n#...#", "1")]
    [DataRow(".#..#\r\n.....\r\n.....\r\n.#..#\r\n.....", "1")]
    [DataRow(".....\r\n.....\r\n.##..\r\n.##..\r\n.....", "1")]
    [DataRow("#.###\r\n.##.#\r\n##.##\r\n.#.#.\r\n.##.#", "1")]
    public void FirstChallenge_Should_ReturnExpectedOutput(string input, string expectedOutput)
    {
        // Arrange
        var puzzle = new Day03();

        // Act
        var output = puzzle.FirstChallenge(input);

        // Assert
        Assert.AreEqual(expectedOutput, output);
    }

    [TestMethod]
    [DataRow("#...#\r\n.....\r\n.....\r\n.....\r\n#...#", "1")]
    [DataRow(".#...\r\n....#\r\n.....\r\n#....\r\n...#.", "1")]
    [DataRow("..#..\r\n.....\r\n#...#\r\n.....\r\n..#..", "1")]
    [DataRow("..#....\r\n....#..\r\n.#....#\r\n...#...\r\n#....#.\r\n..#....\r\n....#..", "6")]
    public void SecondChallenge_Should_ReturnExpectedOutput(string input, string expectedOutput)
    {
        // Arrange
        var puzzle = new Day03();

        // Act
        var output = puzzle.SecondChallenge(input);

        // Assert
        Assert.AreEqual(expectedOutput, output);
    }

}
