using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode.Year2015.Tests;

[TestClass]
public class Day03Tests
{
    [TestMethod]
    [DataRow(">", "2")]
    [DataRow("^>v<", "4")]
    [DataRow("^v^v^v^v^v", "2")]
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
    [DataRow("^v", "3")]
    [DataRow("^>v<", "3")]
    [DataRow("^v^v^v^v^v", "11")]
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
