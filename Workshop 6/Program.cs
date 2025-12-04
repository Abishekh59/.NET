using System;

namespace Workshop6
{
    class Program
    {
        static void Main(string[] args)
        {
            //TASK 2:
            Console.Write("Enter first integer: ");
            int num1 = int.Parse(Console.ReadLine());

            Console.Write("Enter second integer: ");
            int num2 = int.Parse(Console.ReadLine());

            Calculate calc;

            calc = Calculator.Add;
            Console.WriteLine("Addition Result: " + calc(num1, num2));

            calc = Calculator.Subtract;
            Console.WriteLine("Subtraction Result: " + calc(num1, num2));

            Console.Write("Enter Original Product Price: ");
            double price = double.Parse(Console.ReadLine());


            // 2.2 Using Discount Methods


            double festivalPrice = DiscountCalculator.CalculateFinalPrice(
                price, DiscountCalculator.FestivalDiscount);

            Console.WriteLine("Final Price after Festival Discount (20%): " + festivalPrice);

            double seasonalPrice = DiscountCalculator.CalculateFinalPrice(
                price, DiscountCalculator.SeasonalDiscount);

            Console.WriteLine("Final Price after Seasonal Discount (10%): " + seasonalPrice);

            double noDiscountPrice = DiscountCalculator.CalculateFinalPrice(
                price, DiscountCalculator.NoDiscount);

            Console.WriteLine("Final Price with No Discount: " + noDiscountPrice);


            // 2.3 Using Lambda Expression (30% Discount)


            double lambdaPrice = DiscountCalculator.CalculateFinalPrice(
                price, p => p * 0.70);   // 30% discount

            Console.WriteLine("Final Price after Lambda Discount (30%): " + lambdaPrice);

            Console.ReadKey();

           //TASK 3: Built -in Delegate
           int[] numbers = { 3, 6, 9, 12, 15, 20, 25 };

            Console.WriteLine("\nEven Numbers:");
            ProcessNumbers(numbers, n => n % 2 == 0);

            Console.WriteLine("\nNumbers Greater Than 10:");
            ProcessNumbers(numbers, n => n > 10);

            Console.ReadKey();

            //TASK 4: LINQ Basics
            LINQExamples.Run();

            Console.ReadKey();

           //TASK 5: LINQ Continued
           LINQContinued_Task5.Run();

            //TASK 6: LINQ Travel Analysis
           LINQTravel.Run();


        }

        // TASK 3:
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
    

