namespace _03_DataTypesAndVariables;

class Program
{
    static void Main(string[] args)
    {
        /*
         * Variables:
         * Is  a space that we can use for save something, it's like a container but their value can change with the time
         *
         * Structure:
         * 
         * Element 1: Type
         * Element 2: Name
         * Element 3: Value
         *
         * Examples:
         *
         * int age = 5;
         * float PI = 3,1416;
         * bool windowsIsActive = True;
         * string name = "Jose";
         * char letter = "A";
         */
        
        
        // DataTypes: int - float - double

        int numberOne = 1;
        int numberTwo = 2;
        int sum = numberOne + numberTwo;

        double dblOne = 3.2;
        double dblTwo = 1.250;
        double sumDbl = dblOne + dblTwo;

     
        //We can sum Doubles with Integers numbers because the number double can contain this value but NOT int + double
        double sumMix = dblOne + numberOne;
        // int sumI = numberOne + dblOne; We need to use casting - parsing

        float numberFOne = 2.1f; // We need to add 'f' at the end of the number.
        float numberFTwo = 2.3f; // We need to add 'f' at the end of the number.
        float sumF = numberFOne + numberFTwo;
        
        Console.WriteLine("--- Numbers - Int ---\n");
        Console.WriteLine(numberOne);
        Console.WriteLine(numberTwo);

        Console.WriteLine("\n--- Example  Int Operation ---\n");
        Console.WriteLine(numberOne+ " + " + numberTwo + " = " + sum);
        
        Console.WriteLine("\n--- Numbers - Double ---\n");
        Console.WriteLine(dblOne);
        Console.WriteLine(dblTwo);

        Console.WriteLine("\n--- Example  Double Operation ---\n");
        Console.WriteLine(dblOne+ " + " + dblTwo + " = " + sumDbl);
        Console.WriteLine("\n" + dblOne+ " + " + numberTwo + " = " + sumMix);
        
        
        Console.WriteLine("\n--- Numbers - float ---\n");
        Console.WriteLine(numberFOne);
        Console.WriteLine(numberFTwo);

        Console.WriteLine("\n--- Example  float Operation ---\n");
        Console.WriteLine(numberFOne+ " + " + numberFTwo + " = " + sumF);
        
        
        
        
        
        // DataType: string and some methods of string -- String is for a class and string for variables

        string name = "Jose";
        string message = "Welcome";
        Console.WriteLine("\n" + message + " " + name);
        
        string mayusMessage = name + " " + message;
        string minusMessage = name + " " + message;
        
        
        // ToLower -- ToUpper
        Console.WriteLine(mayusMessage.ToUpper());
        Console.WriteLine(minusMessage.ToLower());
        
        
        // Replace("","");
        string cadenaTexto = "\nCadena;de;texto";
        string cadenaNueva = cadenaTexto.Replace(";"," ");
        
        Console.WriteLine(cadenaNueva);
        
        Console.ReadKey();
        
    }
}