class Printer
{
    public void Print(string message)
    {
        Console.WriteLine($"Message: {message}");
    }

    public void Print(int number)
    {
        Console.WriteLine($"Number: {number}");
    }

    public void Print(string message, int count)
    {
        for (int i = 0; i < count; i++)
        {
            Console.WriteLine($"{i + 1}. {message}");
        }
    }
}

class Teacher
{
    public string Name { get; set; }

    public virtual void Teaching()
    {
        Console.WriteLine("Teacher teaches in English");
    }

    public void SalaryInfo()
    {
        Console.WriteLine("Salary information is confidential");
    }
}

class NepaliTeacher : Teacher
{
    public override void Teaching()
    {
        Console.WriteLine("Teacher teaches in Nepali");
    }
}

class EnglishTeacher : Teacher
{
    // Does not override Teaching() method
}