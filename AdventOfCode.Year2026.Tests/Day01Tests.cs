using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode.Year2026.Tests;

[TestClass]
public class Day01Tests
{
    [TestMethod]
    public void FirstChallenge_Should_ReturnExpectedOutput()
    {
        // Arrange
        var puzzle = new Day01();

        // Act
        var output = puzzle.FirstChallenge(string.Join(Environment.NewLine, Input));

        // Assert
        Assert.AreEqual("186276", output);
    }

    [TestMethod]
    public void SecondChallenge_Should_ReturnExpectedOutput()
    {
        // Arrange
        var puzzle = new Day01();

        // Act
        var output = puzzle.SecondChallenge(string.Join(Environment.NewLine, Input));

        // Assert
        Assert.AreEqual("193050", output);
    }

    private static readonly int[] Input = [57,57,55,57,76,78,57,45,43,78,43,76,43,78,57,45,57,76,43,43,76];
}