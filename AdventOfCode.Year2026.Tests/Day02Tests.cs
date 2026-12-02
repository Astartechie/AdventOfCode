using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode.Year2026.Tests;

[TestClass]
public class Day02Tests
{
    [TestMethod]
    [DataRow("obbvb", "16")]
    [DataRow("roygbv","11")]
    [DataRow("vvvvvv", "35")]
    public void FirstChallenge_Should_ReturnExpectedOutput(string input, string expectedOutput)
    {
        // Arrange
        var puzzle = new Day02();

        // Act
        var output = puzzle.FirstChallenge(input);

        // Assert
        Assert.AreEqual(expectedOutput, output);
    }

    [TestMethod]
    [DataRow("rybryb", "32")]
    [DataRow("vrvbvg", "33")]
    [DataRow("groovyyoyo", "55")]
    [DataRow("roygbvroygbvroygbv", "103")]
    public void SecondChallenge_Should_ReturnExpectedOutput(string input, string expectedOutput)
    {
        // Arrange
        var puzzle = new Day02();

        // Act
        var output = puzzle.SecondChallenge(input);

        // Assert
        Assert.AreEqual(expectedOutput, output);
    }

}