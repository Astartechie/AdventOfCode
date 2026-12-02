using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode.Year2015.Tests;

[TestClass]
public class Day05Tests
{
    [TestMethod]
    [DataRow("ugknbfddgicrmopn", "1")]
    [DataRow("jchzalrnumimnmhp", "0")]
    public void FirstChallenge_Should_ReturnExpectedOutput(string input, string expectedOutput)
    {
        // Arrange
        var puzzle = new Day05();

        // Act
        var output = puzzle.FirstChallenge(input);

        // Assert
        Assert.AreEqual(expectedOutput, output);
    }

    [TestMethod]
    [DataRow("qjhvhtzxzqqjkmpb", "1")]
    [DataRow("xxyxx", "1")]
    [DataRow("uurcxstgmygtbstg", "0")]
    [DataRow("ieodomkazucvgmuy", "0")]
    public void SecondChallenge_Should_ReturnExpectedOutput(string input, string expectedOutput)
    {
        // Arrange
        var puzzle = new Day05();

        // Act
        var output = puzzle.SecondChallenge(input);

        // Assert
        Assert.AreEqual(expectedOutput, output);
    }
}
