namespace _08_VoidMethod;

class Program
{
    static void Main(string[] args)
    {
        ShowMessage();
        Console.WriteLine("\n");
        ShowName("Jose");
    }
    
    // Access Modifier - (static) - Return Type - Method Name - (Zero or More Parameters)
    public static void ShowMessage()
    {
        Console.WriteLine("Colombia");
        Console.WriteLine("Press any key to  show the next message.");
        Console.ReadKey();
    }

    public static void ShowName(string name)
    {
        Console.WriteLine($"Hi {name} welcome to this course.");
        Console.WriteLine("Press any key to exit of this program.");
        Console.ReadKey();
    }
    
    public static void ShowCounty(int county)
    {}
}