using System;

namespace Task1
{
    class Program
    {
        static void Main(string[] args)
        {
            // Task 1: Operators
            Operators op = new Operators();

            op.Add(10, 5);
            op.Subtract(10, 5);
            op.Multiply(10, 5);
            op.Divide(10, 5);
            op.OddEvenFinder(7);
            
            // Task 2: NullOperations
            NullOperations nullOps = new NullOperations();
            nullOps.PerformNullChecks();
            
            // Task 3: AgeChecker
            AgeChecker ageChecker = new AgeChecker();
            ageChecker.CheckAgeRange();
            
            //Task 4: DayFinder
            DayFinder dayFinder = new DayFinder();
            dayFinder.ShowDayOfWeek();
            
            // Task 5: LoopTasks
            LoopTasks loops = new LoopTasks();

            // Call all methods
            loops.SumUsingForLoop();
            Console.WriteLine();  // Blank line for readability

            loops.PrintUsingWhileLoop();
            Console.WriteLine();

            loops.SumArrayUsingForeach();
            
            // Task 6: Exceptiohandling
            ExceptionHandlingTasks tasks = new ExceptionHandlingTasks();

            // Call both methods
            tasks.ConvertToInteger();
            Console.WriteLine(); 

            tasks.CheckPassword();
        }
    }
}