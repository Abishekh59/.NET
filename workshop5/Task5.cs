abstract class ElectronicDevice
{
    private string brand;
    private double price;

    public ElectronicDevice(string brand, double price)
    {
        this.brand = brand;
        this.price = price;
    }

    public string Brand
    {
        get { return brand; }
        set { brand = value; }
    }

    public double Price
    {
        get { return price; }
        set { price = value; }
    }

    public abstract void ShowInfo();
}

class Laptop : ElectronicDevice
{
    public Laptop(string brand, double price) : base(brand, price) { }

    public void TurnOnBattery()
    {
        Console.WriteLine("Laptop battery turned on");
    }

    public override void ShowInfo()
    {
        Console.WriteLine($"Laptop - Brand: {Brand}, Price: ${Price}");
    }
}

class Smartphone : ElectronicDevice
{
    public Smartphone(string brand, double price) : base(brand, price) { }

    public void EnableCamera()
    {
        Console.WriteLine("Smartphone camera enabled");
    }

    public override void ShowInfo()
    {
        Console.WriteLine($"Smartphone - Brand: {Brand}, Price: ${Price}");
    }
}

class ElectronicsStore
{
    private List<ElectronicDevice> devices = new List<ElectronicDevice>();

    public void AddDevice(ElectronicDevice device)
    {
        devices.Add(device);
        Console.WriteLine($"{device.Brand} added to store");
    }

    public void RemoveDevice(ElectronicDevice device)
    {
        devices.Remove(device);
        Console.WriteLine($"{device.Brand} removed from store");
    }

    public void ShowAllDeviceDetails()
    {
        Console.WriteLine("\n=== All Devices in Store ===");

        foreach (var device in devices)
        {
            device.ShowInfo();

            // Downcasting to call child-specific methods
            if (device is Laptop)
            {
                ((Laptop)device).TurnOnBattery();
            }
            else if (device is Smartphone)
            {
                ((Smartphone)device).EnableCamera();
            }

            Console.WriteLine();
        }
    }
}
