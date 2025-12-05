using System;

namespace Workshop6
{
    class Program
    {
        static void Main(string[] args)
        {
            // -------------------------------
            // TASK 2: Delegates and Discounts
            // -------------------------------

            Console.Write("Enter first integer: ");
            int num1 = int.Parse(Console.ReadLine());

            Console.Write("Enter second integer: ");
            int num2 = int.Parse(Console.ReadLine());

            // Using delegate to call add and subtract methods
            Calculate calc;

            calc = Calculator.Add;
            Console.WriteLine("Addition Result: " + calc(num1, num2));

            calc = Calculator.Subtract;
            Console.WriteLine("Subtraction Result: " + calc(num1, num2));

            Console.Write("Enter Original Product Price: ");
            double price = double.Parse(Console.ReadLine());

            // Using discount strategies (methods)
            double festivalPrice = DiscountCalculator.CalculateFinalPrice(
                price, DiscountCalculator.FestivalDiscount);
            Console.WriteLine("Final Price after Festival Discount (20%): " + festivalPrice);

            double seasonalPrice = DiscountCalculator.CalculateFinalPrice(
                price, DiscountCalculator.SeasonalDiscount);
            Console.WriteLine("Final Price after Seasonal Discount (10%): " + seasonalPrice);

            double noDiscountPrice = DiscountCalculator.CalculateFinalPrice(
                price, DiscountCalculator.NoDiscount);
            Console.WriteLine("Final Price with No Discount: " + noDiscountPrice);

            // Using Lambda Expression for 30% discount
            double lambdaPrice = DiscountCalculator.CalculateFinalPrice(
                price, p => p * 0.70);
            Console.WriteLine("Final Price after Lambda Discount (30%): " + lambdaPrice);

            Console.ReadKey();


            // -------------------------------
            // TASK 3: Built-in Delegate (Func)
            // -------------------------------

            int[] numbers = { 3, 6, 9, 12, 15, 20, 25 };

            Console.WriteLine("\nEven Numbers:");
            ProcessNumbers(numbers, n => n % 2 == 0);

            Console.WriteLine("\nNumbers Greater Than 10:");
            ProcessNumbers(numbers, n => n > 10);

            Console.ReadKey();


            // -------------------------------
            // TASK 4: LINQ Basic Operations
            // -------------------------------
            LINQExamples.Run();
            Console.ReadKey();


            // -------------------------------
            // TASK 5: LINQ Continued (Aggregation, Quantifier, Element Operators)
            // -------------------------------
            LINQContinued_Task5.Run();

            
            // TASK 6: LINQ Travel Analysis (Filtering + Sorting + Projection)
            // -------------------------------
            LINQTravel.Run();
        }

        // Method for Task 3: Uses Func delegate to check a condition on each number
        static void ProcessNumbers(int[] numbers, Func<int, bool> condition)
        {
            foreach (var number in numbers)
            {
                if (condition(number))
                {
                    Console.WriteLine(number);
                }
            }
        }
    }
}
