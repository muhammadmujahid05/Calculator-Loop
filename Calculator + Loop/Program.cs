using System;

class Program
{
    static void Main(string[] args)
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("=== Calculator+ ===");
            Console.WriteLine("1) Add  2) Sub  3) Mul  4) Div  Q) Quit");
            Console.Write("Choose: ");

            string pick = Console.ReadLine(); // avoid nullable annotation for compatibility
            if (string.IsNullOrWhiteSpace(pick) || pick.Trim().Equals("Q", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Goodbye.");
                break;
            }

            pick = pick.Trim();

            // Read A
            Console.Write("A: ");
            string aInput = Console.ReadLine();
            double a;
            if (!double.TryParse(aInput, out a))
            {
                Console.WriteLine("Bad A (not a number).");
                continue; // back to menu
            }

            // Read B
            Console.Write("B: ");
            string bInput = Console.ReadLine();
            double b;
            if (!double.TryParse(bInput, out b))
            {
                Console.WriteLine("Bad B (not a number).");
                continue; // back to menu
            }

            // Compute
            double result = 0;
            bool validChoice = true;

            switch (pick)
            {
                case "1":
                    result = a + b;
                    break;
                case "2":
                    result = a - b;
                    break;
                case "3":
                    result = a * b;
                    break;
                case "4":
                    if (b == 0)
                    {
                        Console.WriteLine("Divide by zero not allowed.");
                        validChoice = false;
                    }
                    else
                    {
                        result = a / b;
                    }
                    break;
                default:
                    Console.WriteLine("Invalid choice.");
                    validChoice = false;
                    break;
            }

            if (validChoice)
            {
                Console.WriteLine("Result = " + result);
            }
        }
    }
}

