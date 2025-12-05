using System;
using System.Collections.Generic;
using System.Linq;

namespace Workshop6
{
    public static class LINQTravel
    {
        public static void Run()
        {
            Console.WriteLine("\n--- Task 6: LINQ Travel Analysis ---");

            // Sample list of tour bookings
            List<TourBooking> bookings = new List<TourBooking>
            {
                new TourBooking { CustomerName = "Abishekh", Destination = "Paris", Price = 15000, DurationInDay = 5, IsInternational = true },
                new TourBooking { CustomerName = "Himanshu", Destination = "Pokhara", Price = 8000, DurationInDay = 3, IsInternational = false },
                new TourBooking { CustomerName = "Dev", Destination = "Kathmandu", Price = 12000, DurationInDay = 6, IsInternational = false },
                new TourBooking { CustomerName = "Nikhil", Destination = "Tokyo", Price = 25000, DurationInDay = 7, IsInternational = true },
                new TourBooking { CustomerName = "Anish", Destination = "Chitwan", Price = 11000, DurationInDay = 4, IsInternational = false },
            };

            // Step 1: Filter tours above Rs. 10,000 and duration more than 4 days
            var filteredTours = bookings
                .Where(t => t.Price > 10000 && t.DurationInDay > 4)
                .ToList();

            // Step 2: Project into new custom object
            var projectedTours = filteredTours
                .Select(t => new
                {
                    CustomName = t.CustomerName,
                    t.Destination,
                    Category = t.IsInternational ? "International" : "Domestic",
                    t.Price
                })
                .OrderBy(t => t.Category)        // Domestic first, then International
                .ThenBy(t => t.Price)            // Then sort by Price
                .ToList();

            // Step 3: Display the list in a clean format
            Console.WriteLine("\nFiltered and Sorted Tours:");
            foreach (var tour in projectedTours)
            {
                Console.WriteLine($"Name: {tour.CustomName}, Destination: {tour.Destination}, Category: {tour.Category}, Price: Rs. {tour.Price}");
            }
        }

        // Class for Tour Booking
        public class TourBooking
        {
            public string CustomerName { get; set; }
            public string Destination { get; set; }
            public double Price { get; set; }
            public int DurationInDay { get; set; }
            public bool IsInternational { get; set; }
        }
    }
}
