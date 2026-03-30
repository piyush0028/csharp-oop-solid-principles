#load "Rectangle.csx"

public class Square : Rectangle
{
    public override double Width
    {
        get => base.Width;
        set => base.Width = base.Height = value;  // Setting width also sets height to maintain square properties
    }

    public override double Height
    {
        get => base.Height;
        set => base.Width = base.Height = value;  // Setting height also sets width to maintain square properties
    }

}