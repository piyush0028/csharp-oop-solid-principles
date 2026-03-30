#load "ShapeFix.csx"

public class Rectangle : ShapeType
{
    public double Length
    {
        get;
        set;
    }

    public double Width
    {
        get;
        set;
    }

    public override double CalculateArea()
    {
        return Length*Width;
    }

}