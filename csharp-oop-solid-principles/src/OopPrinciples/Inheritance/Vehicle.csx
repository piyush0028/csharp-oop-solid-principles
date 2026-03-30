
public class Vehicle
{
    public string Brand
    {
        get;
        set;
    }

    public string Model
    {
        get;
        set;
    }

    public int Year
    {
        get;
        set;
    }

    public virtual void Start()
    {
        Console.WriteLine($"{GetType().Name} {Brand} is starting...");
    }

    public virtual void Stop()
    {
        Console.WriteLine($"{GetType().Name} {Brand} is stopping...");
    }
}