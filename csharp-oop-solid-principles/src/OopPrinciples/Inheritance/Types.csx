public class Car : Vehicle
{
    public override void Start()
    {
        Console.WriteLine($"Car {Brand} is starting with a roar!");
    }

    public override void Stop()
    {
        Console.WriteLine($"Car {Brand} is stopping with a screech!");
    }
}

public class Motorcycle : Vehicle
{
    public override void Start()
    {
        Console.WriteLine($"Motorcycle {Brand} is starting with a vroom!");
    }

    public override void Stop()
    {
        Console.WriteLine($"Motorcycle {Brand} is stopping with a skid!");
    }
}

public class Truck : Vehicle
{
    public override void Start()
    {
        Console.WriteLine($"Truck {Brand} is starting with a rumble!");
    }

    public override void Stop()
    {
        Console.WriteLine($"Truck {Brand} is stopping with a grind!");
    }
}