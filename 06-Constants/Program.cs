namespace _06_Constants;

class Program
{
    //Level constant
    
    const double PI = 3.1415;
    const int weeks = 52, months = 12;
    const int hours = 24;
    const int minutes = 60;
    const int days = 362;

    private const string city = "Colombia";
    const string dateFormat = "yyyy-MM-dd HH:mm:ss";
    
    
    
    static void Main(string[] args)
    {
        /*
        * Constants
        *
        * We cannot change the value of a constant after declaring it.
        * We use the const keyword before the data type.
        * Constants must be initialized when they are declared.
        * We can declare constants inside a class or a method.
        */
        
        // -- We can't change the data because it's a constant --
        //days = 7; 
        
        //String Interpolation
        Console.WriteLine($"Number: {PI}");
        Console.WriteLine($"Weeks: {weeks}");
        Console.WriteLine($"Months: {months}");
        Console.WriteLine($"Hours: {hours}");
        Console.WriteLine($"Minutes: {minutes}");
        Console.WriteLine($"Days: {days}");
        Console.WriteLine($"City: {city}");
        
        Console.WriteLine($"Date: {dateFormat}");
        Console.WriteLine(DateTime.Now.ToString($"Date Format: {dateFormat}"));
        
        
        //Local constant
        const int model = 2026;
        const int size = 1;
        
        //Composite Formatting
        Console.WriteLine("Model: {0}", model );
        
        // String concatenation
        Console.WriteLine("Size: " + size);

        Console.ReadKey();

    }
}