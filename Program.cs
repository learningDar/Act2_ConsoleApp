namespace Act2_ConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "C# Console Calculator";
            Console.WriteLine("=== C# Simple Console Calculator ===");

            Console.WriteLine("Enter the first number: ");
            double num1 = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Choose an operator (+, -, *, /): ");
            Console.WriteLine("Advance: ^ (power), % (modulus), s (square)");
            string? operation = Console.ReadLine();

            Console.WriteLine("Enter the second number: ");
            double num2 = Convert.ToDouble(Console.ReadLine());

            double result = 0;
            bool validOperation = true;

            switch (operation)
            {
                case "+":
                    result = num1 + num2;
                    break;
                case "-":
                    result = num1 - num2;
                    break;
                case "*":
                    result = num1 * num2;
                    break;
                case "/":
                    if (num2 != 0)
                    {
                        result = num1 / num2;
                    }
                    else
                    {
                        Console.WriteLine("Error: Division by zero is not allowed.");
                        validOperation = false;
                    }
                    break;
                case "^":
                    result = Math.Pow(num1, num2);
                    break;
                case "%":
                    result = num1 % num2;
                    break;
                case "s":
                    if (num1 >= 0)
                    {
                        result = Math.Sqrt(num1);
                        Console.WriteLine($"Note: Square root only applies to the first number ({num1}).");
                    }
                    else
                    {
                        Console.WriteLine("Error: Cannot calculate square root of a negative number.");
                        validOperation = false;
                    }
                    break;
                default:
                    Console.WriteLine("Error: Invalid operator.");
                    validOperation = false;
                    break;
            }

            if (validOperation)
            {
                Console.WriteLine($"Result: {num1} {operation} {num2} = {result}");
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
