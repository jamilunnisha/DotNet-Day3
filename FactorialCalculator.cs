public class FactorialCalculator
{
    public static void Run()
    {
        Console.WriteLine("Enter a number:");
        int num = Convert.ToInt32(Console.ReadLine() ?? "0");
        int factorial = 1;
        for (int i = 1; i <= num; i++)
        {
            factorial *= i;
        }
        Console.WriteLine("Factorial is: " + factorial);
    }
}