using System;

namespace Task1
{
    public class LoopTasks
    {
        // For loop — Sum from 1 to N
        public void SumUsingForLoop()
        {
            Console.Write("Enter a number (N): ");
            int N = Convert.ToInt32(Console.ReadLine());
            int sum = 0;

            for (int i = 1; i <= N; i++)
            {
                sum += i;
            }

            Console.WriteLine($"Sum from 1 to {N} = {sum}");
        }

        // While loop — Print numbers from 1 to 20, skip multiples of 4, stop at 15
        public void PrintUsingWhileLoop()
        {
            int i = 1;
            while (i <= 20)
            {
                if (i % 4 == 0)
                {
                    i++;
                    continue; // Skip multiples of 4
                }

                if (i == 15)
                {
                    Console.WriteLine("Reached 15, stopping loop...");
                    break; // Stop when number is 15
                }

                Console.WriteLine(i);
                i++;
            }
        }

        // Foreach loop — Sum of elements in an array
        public void SumArrayUsingForeach()
        {
            int[] numbers = { 5, 10, 15, 20, 25 };
            int sum = 0;

            foreach (int num in numbers)
            {
                sum += num;
            }

            Console.WriteLine($"Sum of all array elements = {sum}");
        }
    }
}