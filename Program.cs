namespace RegularCalculator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("===================================================");
            Console.WriteLine("            This is a regular calculator           ");
            Console.WriteLine("====================================================");
            Console.WriteLine("Enter the first number: ");
            Double result = double.Parse(Console.ReadLine());
            while (true) {
                Console.WriteLine("Enter a operator (+, -, *, /): ");
                string input = Console.ReadLine();
                if (input == "=")
                {
                    Console.WriteLine("The result is : " + result);
                    break;
                }
                if (input.Length != 1 || !"+-*/%".Contains(input))
                {
                    Console.WriteLine("This is invalid operator : please enter a valid input ");
                    continue;
                }

                char op = input[0];
                Console.WriteLine("Enter  next number ::");
                double num = double.Parse(Console.ReadLine());  
                switch (op)
                {
                    case '+':
                        result += num;
                        break;
                    case '-':
                        result -= num;
                        break;
                    case '*':
                        result *= num;
                        break;
                    case '/':
                        if (num == 0)
                        {
                            Console.WriteLine("Error: Division by zero is not allowed.");
                            continue;
                        }
                        result /= num;
                        break;
                    case '%':
                        if (num == 0)
                        {
                            Console.WriteLine("Error: Division by zero is not allowed.");
                            continue;
                        }
                        result %= num;
                        break;

                    
                }
                Console.WriteLine("Result: " + result);



            }
           

        }

    }
}
