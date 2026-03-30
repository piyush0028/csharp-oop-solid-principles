#load "IEngine.csx"

public class Car
{
    private IEngine engine;

    public Car(IEngine engine)  
    // dependency injection: Car class depends on IEngine interface, not a concrete implementation of Engine class
    // at runtime, now we can decide what kind of engine we want to keep for our car.
    
    {
        this.engine = engine;
    }

    public void StartCar()
    {
        engine.Start();
        Console.WriteLine("Car is starting...");
        // tight coupling: Car is directly dependent on Engine class
        // if we change the engine class, then it will break the car class as well.

        // fix: introduce abstarction / interface
    }
}