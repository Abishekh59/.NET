namespace Workshop6
{
    // Delegate that accepts two integers and returns an integer
    public delegate int Calculate(int a, int b);

    public class Calculator
    {
        public static int Add(int a, int b) => a + b;

        public static int Subtract(int a, int b) => a - b;
    }
}
