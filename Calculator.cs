public class Calculator
{
    public static void Run()
    {
        Console.WriteLine("Enter first number:");
        int a = Convert.ToInt32(Console.ReadLine() ?? "0");
        Console.WriteLine("Enter second number:");
        int b = Convert.ToInt32(Console.ReadLine() ?? "0");
        Console.WriteLine("Choose operation (+, -, *, /):");
        string op = Console.ReadLine() ?? "";
        switch (op)
        {
            case "+":
                Console.WriteLine("Result: " + (a + b));
                break;
            case "-":
                Console.WriteLine("Result: " + (a - b));
                break;
            case "*":
                Console.WriteLine("Result: " + (a * b));
                break;
            case "/":
                Console.WriteLine("Result: " + (a / b));
                break;
            default:
                Console.WriteLine("Invalid Operation");
                break;
        }
    }
}