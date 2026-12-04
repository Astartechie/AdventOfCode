namespace AdventOfCode.Year2026.Tests;

[TestClass]
public class Day04Tests
{
    [TestMethod]
    [DataRow("rgbrgbrgbr", "3")]
    [DataRow("o??v???y", "5")]
    [DataRow("??bg?v??", "4")]
    [DataRow("??b?????", "1")]
    [DataRow("???", "1")]
    public void FirstChallenge_Should_ReturnExpectedOutput(string input, string expectedOutput)
    {
        // Arrange
        var puzzle = new Day04();

        // Act
        var output = puzzle.FirstChallenge(input);

        // Assert
        Assert.AreEqual(expectedOutput, output);
    }


    [TestMethod]
    [DataRow("rro???g?g?????r???????g???yy?v?o???vb?g???y??v?or????r?o????????r??v?r", "16")]
    public void SecondChallenge_Should_ReturnExpectedOutput(string input, string expectedOutput)
    {
        // Arrange
        var puzzle = new Day04();

        // Act
        var output = puzzle.SecondChallenge(input);

        // Assert
        Assert.AreEqual(expectedOutput, output);
    }

}