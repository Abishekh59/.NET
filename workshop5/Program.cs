class Program
{
    static void Main(string[] args)
    {
       
        Console.WriteLine("========== TASK 1: ENCAPSULATION ==========\n");

        BankAccount account = new BankAccount("ACC123456", 1000);
        Console.WriteLine($"Account Number: {account.AccountNumber}");
        Console.WriteLine($"Initial Balance: ${account.Balance}");
        account.Deposit(800);
        account.Withdraw(600);
        Console.WriteLine($"Final Balance: ${account.Balance}\n");

        
        Console.WriteLine("========== TASK 2: INHERITANCE ==========\n");

        Car car = new Car
        {
            Brand = "Toyota",
            Speed = 190,
            Seats = 5
        };
        car.Start();
        car.DisplayInfo();
        car.Stop();
        Console.WriteLine();

        Motorcycle motorcycle = new Motorcycle
        {
            Brand = "Yamaha",
            Speed = 230,
            Type = "Sport"
        };
        motorcycle.Start();
        motorcycle.DisplayInfo();
        motorcycle.Stop();
        Console.WriteLine();

        
        Console.WriteLine("========== TASK 3: POLYMORPHISM (Overloading) ==========\n");

        Printer printer = new Printer();
        printer.Print("Hello World");
        printer.Print(39);
        printer.Print("Important", 3);
        Console.WriteLine();

        
        Console.WriteLine("========== TASK 3: POLYMORPHISM (Overriding) ==========\n");

        NepaliTeacher nepaliTeacher = new NepaliTeacher { Name = "Ram Sharma" };
        Console.WriteLine($"Teacher Name: {nepaliTeacher.Name}");
        nepaliTeacher.Teaching();
        nepaliTeacher.SalaryInfo();
        Console.WriteLine();

        EnglishTeacher englishTeacher = new EnglishTeacher { Name = "Anurag Joshi" };
        Console.WriteLine($"Teacher Name: {englishTeacher.Name}");
        englishTeacher.Teaching();
        englishTeacher.SalaryInfo();
        Console.WriteLine();

        
        Console.WriteLine("========== TASK 4: ABSTRACTION ==========\n");

        AbstractCar abstractCar = new AbstractCar();
        abstractCar.Display();
        abstractCar.StartEngine();
        abstractCar.StopEngine();
        Console.WriteLine();

        Bike bike = new Bike();
        bike.Display();
        bike.StartEngine();
        bike.StopEngine();
        Console.WriteLine();

        
        Console.WriteLine("========== TASK 5: COMPREHENSIVE OOP ==========\n");

        ElectronicsStore store = new ElectronicsStore();

        Laptop laptop1 = new Laptop("Dell", 1500);
        Laptop laptop2 = new Laptop("HP", 1100);
        Smartphone phone1 = new Smartphone("Apple", 1299);
        Smartphone phone2 = new Smartphone("Samsung", 899);

        store.AddDevice(laptop1);
        store.AddDevice(laptop2);
        store.AddDevice(phone1);
        store.AddDevice(phone2);

        store.ShowAllDeviceDetails();
    }
}
