#load "Shape.csx"

public class Rectangle : Shape
{
    public virtual double Width { get; set; }
    public virtual double Height { get; set; }

    public override double Area()
    {
        return Width * Height;
    }
}