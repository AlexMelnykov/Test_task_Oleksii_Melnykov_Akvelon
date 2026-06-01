using System.Text;

namespace Akvelon_Coding_Task_FizzBuzz;

public static class FizzBuzzDetector
{
    private const int _minimumInputLength = 7;
    private const int _maximumInputLength = 100;
    private const string _fizz = "Fizz";
    private const string _buzz = "Buzz";

    public static FizzBuzzResult GetOverlappings(string? input)
    {
        
        if (input is null)
            return new FizzBuzzResult("Input string cannot be null");

        if (input.Length < _minimumInputLength || input.Length > _maximumInputLength)
            return new FizzBuzzResult("Input string length must be between 7 and 100");

        var result = new StringBuilder(input.Length);
        var wordIndex = 0;
        var coincidenceCount = 0;
        var i = 0;

        while (i < input.Length)
        {
            if (char.IsWhiteSpace(input[i]))
            {
                result.Append(input[i]);
                i++;
                continue;
            }

            var start = i;
            var containsAlphanumeric = false;

            while (i < input.Length && !char.IsWhiteSpace(input[i]))
            {
                if (IsAlphanumeric(input[i]))
                {
                    containsAlphanumeric = true;
                }

                i++;
            }

            var currentWord = input.Substring(start, i - start);

            if (!containsAlphanumeric)
            {
                result.Append(currentWord);
                continue;
            }

            wordIndex++;

            var isFizz = wordIndex % 3 == 0;
            var isBuzz = wordIndex % 5 == 0;

            if (isFizz && isBuzz)
            {
                result.Append(_fizz);
                result.Append(_buzz);
                coincidenceCount++;
            }
            else if (isFizz)
            {
                result.Append(_fizz);
                coincidenceCount++;
            }
            else if (isBuzz)
            {
                result.Append(_buzz);
                coincidenceCount++;
            }
            else
            {
                result.Append(currentWord);
            }
        }
        return new FizzBuzzResult(result.ToString(), coincidenceCount);
    }

    private static bool IsAlphanumeric(char symbol)
    {
        return symbol is >= 'A' and <= 'Z' 
            or >= 'a' and <= 'z' 
            or >= '0' and <= '9';
    }
    
}



