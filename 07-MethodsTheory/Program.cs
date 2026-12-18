namespace _07_MethodsTheory;

class Program
{
    static void Main(string[] args)
    {
        /*
         * Methods
         *
         * A method is a block of code that performs a specific task.
         * Methods allow us to reuse code and organize our programs.
         *
         * Method Syntax:
         *
         * Access Modifier:
         * Determines the visibility and accessibility of a method
         * or variable from other classes.
         *
         * Return Type:
         * Specifies the data type of the value returned by the method.
         * If the method does not return a value, we use void.
         *
         * Method Name:
         * Identifies the method and is case-sensitive.
         * In C#, method names follow the PascalCase convention.
         *
         * Parameter List:
         * Parameters are enclosed in parentheses and are used
         * to pass data to a method.
         * The parameter list defines the type, order, and number
         * of parameters.
         * A method can have zero or more parameters.
         *
         * Method Body:
         * Contains the instructions required to perform
         * a specific task.
         */
        int numOne = 1;
        int numTwo = 2;
        
        Console.WriteLine($"{numOne} + {numTwo}: {Sum(numOne,numTwo)}");
    }
    public static int Sum(int number1, int number2)
    {
        int result = number1 + number2;
        return result;
    }
}