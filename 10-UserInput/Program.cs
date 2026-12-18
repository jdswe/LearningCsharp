namespace _10_UserInput;

class Program
{
    static void Main(string[] args)
    {
        /*
         * UserInput
         *
         * User input allows us to receive data from the user
         * through the console.
         *
         * Console.Read():
         * Reads the next character and returns its numeric code.
         *
         * Console.ReadLine():
         * Reads an entire line of text and returns a string.
         *
         * Console.ReadKey():
         * Reads a single key pressed by the user.
         */
        
        Console.Write("Enter an integer: ");
        int numOne = int.Parse(Console.ReadLine());
        
        Console.Write("Enter an integer: ");
        int numTwo = int.Parse(Console.ReadLine());
        
        Console.WriteLine($"\n{numOne} + {numTwo} = {Add(numOne, numTwo)}");
        
        Console.WriteLine("\n-----------------------\n");
        
        Console.WriteLine(Greeting());
    }

    public static int Add(int a, int b)
    {
        return a + b;
    }
    
    public static string Greeting()
    {
        Console.Write("\nHi, please enter your name: ");
        string? name = Console.ReadLine().ToUpper();
        
        string greeting = $"\n-- Hello {name} Welcome to Colombia! --";
        return greeting;
    }
}