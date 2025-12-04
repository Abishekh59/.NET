public class Rectangle
{
    // TASK 1: 
    private double length;
    private double breadth;

    // Expression-bodied properties
    public double Length
    {
        get => length;
        set => length = value;
    }

    public double Breadth
    {
        get => breadth;
        set => breadth = value;
    }

    // Expression-bodied method for Area
    public double GetArea() => length * breadth;

    // Expression-bodied method for Perimeter
    public double GetPerimeter() => 2 * (length + breadth);

    // Expression-bodied method for displaying details
    public string ShowDetails() => $"Length: {length}, Breadth: {breadth}";
}
