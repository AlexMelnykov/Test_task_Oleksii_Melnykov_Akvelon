namespace Akvelon_Coding_Task_FizzBuzz.UnitTests;

public class FizzBuzzDetectorTests
{
    [Fact]
    public void GetOverlappings_WithExampleInput_ReturnsExpectedOutputAndCount()
    {
        var input =
            "Mary had a little lamb Little lamb, little lamb Mary had a little lamb It's fleece was white as snow";

        var expectedOutput =
            "Mary had Fizz little Buzz Fizz lamb, little Fizz Buzz had Fizz little lamb FizzBuzz fleece was Fizz as Buzz";


        var result = FizzBuzzDetector.GetOverlappings(input);

        Assert.Equal(expectedOutput, result.OutputString);
        Assert.Equal(9, result.NumberOfCoincidences);
        Assert.Null(result.Error);
    }


    [Fact]
    public void GetOverlappings_WithNullInput_ReturnsError()
    {
        var result = FizzBuzzDetector.GetOverlappings(null);

        Assert.Equal("Input string cannot be null", result.Error);
        Assert.Null(result.OutputString);
        Assert.Null(result.NumberOfCoincidences);
    }

    [Fact]
    public void GetOverlappings_WithTooShortInput_ReturnsError()
    {
        var result = FizzBuzzDetector.GetOverlappings("short");

        Assert.Equal("Input string length must be between 7 and 100", result.Error);
    }

    [Fact]
    public void GetOverlappings_WithTooLongInput_ReturnsError()
    {
        var input = new string('a', 101);

        var result = FizzBuzzDetector.GetOverlappings(input);

        Assert.Equal("Input string length must be between 7 and 100", result.Error);
    }

    [Fact]
    public void GetOverlappings_WithOnlySpecialSymbols_DoesNotCountThemAsWords()
    {
        var input = "!!! ??? word1 word2 word3";

        var result = FizzBuzzDetector.GetOverlappings(input);

        Assert.Equal("!!! ??? word1 word2 Fizz", result.OutputString);
        Assert.Equal(1, result.NumberOfCoincidences);
    }

    [Fact]
    public void GetOverlappings_PreservesWhitespaceAndNewLines()
    {
        var input = "one  two\nthree\tfour five";

        var result = FizzBuzzDetector.GetOverlappings(input);

        Assert.Equal("one  two\nFizz\tfour Buzz", result.OutputString);
        Assert.Equal(2, result.NumberOfCoincidences);
    }

    [Fact]
    public void GetOverlappings_WithFifteenthWord_ReplacesWithFizzBuzz()
    {
        var input = "one two three four five six seven eight nine ten eleven twelve thirteen fourteen fifteen";

        var result = FizzBuzzDetector.GetOverlappings(input);

        Assert.Equal(
            "one two Fizz four Buzz Fizz seven eight Fizz Buzz eleven Fizz thirteen fourteen FizzBuzz",
            result.OutputString);
        Assert.Equal(7, result.NumberOfCoincidences);
    }
}