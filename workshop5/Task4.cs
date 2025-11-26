abstract class AbstractVehicle
{
    public abstract void StartEngine();
    public abstract void StopEngine();

    public void Display()
    {
        Console.WriteLine("This is a vehicle");
    }
}

class AbstractCar : AbstractVehicle
{
    public override void StartEngine()
    {
        Console.WriteLine("Car engine started with a key");
    }

    public override void StopEngine()
    {
        Console.WriteLine("Car engine stopped");
    }
}

class Bike : AbstractVehicle
{
    public override void StartEngine()
    {
        Console.WriteLine("Bike engine started with a kick");
    }

    public override void StopEngine()
    {
        Console.WriteLine("Bike engine stopped");
    }
}