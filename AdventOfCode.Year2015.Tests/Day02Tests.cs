namespace AdventOfCode.Year2015.Tests;

[TestClass]
public class Day02Tests
{
    [TestMethod]
    [DataRow("2x3x4", "58")]
    [DataRow("1x1x10", "43")]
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
    [DataRow("2x3x4", "34")]
    [DataRow("1x1x10", "14")]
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