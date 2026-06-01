namespace Akvelon_Coding_Task_FizzBuzz;

class Program
{
    static void Main(string[] args)
    {

        var input =
            "Mary had a little lamb\n" +
            "Little lamb, little lamb\n" +
            "Mary had a little lamb\n" +
            "It's fleece was white as snow";
        
        var result = FizzBuzzDetector.GetOverlappings(input);
        Console.WriteLine(result.OutputString);
        Console.WriteLine(result.NumberOfCoincidences);
    }
}