namespace _11_TryCatchAndFinally;

class Program
{
    static void Main(string[] args)
    {
        /*
         * Exception_Handling
         *
         * Exception handling allows us to handle runtime exceptions.
         *
         * try:
         * Contains the code that may throw an exception.
         *
         * catch:
         * Handles an exception thrown inside the try block.
         *
         * finally:
         * Executes whether an exception occurs or not,
         * under normal execution.
         *
         * int.Parse():
         * Converts a string into an integer.
         *
         * FormatException:
         * Occurs when the input has an invalid format.
         *
         * OverflowException:
         * Occurs when a value exceeds the range of the data type.
         */
        
        /*
         * Null-Coalescing Operator (??)
         *
         * The ?? operator provides a default value when
         * the left-hand operand is null.
         *
         * If the left-hand operand is not null,
         * its value is used.
         *
         * Syntax:
         * variable ?? defaultValue
         */
        
        Console.Write("Please enter one number between 1 and 100: ");
        string input = Console.ReadLine();

        try
        {
            int parsedInput = int.Parse(input ?? "0");
            Console.WriteLine($"Your answer is {parsedInput}");
        }
        catch (FormatException)
        {
            Console.WriteLine("The input was not a number.");
        }
        catch (OverflowException)
        {
            Console.WriteLine("The input was out of range.");
        }
        catch (ArgumentNullException)
        {
            Console.WriteLine("The input was null.");
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            Console.WriteLine("An unexpected error occurred.");
        }
        finally
        {
            Console.WriteLine("Press any key to exit.");
        }

        Console.ReadKey();



    }
}