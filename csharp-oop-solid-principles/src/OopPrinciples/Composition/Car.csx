#load "Chassis.csx"
#load "Seats.csx"
#load "Wheels.csx"
#load "Engine.csx"

public class Car
{
    private Engine engine = new Engine();
    private Chassis chassis = new Chassis();
    private Wheels wheels = new Wheels();
    private Seats seats = new Seats();  

    public void StartCar()
    {
        engine.Start();
        wheels.Rotate();
        chassis.Support();
        seats.Sit();
        Console.WriteLine("Car started...");
    }
}