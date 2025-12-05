using System;
using System.Collections.Generic;
using System.Linq;

namespace Workshop6
{
    public static class LINQContinued_Task5
    {
        public static void Run()
        {
            Console.WriteLine("Task 5: LINQ Continued:");

            // 5.1 Aggregation Operators
            List<CashierSales> salesList = new List<CashierSales>
            {
                new CashierSales { CashierName = "Abishek", SaleAmount = 1500 },
                new CashierSales { CashierName = "Himanshu", SaleAmount = 2300 },
                new CashierSales { CashierName = "Dev", SaleAmount = 1200 },
                new CashierSales { CashierName = "Nikhil", SaleAmount = 3100 },
            };

            int totalCashiers = salesList.Count();
            double totalSales = salesList.Sum(c => c.SaleAmount);
            double highestSale = salesList.Max(c => c.SaleAmount);
            double lowestSale = salesList.Min(c => c.SaleAmount);
            double averageSale = salesList.Average(c => c.SaleAmount);

            Console.WriteLine($"Total Cashiers: {totalCashiers}");
            Console.WriteLine($"Total Sales: Rs. {totalSales}");
            Console.WriteLine($"Highest Sale: Rs. {highestSale}");
            Console.WriteLine($"Lowest Sale: Rs. {lowestSale}");
            Console.WriteLine($"Average Sale: Rs. {averageSale}");

            // 5.2 Quantifier Operators (Any / All)
            List<Applicant> applicants = new List<Applicant>
            {
                new Applicant { Name = "Anish", Age = 20 },
                new Applicant { Name = "Bishal", Age = 17 },
                new Applicant { Name = "Chitra", Age = 15 },
                new Applicant { Name = "Deepak", Age = 22 },
            };

            bool anyUnder18 = applicants.Any(a => a.Age < 18);
            bool allAbove16 = applicants.All(a => a.Age > 16);

            Console.WriteLine($"\nAny applicants under 18? {anyUnder18}");
            Console.WriteLine($"Are all applicants above 16? {allAbove16}");

            // 5.3 Element Operators (First, Last, FirstOrDefault)
            List<Music> songs = new List<Music>
            {
                new Music { Title = "Song A", DurationSeconds = 180 },
                new Music { Title = "Song B", DurationSeconds = 250 },
                new Music { Title = "Song C", DurationSeconds = 300 },
                new Music { Title = "Song D", DurationSeconds = 700 },
            };

            var firstSong = songs.First();
            var lastSong = songs.Last();
            var firstOver4Min = songs.FirstOrDefault(s => s.DurationSeconds > 240); // 4 minutes
            var firstOver10Min = songs.FirstOrDefault(s => s.DurationSeconds > 600); // 10 minutes

            Console.WriteLine($"\nFirst Song: {firstSong.Title}");
            Console.WriteLine($"Last Song: {lastSong.Title}");
            Console.WriteLine($"First Song > 4 minutes: {firstOver4Min?.Title ?? "None"}");
            Console.WriteLine($"First Song > 10 minutes: {firstOver10Min?.Title ?? "None"}");
        }

        // Classes for Task 5
        public class CashierSales
        {
            public string CashierName { get; set; }
            public double SaleAmount { get; set; }
        }

        public class Applicant
        {
            public string Name { get; set; }
            public int Age { get; set; }
        }

        public class Music
        {
            public string Title { get; set; }
            public int DurationSeconds { get; set; }
        }
    }
}
