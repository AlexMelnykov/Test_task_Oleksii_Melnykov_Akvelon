namespace Akvelon_Coding_Task_FizzBuzz;

public sealed class FizzBuzzResult
{
    public FizzBuzzResult(string outputString, int numberOfCoincidences)
    {
        OutputString = outputString;
        NumberOfCoincidences = numberOfCoincidences;
    }
    
    public FizzBuzzResult(string error)
    {
        Error = error;
    }

    public string? OutputString { get; init; } = null;
    public int? NumberOfCoincidences { get; init; } = null;

    public string? Error { get; init; } =  null;
    
}