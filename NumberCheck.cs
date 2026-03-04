public class NumberCheck
{
    public static void Run()
    {
        Console.WriteLine("Enter a number:");
        int num = Convert.ToInt32(Console.ReadLine() ?? "0");

        if (num > 0)
        {
            Console.WriteLine("Positive Number");
        }
        else if (num < 0)
        {
            Console.WriteLine("Negative Number");
        }
        else
        {
            Console.WriteLine("Zero");
        }
    }
}