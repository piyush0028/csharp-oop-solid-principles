#load "IShape2D.csx"

public class Circle : IShape2D
{
    public double Radius
    {
        get;
        set;
    }

    public double Area()
    {
        return Math.PI * Radius * Radius;
    }

    // public double Volume()
    // {
    //     throw new NotImplementedException("Volume is not applicable for a 2D shape like Circle.");
    // } 


    // no longer forced to implement Volume, adhering to Interface Segregation Principle
}