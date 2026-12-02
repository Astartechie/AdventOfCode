namespace AdventOfCode.Year2015.Tests;

[TestClass]
public class Day01Tests
{
    [TestMethod]
    [DataRow("(())", "0")]
    [DataRow("()()", "0")]
    [DataRow("(((", "3")]
    [DataRow("(()(()(", "3")]
    [DataRow("())", "-1")]
    [DataRow("))(", "-1")]
    [DataRow(")))", "-3")]
    [DataRow(")())())", "-3")]
    public void FirstChallenge_Should_ReturnExpectedOutput(string input, string expectedOutput)
    {
        // Arrange
        var puzzle = new Day01();

        // Act
        var output = puzzle.FirstChallenge(input);

        // Assert
        Assert.AreEqual(expectedOutput, output);
    }

    [TestMethod]
    [DataRow(")", "1")]
    [DataRow("()())", "5")]
    public void SecondChallenge_Should_ReturnExpectedOutput(string input, string expectedOutput)
    {
        // Arrange
        var puzzle = new Day01();

        // Act
        var output = puzzle.SecondChallenge(input);

        // Assert
        Assert.AreEqual(expectedOutput, output);
    }
}