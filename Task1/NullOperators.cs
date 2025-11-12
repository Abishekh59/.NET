using System;

namespace Task1
{
    public class NullOperations
    {
        public void PerformNullChecks()
        {
            // Step 1: Declare a string variable and assign null
            string username = null;

            // Step 2: Use the Ternary Operator (? :)
            string ternaryResult = (username == null) ? "Username is not available" : username;
            Console.WriteLine(ternaryResult);

            // Step 3: Use the Null-Coalescing Operator (??)
            string nullCoalescingResult = username ?? "Username is not available (checked with ??)";
            Console.WriteLine(nullCoalescingResult);

            // Step 4: Use the Null-Coalescing Assignment Operator (??=)
            username ??= "DefaultUser";
            Console.WriteLine($"Updated Username: {username}");
        }
    }
}