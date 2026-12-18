namespace _09_MethodsWithReturnAndParameters;

class Program
{
    static void Main(string[] args)
    {
        int num1 = 2;
        int num2 = 2;

        double numD1 = 15;
        double numD2 = 20;

        Console.WriteLine($"{num1} + {num2} = {Addition(num1, num2)}");
        Console.WriteLine($"{num1} - {num2} = {Subtraction(num1, num2)}");
        Console.WriteLine($"{num1} * {num2} = {Multiplication(num1, num2)}");
        Console.WriteLine($"{numD1} / {numD2} = {Division(numD1, numD2)}");
        Console.WriteLine($"{num1} % {num2} = {Remainder(num1, num2)}");
    }

    public static int Addition(int a, int b)
    {
        return a + b;
    }

    public static int Subtraction(int a, int b)
    {
        return a - b;
    }

    public static int Multiplication(int a, int b)
    {
        return a * b;
    }

    public static double Division(double a, double b)
    {
        return a / b;
    }

    public static int Remainder(int a, int b)
    {
        return a % b;
    }
}