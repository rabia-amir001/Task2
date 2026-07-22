using System;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Menu for calculator
            Console.WriteLine("===Calculator===");
            Console.WriteLine("1.Addition");
            Console.WriteLine("2.Subtraction");
            Console.WriteLine("3.Multiplication");
            Console.WriteLine("4.Division");
            Console.WriteLine("5.Exit");

            //Choice for calculator

            Console.Write("Enter your choice: ");
            double choice = Convert.ToDouble(Console.ReadLine());
            if (choice == 5)
            {
                Console.WriteLine("Thank You!");
                return;
            }

            //Input numbers for calculator

            Console.Write("Enter first number: ");
            double num1 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter Second number: ");
            double num2 = Convert.ToDouble(Console.ReadLine());

            //Switch case for calculator(show results)

            switch (choice)
            { 
            case 1:
                    Console.WriteLine("Result"+(num1+num2));
            break;

            case 2:
                    Console.WriteLine("Result:"+(num1 - num2));
            break;

            case 3:
                    Console.WriteLine("Result:" + (num1 * num2));
            break;

                case 4:
                    if (num2 != 0)
                    {
                        Console.WriteLine("Result: " + (num1 / num2));
                    }
                    else
                    {
                        Console.WriteLine("Cannot divide by zero.");
                    }
                    break;

                default:
                    Console.WriteLine("Invalid choice!");
            break;
            }

        }
    }
}
