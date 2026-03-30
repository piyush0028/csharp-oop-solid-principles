// Interface segreation principle (ISP)
// Client should not be forced to depend on interfaces they do not use.

// ------------------ FIX ------------------

// segregate the interface into two separate interfaces, one for 2D shapes and another for 3D shapes, so that each shape only implements the methods that are relevant to it.

#load "src/SOLID/I/IShape2D.csx"
#load "src/SOLID/I/IShape3D.csx"
#load "src/SOLID/I/Circle.csx"
#load "src/SOLID/I/Sphere.csx"

var circle = new Circle();
circle.Radius = 5;

Console.WriteLine($"Circle Area: {circle.Area()}");  
// Console.WriteLine($"Circle Volume: {circle.Volume()}"); 
// This line will cause a compile-time error since Circle does not implement Volume, adhering to the Interface Segregation Principle.


var sphere = new Sphere();
sphere.Radius = 5;

Console.WriteLine($"Sphere Area: {sphere.Area()}");  
Console.WriteLine($"Sphere Volume: {sphere.Volume()}");
