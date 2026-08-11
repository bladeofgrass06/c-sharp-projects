using System;

namespace HelloWorld
{
    class Program
    {
        static void Main(string[] args)
        {
            string name = "";

            while (true)
            {
                Console.Write("\nEnter your name: ");
                name = Console.ReadLine();

                if (string.IsNullOrEmpty(name))
                {
                    Console.WriteLine("Error: Input must not be empty!");
                }
                else
                {
                    break;
                }
            }

            Console.WriteLine($"\nYour name is {name}");

            int m = getNumber();

            for (int i = 0; i < m; i++) Console.WriteLine($"Hello, {name}!");

            int n = getNumber();

            Console.WriteLine($"The factorial of your number is {factorial(n)}");
        }

        public static int getNumber()
        {
            while (true)
            {
                Console.Write("\nEnter a positive integer: ");

                try
                {
                    int n = int.Parse(Console.ReadLine());

                    if (n < 1)  throw new FormatException("Error: Input must be a positive integer!\n");
                    else
                    {
                        Console.WriteLine();
                        return n;
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("Error: Input must be a number!");
                }
            }
        }

        public static int factorial(int n)
        {
            if (n <= 1) return 1;

            return n * factorial(n - 1);
        }
    }
}