namespace _12_Operators;

class Program
{
    static void Main(string[] args)
    {
        /*
         * Unary_Operators
         *
         * Unary operators operate on a single operand.
         *
         * +  Unary plus
         * -  Unary minus
         * ++ Increment 
         * -- Decrement
         * !  Logical NOT
         * ~  Bitwise complement
         */

        int numOne = 5, numTwo = 2;
        int numThree;

        // ---- Unary Operator ----
        
        // Minus (-)
        numThree = -numOne;
        Console.WriteLine($"\n>> The negative value of numOne {numOne} is: {numThree}");
        
        // Logical NOT (!)
        bool sunExists = true;
        Console.WriteLine("\n>> Does the Sun exist? {0}", sunExists);
        Console.WriteLine(">> Does the Sun not exist? {0}", !sunExists);
        
        // Increment (++)
        int num = 0;
        num++;
        
        Console.WriteLine($"\n>> The value of the variable num is: {num}");
        Console.WriteLine($">> The value of the variable num is: {num++}");
        Console.WriteLine($">> The value of the variable num is: {num}");
        
        // Decrement (--)
        num--;
        
        Console.WriteLine($"\n>> The value of the variable num is: {num}");
        Console.WriteLine($">> The value of the variable num is: {--num}");
        Console.WriteLine($">> The value of the variable num is: {num}");
        
        Console.ReadKey();
    }
}