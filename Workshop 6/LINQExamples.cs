using System;
using System.Collections.Generic;
using System.Linq;

namespace Workshop6
{
    public static class LINQExamples
    {
        public static void Run()
        {
            Console.WriteLine("Task 4: LINQ Basics:");

            // 4.1 Selecting / Projection
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };
            var squaredNumbers = numbers.Select(n => n * n).ToList();

            Console.WriteLine("Squared Numbers:");
            foreach (var n in squaredNumbers)
            {
                Console.WriteLine(n);
            }

            // 4.2 Filtering (Where)
            List<Book> books = new List<Book>
            {
                new Book { Title = "C# in Depth", Price = 1200 },
                new Book { Title = "Java Basics", Price = 800 },
                new Book { Title = "Python Cookbook", Price = 1500 },
                new Book { Title = "JavaScript Essentials", Price = 900 }
            };

            var premiumBooks = books.Where(b => b.Price > 1000).ToList();

            Console.WriteLine("\nPremium Books (Price > Rs. 1000):");
            foreach (var book in premiumBooks)
            {
                Console.WriteLine($"{book.Title} - Rs. {book.Price}");
            }

            // 4.3 Sorting (OrderBy/OrderByDescending)
            List<Student> students = new List<Student>
            {
                new Student { Name = "Abishekh" },
                new Student { Name = "Himanshu" },
                new Student { Name = "Dev" },
                new Student { Name = "Nikhil" },
                new Student { Name = "Anish" }
            };

            var sortedStudents = students.OrderBy(s => s.Name).ToList();

            Console.WriteLine("\nStudents Sorted Alphabetically:");
            foreach (var student in sortedStudents)
            {
                Console.WriteLine(student.Name);
            }
        }

        
        public class Book
        {
            public string Title { get; set; }
            public double Price { get; set; }
        }

        public class Student
        {
            public string Name { get; set; }
        }
    }
}
