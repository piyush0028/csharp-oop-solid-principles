#load "ShapeFix.csx"

public class Circle : ShapeType
{
    public double Radius
    {
        get;
        set;
    }
    public override double CalculateArea()
    {
        return Math.PI*Math.Pow(Radius, 2);
    }
}