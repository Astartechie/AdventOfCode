using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode.Year2015.Tests;

[TestClass]
public class Day04Tests
{
    [TestMethod]
    [DataRow("abcdef", "609043")]
    [DataRow("pqrstuv", "1048970")]
    public void FirstChallenge_Should_ReturnExpectedOutput(string input, string expectedOutput)
    {
        // Arrange
        var puzzle = new Day04();

        // Act
        var output = puzzle.FirstChallenge(input);

        // Assert
        Assert.AreEqual(expectedOutput, output);
    }
}
